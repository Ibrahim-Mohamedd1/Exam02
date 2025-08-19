using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Questions
{
    internal class MCQ_Question : Question
    {
        public MCQ_Question(string header, string body, int mark, List<Answer> options, Answer correct) : base(header, body, mark)
        {
            AnswerList = options;
            CorrectAns = correct;
        }

        public override void Display()
        {
            Console.WriteLine(ToString());

            foreach(Answer answer in AnswerList)
                Console.WriteLine(answer.ToString());
        }
    }
}
