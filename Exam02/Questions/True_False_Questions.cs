using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Questions
{
    public class True_False_Questions : Question
    {
        public True_False_Questions(string header, string body, int mark) : base(header, body, mark)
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
