
using System;

public class Program
{
    public static void Main()
    {
        DB db = new DB();

        Teacher teacher1 = new Teacher(1, "Mr. Ali");
        Teacher teacher2 = new Teacher(2, "Ms. Leyla");

        Student student1 = new Student(1, "Murad");
        Student student2 = new Student(2, "Aysel");
        Student student3 = new Student(3, "Nihad");

        db.AddTeacher(teacher1);
        db.AddTeacher(teacher2);

        db.AddStudent(student1);
        db.AddStudent(student2);
        db.AddStudent(student3);

        db.AddRelation(teacher1, student1, "First Semester");
        db.AddRelation(teacher1, student2, "First Semester");
        db.AddRelation(teacher1, student3, "First Semester");

        db.AddRelation(teacher2, student1, "Second Semester");
        db.AddRelation(teacher2, student3, "Second Semester");

        db.ShowStatistics();

        Console.WriteLine();

        db.ShowRelations();
    }
}