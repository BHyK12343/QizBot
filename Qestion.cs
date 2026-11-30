using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizBot.models
{
    internal class Qestion
    {
        public string text { get; set; }
        public string[] Options { get; set; }
        public int CorrectOptionsText { get; set; }
        public Qestion(string text, string[] options, int correctoptions)
        {
            this.text = text;
            this.Options = options;
            this.CorrectOptionsText = correctoptions;
        }
    }
}
