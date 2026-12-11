using System.Collections.Generic;

namespace StudentManagementApp
{
    public class InstructorsForm : CrudFormBase
    {
        public InstructorsForm() : base("Instructors", "tblInstructors", "InstructorID", new List<EditableColumn>
        {
            new EditableColumn("InstructorName", "Instructor Name", FieldType.Text),
            new EditableColumn("Email", "Email", FieldType.Text)
        })
        { }
    }
}
