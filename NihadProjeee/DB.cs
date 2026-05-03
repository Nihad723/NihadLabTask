using System;
using System.Collections.Generic;

public class DB
{
    public List<Teacher> Teachers { get; set; }
    public List<Student> Students { get; set; }
    public List<TeacherStudentSemester> Relations { get; set; }

    public int TeacherCount { get; private set; }
    public int StudentCount { get; private set; }

    public DB()
    {
        Teachers = new List<Teacher>();
        Students = new List<Student>();
        Relations = new List<TeacherStudentSemester>();
    }

    public void AddTeacher(Teacher teacher)
    {
        Teachers.Add(teacher);
        TeacherCount++;
    }

    public void AddStudent(Student student)
    {
        Students.Add(student);
        StudentCount++;
    }

    public void AddRelation(Teacher teacher, Student student, string semester)
    {
        TeacherStudentSemester relation = new TeacherStudentSemester(teacher, student, semester);

        Relations.Add(relation);
        teacher.StudentRelations.Add(relation);
        student.TeacherRelations.Add(relation);
    }

    public void ShowStatistics()
    {
        Console.WriteLine($"Teacher count: {TeacherCount}");
        Console.WriteLine($"Student count: {StudentCount}");
    }

    public void ShowRelations()
    {
        foreach (TeacherStudentSemester relation in Relations)
        {
            Console.WriteLine($"{relation.Teacher.Name} teaches {relation.Student.Name} in {relation.Semester}");
        }
    }
}