
using System.Collections.Generic;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public List<TeacherStudentSemester> TeacherRelations { get; set; }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
        TeacherRelations = new List<TeacherStudentSemester>();
    }
}