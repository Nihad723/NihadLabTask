
using System.Collections.Generic;

public class Teacher
{
    public int Id { get; set; }
    public string Name { get; set; }

    public List<TeacherStudentSemester> StudentRelations { get; set; }

    public Teacher(int id, string name)
    {
        Id = id;
        Name = name;
        StudentRelations = new List<TeacherStudentSemester>();
    }
}