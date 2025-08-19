using Exam02.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Exams
{
    internal class Practical_Exam : Base_Exam
    {
        public Practical_Exam(int time, int no_of_Question) : base(time, no_of_Question)
        {
        }

        public override void showExam()
        {
            Console.WriteLine("________PRACTICAL EXAM________");

            foreach(Question question in Questions)
            {
                question.Display();
                Console.WriteLine("Your Answer : ");
                Console.ReadLine();
            }

            Console.WriteLine("Correct Answers");

            foreach(Question question in Questions)
                Console.WriteLine($"{question.Body} correct answer {question.CorrectAns.ToString()}");
        }
    }
}
