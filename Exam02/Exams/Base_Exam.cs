using Exam02.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Exams
{
    public abstract class Base_Exam
    {
        public int Time { get; set; }
        public int No_Of_Question { get; set; }
        public List<Question> Questions{ get; set; }

        protected Base_Exam(int time, int no_of_Question)
        {
          Time = time;
          No_Of_Question = no_of_Question;
            Questions = new List<Question>();
        }

        public abstract void showExam();
        
    }
}
