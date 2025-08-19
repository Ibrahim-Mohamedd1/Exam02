using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Answers
{
    internal class Answer
    {
        public int Answer_ID { get; set; }
        public string Answer_Text { get; set; }

        public Answer(int id , string text) 
        {
            Answer_ID = id;
            Answer_Text = text;
        }

        public override string ToString()
        {
            return $"{Answer_ID} , {Answer_Text}";
        }
    }
}
