using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Assignment2
{
    public class Student
    {
        public int StudentID { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public int Grade { get; set; }

        public Student(int studentID, string name, string course, int grade)
        {
            StudentID = studentID;
            Name = name;
            Course = course;
            Grade = grade;
        }

        public override string ToString()
        {
            return $"{StudentID},{Name},{Course},{Grade}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "students.txt";


            List<Student> students = new List<Student>
            {
                new Student(101, "John", "BSIT", 89),
                new Student(102, "Maria", "BSCS", 92),
                new Student(103, "Paul", "BSIT", 75),
                new Student(104, "Ana", "BSCS", 85),
                new Student(105, "Mark", "BSIT", 90)
            };

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (Student s in students)
                {
                    writer.WriteLine(s.ToString());
                }
            }
            Console.WriteLine("Students.txt created and written successfully.\n");

            List<Student> studentListFromFile = new List<Student>();
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split(',');
                int id = int.Parse(parts[0]);
                string name = parts[1];
                string course = parts[2];
                int grade = int.Parse(parts[3]);

                studentListFromFile.Add(new Student(id, name, course, grade));
            }

            var highGrades = studentListFromFile.Where(s => s.Grade > 85).ToList();
            Console.WriteLine("Students with Grade > 85:");
            foreach (var s in highGrades)
            {
                Console.WriteLine($"{s.Name} - {s.Grade}");
            }
            Console.WriteLine();

            var sortedGrades = studentListFromFile.OrderByDescending(s => s.Grade).ToList();
            Console.WriteLine("Students sorted by Grade (Descending):");
            foreach (var s in sortedGrades)
            {
                Console.WriteLine($"{s.Name} - {s.Grade}");
            }
            Console.WriteLine();

            var studentNames = studentListFromFile.Select(s => s.Name).ToList();
            Console.WriteLine("Student Names:");
            foreach (var name in studentNames)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine();

            double averageGrade = studentListFromFile.Average(s => s.Grade);
            Console.WriteLine($"Average Grade: {averageGrade:F2}");
        }
    }
}