using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizBot.models
{
    internal class GameRoom
    {
        public string RoomCode { get; set; }
        public List<long> PlayerId { get; set; }
        public int currentQestionIndex { get; set; }
        public Dictionary<long,int> PlayerAnswers { get; set; }
        public Dictionary<long,int> PlayerScores { get; set; }
        public List<Qestion> Questions { get; set; }
        public DateTime QestionStartNow { get; set; }
        public GameRoom(string roomCode, List<long> PlayerId, int currentQestionIndex, Dictionary<long, int> PlayersAnswers, Dictionary<long, int> PlayersScore, List<Qestion> Questions)
        {
            this.RoomCode = roomCode;
            this.PlayerId = PlayerId;
            this.currentQestionIndex = currentQestionIndex;
            this.PlayerAnswers = PlayersAnswers;
            this.PlayerScores = PlayersScore;
            this.Questions = Questions;
        }
    }
}
