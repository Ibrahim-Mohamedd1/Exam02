using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Questions
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }

        public List <Answer> AnswerList { get; set; }
        public Answer CorrectAns { get; set; }


        public Question(string header, string body , int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = new List<Answer>();
        }

        public abstract void Display();

        public object Clone()
        {
            return MemberwiseClone();
        }

        public int CompareTo(Question? other)
        {
            return Mark.CompareTo(other.Mark);
        }

        public override string ToString() 
        {
            return Header + ": " + Body + " (" + Mark + " Marks)";
        }
    }
}
