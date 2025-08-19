using Exam02.Questions;
using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Exams
{
    public class Final_Exam : Base_Exam
    {
        private int ansId;

        public Final_Exam(int time, int no_of_Question) : base(time, no_of_Question)
        {

        }

        public override void showExam()
        {
            int score = 0;
            int total = 0;

            Console.WriteLine(" Final Exam ");
            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Your Answer : ");
                int ans = int.Parse(Console.ReadLine());

                if (q.CorrectAns != null && ans == q.CorrectAns.Answer_ID)
                {
                    score += q.Mark;
                }
                total += q.Mark;
            }

            Console.WriteLine($"\nYour Grade: {score}/{total}");
        }
    }
}
