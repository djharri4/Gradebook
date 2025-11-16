using System.Collections.Generic;

namespace Gradebook
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Grade> Grades { get; set; } = new();
    }
}
