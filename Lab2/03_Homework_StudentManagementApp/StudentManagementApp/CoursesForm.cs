using System.Collections.Generic;

namespace StudentManagementApp
{
    public class CoursesForm : CrudFormBase
    {
        public CoursesForm() : base("Courses", "tblCourses", "CourseID", new List<EditableColumn>
        {
            new EditableColumn("CourseName", "Course Name", FieldType.Text),
            new EditableColumn("DepartmentID", "Department ID", FieldType.Integer, 1),
            new EditableColumn("InstructorID", "Instructor ID", FieldType.Integer, 1)
        })
        { }
    }
}
