using Exam02.Questions;
using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Exams
{
    internal class Final_Exam : Base_Exam
    {
        private int ansId;

        public Final_Exam(int time, int no_of_Question) : base(time, no_of_Question)
        {

        }

        public override void showExam()
        {
            int score = 0;

            Console.WriteLine("________FINAl EXAM________");

            foreach (Question question in Questions)
            {
                question.Display();
                Console.WriteLine("Your Answer : ");

                if (question.CorrectAns != null && ansId == question.CorrectAns.Answer_ID) 
                {
                    score += question.Mark;
                }
            }
            Console.WriteLine($"Your Score : {score} and Total Marks {Get_Total_Marks} ");
        }

        private int Get_Total_Marks()
        { 
            int total = 0;

            foreach (Question question in Questions) 
                total += question.Mark;
            return total;
        }
    }
}
