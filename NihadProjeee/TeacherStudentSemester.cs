public class TeacherStudentSemester
{
    public Teacher Teacher { get; set; }
    public Student Student { get; set; }
    public string Semester { get; set; }

    public TeacherStudentSemester(Teacher teacher, Student student, string semester)
    {
        Teacher = teacher;
        Student = student;
        Semester = semester;
    }
}