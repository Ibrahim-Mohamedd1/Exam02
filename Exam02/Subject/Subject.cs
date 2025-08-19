using Exam02.Exams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Subject
{
    public class Subject
    {
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }

        public Subject(int id, string name)
        {
           SubjectID = id;
            SubjectName = name;
        }

        public void CreateExame(Base_Exam exam)
        {
            Base_Exam = exam;
        }

        public override string ToString()
        {
            return $"{SubjectID} , {SubjectName}";
        }
    }
}
