using System.Collections.Generic;

namespace StudentManagementApp
{
    public class StudentsForm : CrudFormBase
    {
        public StudentsForm() : base("Students", "tblStudents", "StudentID", new List<EditableColumn>
        {
            new EditableColumn("StudentName", "Student Name", FieldType.Text),
            new EditableColumn("DateOfBirth", "Date Of Birth", FieldType.Date),
            new EditableColumn("City", "City", FieldType.Text),
            new EditableColumn("Age", "Age", FieldType.Integer, 18),
            new EditableColumn("YearOfEnroll", "Year Of Enroll", FieldType.Integer, 2024),
            new EditableColumn("Major", "Major", FieldType.Text),
            new EditableColumn("GPA", "GPA", FieldType.Decimal, 0m)
        })
        { }
    }
}
