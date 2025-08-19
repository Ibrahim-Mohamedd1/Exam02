
using Exam02.Answers;
using Exam02.Exams;
using Exam02.Questions;
using Exam02.Subjectt;

namespace Exam02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             1) class question
            2) base class que
            3) ans class
            4)base calss exam
            5)sub calss
             */

            Console.Write("Enter Subject Id: ");
            int subId = int.Parse(Console.ReadLine());

            Console.Write("Enter Subject Name: ");
            string subName = Console.ReadLine();

            Subject subject = new Subject(subId, subName);

            Console.Write("Choose Exam Type (1 = Final, 2 = Practical): ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Enter Exam Time (minutes): ");
            int time = int.Parse(Console.ReadLine());

            Console.Write("Enter number of questions: ");
            int numQ = int.Parse(Console.ReadLine());

            Base_Exam exam;
            if (examType == 1)
                exam = new Final_Exam(time, numQ);
            else
                exam = new Practical_Exam(time, numQ);

            for (int i = 0; i < numQ; i++)
            {
                Console.WriteLine($"\n--- Enter Question {i + 1} ---");

                if (examType == 1) 
                {
                    Console.Write("Choose Question Type (1 = MCQ, 2 = True/False): ");
                    int qType = int.Parse(Console.ReadLine());

                    Console.Write("Enter Question Body: ");
                    string body = Console.ReadLine();

                    Console.Write("Enter Mark: ");
                    int mark = int.Parse(Console.ReadLine());

                    if (qType == 1) 
                    {
                        Console.Write("Enter number of options: ");
                        int numOptions = int.Parse(Console.ReadLine());

                        List<Answer> options = new List<Answer>();
                        for (int j = 0; j < numOptions; j++)
                        {
                            Console.Write($"Option {j + 1}: ");
                            string opt = Console.ReadLine();
                            options.Add(new Answer(j + 1, opt));
                        }

                        Console.Write("Enter correct option number: ");
                        int correctId = int.Parse(Console.ReadLine());
                        Answer correctAns = options[correctId - 1];

                        exam.Questions.Add(new MCQ_Question("Q" + (i + 1), body, mark, options, correctAns));
                    }
                    else
                    {
                        True_False_Questions q = new True_False_Questions("Q" + (i + 1), body, mark);
                        Console.Write("Enter correct answer (1 = True, 2 = False): ");
                        int correct = int.Parse(Console.ReadLine());
                        q.CorrectAns = q.AnswerList[correct - 1];
                        exam.Questions.Add(q);
                    }
                }
                else
                {
                    Console.Write("Enter Question Body: ");
                    string body = Console.ReadLine();

                    Console.Write("Enter Mark: ");
                    int mark = int.Parse(Console.ReadLine());

                    Console.Write("Enter number of options: ");
                    int numOptions = int.Parse(Console.ReadLine());

                    List<Answer> options = new List<Answer>();
                    for (int j = 0; j < numOptions; j++)
                    {
                        Console.Write($"Option {j + 1}: ");
                        string opt = Console.ReadLine();
                        options.Add(new Answer(j + 1, opt));
                    }

                    Console.Write("Enter correct option number: ");
                    int correctId = int.Parse(Console.ReadLine());
                    Answer correctAns = options[correctId - 1];

                    exam.Questions.Add(new MCQ_Question("Q" + (i + 1), body, mark, options, correctAns));
                }
            }

            subject.CreateExame(exam);

            Console.Write("\nDo you want to take the exam now? (y/n): ");
            string takeExam = Console.ReadLine();

            if (takeExam.ToLower() == "y")
            {
                DateTime start = DateTime.Now; 

                subject.Exam.showExam();

                DateTime end = DateTime.Now;   
                TimeSpan spent = end - start;

                Console.WriteLine($"\nYou spent {spent.Minutes} minutes and {spent.Seconds} seconds in the exam.");
            }
            else
            {
                Console.WriteLine("Exam saved. You can take it later.");
            }
        }
    }
}
