using Exam02.Questions;
using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Exams
{
    public class Practical_Exam : Base_Exam
    {
        public Practical_Exam(int time, int no_of_Question) : base(time, no_of_Question)
        {
        }

        public override void showExam()
        {
            Console.WriteLine("=== Practical Exam ===");

            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Your Answer : ");
                Console.ReadLine();
            }

            Console.WriteLine("\n Correct Answers ");
            foreach (var q in Questions)
            {
                Console.WriteLine($"{q.Body} → Correct Answer: {q.CorrectAns.Answer_Text}");
            }
        }
    }
}
