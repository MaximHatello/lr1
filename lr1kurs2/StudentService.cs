using System.Collections.Generic;
using System.Linq;
using Entities;

namespace ConsoleApp.Services
{
    public class StudentService
    {
        public List<Student> FindStudentsWithIdealWeight(List<Student> students)
        {
            return students.Where(s => s.HasIdealWeight()).ToList();
        }

        public int CountStudentsWithIdealWeight(List<Student> students)
        {
            return students.Count(s => s.HasIdealWeight());
        }
    }
}
