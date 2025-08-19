using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Questions
{
    internal class T_F_Questions : Question
    {
        public T_F_Questions(string header, string body, int mark) : base(header, body, mark)
        {
            AnswerList.Add(new Answer(1, "True"));
            AnswerList.Add(new Answer(1, "False"));
        }

        public override void Display()
        {
            Console.WriteLine(ToString());

            foreach (Answer answer in AnswerList)
                Console.WriteLine(answer.ToString());
        }
    }
}
