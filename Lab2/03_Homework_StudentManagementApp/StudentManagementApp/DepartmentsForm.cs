using System.Collections.Generic;

namespace StudentManagementApp
{
    public class DepartmentsForm : CrudFormBase
    {
        public DepartmentsForm() : base("Departments", "tblDepartments", "DepartmentID", new List<EditableColumn>
        {
            new EditableColumn("DepartmentName", "Department Name", FieldType.Text)
        })
        { }
    }
}
