using Microsoft.EntityFrameworkCore;
using QuizBot.models;
using QuizBot.Services;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq;
using System.Net;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace QizBot
{
    internal class Program
    {
        /*
         *  public DateTime PlayedAt { get; set; } 
        public long Player1Id { get; set; }
        public int Player1Score { get; set; }
        public long Player2Id { get; set; }
        public int Player2Score { get; set; }
        public long WinnerId { get; set; }*/


        static string token = Environment.GetEnvironmentVariable("token"); // токен в свойтвах отладки
        static Dictionary<long, UserState> userStates = new Dictionary<long, UserState>();
        static async Task Main(string[] args)
        {
            using (var db = new QuizDbContext())
            {
                db.Database.EnsureCreated();

            };
            DataBaseServices.SendQuestions();
            try
            {
                var bot = new TelegramBotClient(token);

                using var cts = new CancellationTokenSource();
                bot.StartReceiving(
                    HandleUpdateAsync,
                    HandleErrorAsync,
                    cancellationToken: cts.Token
                );


            
            Console.WriteLine("Бот запущен! Нажми Enter, чтобы остановить.");
            Console.ReadLine();
            cts.Cancel();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
            }
        }
        static Dictionary<string ,GameRoom> rooms = new Dictionary<string, GameRoom>();
        static Dictionary<long, string> playerRooms = new Dictionary<long, string>();
        static async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            try
            {
                // БЛОК 1: ОБРАБОТКА ТЕКСТОВЫХ КОМАНД
                if (update.Message is { } message && message.Text is { } messageText)
                {
                    var chatId = message.Chat.Id;

                    if (messageText == "/start")
                    {
                        await botClient.SendMessage(chatId, "Привет! /play - одиночная игра, /create - создать комнату, /join КОД - подключиться. /leave покинуть команду. /top топ игроков. /me личная статистика", cancellationToken: cancellationToken);
                    }
                    else if (messageText == "/play")
                    {
                        userStates[chatId] = new UserState
                        {
                            CurrentQuestionIndex = 0,
                            Score = 0,
                            Questions = QestionServices.GetQestions()
                        };

                        await SendNextQuestion(botClient, chatId, cancellationToken);
                    }
                    else if (messageText == "/create")
                    {
                        string roomCode = Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
                        var room = new GameRoom(roomCode, new List<long> { chatId }, 0, new Dictionary<long, int>(), new Dictionary<long, int> { { chatId, 0 } }, QestionServices.GetQestions());


                        rooms[roomCode] = room;
                        playerRooms[chatId] = roomCode;

                        await botClient.SendMessage(chatId, $"Комната создана! Код для друга: {roomCode}", cancellationToken: cancellationToken);
                    }
                    else if (messageText.StartsWith("/join"))
                    {
                        string code = messageText.Substring(6).Trim().ToUpper();

                        if (!rooms.ContainsKey(code))
                        {
                            await botClient.SendMessage(chatId, "Комната не найдена", cancellationToken: cancellationToken);
                            return;
                        }

                        GameRoom room = rooms[code];

                        if (room.PlayerId.Count >= 2)
                        {
                            await botClient.SendMessage(chatId, "Комната заполнена", cancellationToken: cancellationToken);
                            return;
                        }

                        room.PlayerId.Add(chatId);
                        room.PlayerScores[chatId] = 0;
                        playerRooms[chatId] = code;

                        await botClient.SendMessage(chatId, "Ты подключился! Игра начинается...", cancellationToken: cancellationToken);
                        await SendMultiplayerQestion(botClient, code, cancellationToken);
                    }
                    else if (messageText == "/leave")
                    {
                        if (!playerRooms.ContainsKey(chatId))
                        {
                            await botClient.SendMessage(chatId, "Вы не находитесь в комнтае", cancellationToken: cancellationToken);
                            return;
                        }
                        string code = playerRooms[chatId];
                        GameRoom room = rooms[code];
                        long oponentid = 0;
                        foreach (var playid in room.PlayerId)
                        {
                            if (playid != chatId)
                            {
                                oponentid = playid;
                                break;
                            }

                        }
                        if (oponentid != 0)
                        {
                            await botClient.SendMessage(oponentid, "Поздравляю вы победили, противник покинул комнату", cancellationToken: cancellationToken);
                            playerRooms.Remove(oponentid);
                        }
                        rooms.Remove(code);
                        playerRooms.Remove(chatId);
                        await botClient.SendMessage(chatId, "вы вышли из игры, нажмите /play чтобы снова начать", cancellationToken: cancellationToken);

                    }
                    else if (messageText == "/me")
                    {
                        /*using (var db = new QuizDbContext())
                        {
                            var MyMatches = db.Matches.Where(m => m.Player1Id == chatId || m.Player2Id == chatId).ToList();
                            if (MyMatches.Count == 0)
                            {
                                await botClient.SendMessage(chatId, "вы еще не съиграли ни 1 игры", cancellationToken: cancellationToken);
                                return;
                            }
                            int count = MyMatches.Count;
                            int Wins = MyMatches.Count(o => o.WinnerId == chatId);
                            int fails = MyMatches.Count(o => o.WinnerId != chatId && o.WinnerId!=0);
                            await botClient.SendMessage(chatId, $"Колличество игр:{count}\nКолличество побед:{Wins}\nКолличество поражений:{fails}",cancellationToken:cancellationToken);
                            return;
                        }
                        */
                        List<int> result = DataBaseServices.GamePlayerStats(chatId);
                        if (result.Count() == 0)
                        {
                            await botClient.SendMessage(chatId, "вы еще не съиграли ни 1 игры", cancellationToken: cancellationToken);
                            return;
                        }
                        await botClient.SendMessage(chatId, $"Колличество игр:{result[0]}\nКолличество побед:{result[1]}\nКолличество поражений:{result[2]}", cancellationToken: cancellationToken);
                        return;
                    }
                    else if (messageText == "/top")
                    {
                        string result = "топ 3 игрока\n";
                        var Tophree = DataBaseServices.GameTopPlayers();
                        int place = 1;
                        foreach (var i in Tophree)
                        {
                            var chatInfo = await botClient.GetChat(i.Key, cancellationToken);
                            result += $"{place}:{chatInfo.FirstName}-{i.Value}\n";
                            place++;
                        }
                        await botClient.SendMessage(chatId, result, cancellationToken: cancellationToken);
                        return;

                    }
                    return;
                }
                // БЛОК 2: ОБРАБОТКА НАЖАТИЙ КНОПОК
                if (update.CallbackQuery is { } callbackQuery)
                {
                    var chatId = callbackQuery.Message!.Chat.Id;
                    var data = callbackQuery.Data;
                    var messageId = callbackQuery.Message.MessageId;

                    // --- МУЛЬТИПЛЕЕР ---
                    if (playerRooms.ContainsKey(chatId))
                    {
                        string roomCode = playerRooms[chatId];
                        GameRoom room = rooms[roomCode];

                        int selectedAnswer = int.Parse(data.Replace("ans_", ""));
                        TimeSpan timePassed = DateTime.Now - room.QestionStartNow;
                        if (timePassed.TotalSeconds > 60)
                        {
                            await botClient.AnswerCallbackQuery(callbackQuery.Id, "Время вышло", cancellationToken: cancellationToken);
                            return;
                        }
                        if (room.PlayerAnswers.ContainsKey(chatId))
                        {
                            await botClient.SendMessage(chatId, "Ты уже отвечал", cancellationToken: cancellationToken);
                            return;
                        }
                        room.PlayerAnswers[chatId] = selectedAnswer;

                        await botClient.AnswerCallbackQuery(callbackQuery.Id, "Ответ принят, ждем соперника", cancellationToken: cancellationToken);

                        if (room.PlayerAnswers.Count == 2)
                        {
                            foreach (var answer in room.PlayerAnswers)
                            {

                                if (answer.Value == room.Questions[room.currentQestionIndex].CorrectOptionsText)
                                {
                                    room.PlayerScores[answer.Key]++;
                                }
                            }

                            room.PlayerAnswers.Clear();
                            room.currentQestionIndex++;

                            if (room.currentQestionIndex >= room.Questions.Count)
                            {
                                string resultText = "Игра окончена!\n";
                                foreach (var player in room.PlayerScores)
                                {
                                    resultText += $"Игрок {player.Key}: {player.Value} очков\n";
                                }
                                resultText += "Напишите /create, чтобы сыграть еще раз.";

                                foreach (var playerId in room.PlayerId)
                                {
                                    await botClient.SendMessage(playerId, resultText, cancellationToken: cancellationToken);
                                }
                                rooms.Remove(roomCode);
                                foreach (var p in room.PlayerId) playerRooms.Remove(p);
                            }
                            else
                            {
                                await SendMultiplayerQestion(botClient, roomCode, cancellationToken);
                            }
                        }
                    }
                    // --- ОДИНОЧНАЯ ИГРА ---
                    else if (userStates.ContainsKey(chatId))
                    {
                        var state = userStates[chatId];
                        var currentQuestion = state.Questions[state.CurrentQuestionIndex];
                        int selectedAnswer = int.Parse(data.Replace("ans_", ""));

                        if (selectedAnswer == currentQuestion.CorrectOptionsText)
                        {
                            state.Score++;
                            await botClient.AnswerCallbackQuery(callbackQuery.Id, "Правильно! ✅", cancellationToken: cancellationToken);
                        }
                        else
                        {
                            await botClient.AnswerCallbackQuery(callbackQuery.Id, "Неправильно! ❌", cancellationToken: cancellationToken);
                        }

                        await botClient.DeleteMessage(chatId, messageId, cancellationToken: cancellationToken);
                        state.CurrentQuestionIndex++;
                        await SendNextQuestion(botClient, chatId, cancellationToken);
                    }
                    else
                    {
                        await botClient.AnswerCallbackQuery(callbackQuery.Id, "Напиши /play или /create, чтобы начать.", cancellationToken: cancellationToken);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
            }
        }
        static async Task SendNextQuestion(ITelegramBotClient botClient, long chatId, CancellationToken cancellationToken)
        {
            var state = userStates[chatId];
            state.QuestionStartNow = DateTime.Now;
            if (state.CurrentQuestionIndex >= state.Questions.Count)
            {
                await botClient.SendMessage(chatId, $"Игра окончена! Твой результат: {state.Score} из {state.Questions.Count}.\nНапиши /play, чтобы сыграть еще раз.", cancellationToken: cancellationToken);
                userStates.Remove(chatId); 
                return;
            }

            var currentQuestion = state.Questions[state.CurrentQuestionIndex];
            string correct = currentQuestion.Options[currentQuestion.CorrectOptionsText];
            Random rnd = new Random();
            currentQuestion.Options = currentQuestion.Options.OrderBy(x => rnd.Next()).ToArray();
            currentQuestion.CorrectOptionsText = Array.IndexOf(currentQuestion.Options, correct);
            var buttons = new List<InlineKeyboardButton[]>();
            for (int i = 0; i < currentQuestion.Options.Length; i++)
            {
                buttons.Add(new[] {
                    InlineKeyboardButton.WithCallbackData(currentQuestion.Options[i], $"ans_{i}")
                });
            }

            var keyboard = new InlineKeyboardMarkup(buttons);

            await botClient.SendMessage(
                chatId: chatId,
                text: $"Вопрос {state.CurrentQuestionIndex + 1}:\n{currentQuestion.text}",
                replyMarkup: keyboard,
                cancellationToken: cancellationToken
            );
        }
        static async Task SendMultiplayerQestion(ITelegramBotClient botClient,string roomCode,CancellationToken cancellationToken)
        {
            var room = rooms[roomCode];
            room.QestionStartNow = DateTime.Now;
            var buttons = new List<InlineKeyboardButton[]>();
            var currentqestion = room.Questions[room.currentQestionIndex];
            for(int i = 0; i < currentqestion.Options.Length; i++)
            {
                buttons.Add(new[] { InlineKeyboardButton.WithCallbackData(currentqestion.Options[i], $"ans_{i}") });
                

            }
            var keyboard = new InlineKeyboardMarkup(buttons);
            foreach(var playerId in room.PlayerId)
            {
                await botClient.SendMessage(chatId: playerId, text: $"Вопрос {room.currentQestionIndex + 1}:\n{currentqestion.text}",
                    replyMarkup: keyboard,
                    cancellationToken: cancellationToken);
            }

        }

        static async Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
        }
    }
    internal class UserState
    {
        public int CurrentQuestionIndex { get; set; } = 0;
        public int Score { get; set; } = 0;
        public DateTime QuestionStartNow { get; set; }
        public List<Qestion> Questions { get; set; } = new List<Qestion>();
    }
    internal class QuizDbContext : DbContext
    {
        public DbSet<MatchResult> Matches { get; set; }
        public DbSet<DbQestions> Qestions { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("DataSource=quiz.db");
        }
    }
}