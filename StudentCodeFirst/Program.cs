using System;

namespace StudentCodeFirst
{
    class Program
    {
        static void Main(string[] args)
        {
            // Add a new student to the database
            using (var context = new SchoolContext())
            {
                var student = new Student()
                {
                    StudentName = "Mohammed Al-Triki",
                    Age = 22
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student added successfully!");
                Console.WriteLine($"ID: {student.StudentId}");
                Console.WriteLine($"Name: {student.StudentName}");
                Console.WriteLine($"Age: {student.Age}");
            }

            Console.ReadLine();
        }
    }
}
