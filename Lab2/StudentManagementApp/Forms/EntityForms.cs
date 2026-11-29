namespace StudentManagementApp.Forms
{
    public class StudentsForm : TableCrudForm
    {
        public StudentsForm() : base("tblStudents", "StudentID",
            new[] { "StudentName", "DateOfBirth", "City", "Age", "YearOfEnroll", "Major", "GPA" }, "Students") { }
    }

    public class CoursesForm : TableCrudForm
    {
        public CoursesForm() : base("tblCourses", "CourseID", new[] { "CourseName", "Credits", "DepartmentID", "InstructorID" }, "Courses") { }

        // Show the department / instructor names next to their IDs.
        protected override string SelectSql =>
            "SELECT c.CourseID, c.CourseName, c.Credits, c.DepartmentID, d.DepartmentName, c.InstructorID, i.InstructorName " +
            "FROM tblCourses c JOIN tblDepartments d ON d.DepartmentID = c.DepartmentID " +
            "JOIN tblInstructors i ON i.InstructorID = c.InstructorID";
    }

    public class InstructorsForm : TableCrudForm
    {
        public InstructorsForm() : base("tblInstructors", "InstructorID", new[] { "InstructorName", "DepartmentID" }, "Instructors") { }

        protected override string SelectSql =>
            "SELECT i.InstructorID, i.InstructorName, i.DepartmentID, d.DepartmentName " +
            "FROM tblInstructors i JOIN tblDepartments d ON d.DepartmentID = i.DepartmentID";
    }

    public class DepartmentsForm : TableCrudForm
    {
        public DepartmentsForm() : base("tblDepartments", "DepartmentID", new[] { "DepartmentName" }, "Departments") { }
    }
}
