# QizBot
#  асинхронный бот для проведения викторин как в одиночном режиме так и в режиме PvP(многопользовательская битва)
#  Основной функционал:одиночный режим: викторина с подсчетом очков,многопользовательский режим: создание комнаты с помощью '/create'( создается уникальный ключ по которуму бот обращается к комнате) подключение по '/join код команды', рейтинг '/top', личная статистка '/me', база данных с истории игроков и игр, рандомизация вопросов и ответов.
#  Стек разработки: C#(.Net 8),SQL lite, библиотека 'Telegram.Bot' (API),'Entity Framework Core' (ORM),ООП, асинхронное программирование (`async/await')
#  Для запуска потребуется установленный .NET 8 SDK.
#  1 копируйте репозиторий  git clone https://github.com/BHyK12343/QuizBot.git
#  2 перейдите в папку с проектом cd QizBot
#  3 создайте токен с помощью BotFather
#  4 Добавьте токен Windows (PowerShell): $env:token="твой_токен"
  Linux/macOS: export token"твой_токен"
#  5 после сам запуск с помощью dotnet run 
#  пример
#  <img width="499" height="145" alt="image" src="https://github.com/user-attachments/assets/783536d0-8364-4bd0-b450-aa60294ca120" />
#  одиночная игра
#  <img width="254" height="221" alt="image" src="https://github.com/user-attachments/assets/bfebc8a2-ca0d-479a-b751-043496dfc6db" />
#  многопользовательская игра
#  <img width="366" height="100" alt="image" src="https://github.com/user-attachments/assets/2c026250-f8ac-4f0c-a897-ba69b31e60bc" />
#  <img width="354" height="433" alt="image" src="https://github.com/user-attachments/assets/e0f0095b-db6c-473a-a33a-3b98618ce99d" />




