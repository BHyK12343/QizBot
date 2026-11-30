using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizBot.models
{
    internal class MatchResult
    {
        public int Id { get; set; }
        public string RoomCode { get; set; } 
        public DateTime PlayedAt { get; set; } 
        public long Player1Id { get; set; }
        public int Player1Score { get; set; }
        public long Player2Id { get; set; }
        public int Player2Score { get; set; }
        public long WinnerId { get; set; }
        

    }
}
