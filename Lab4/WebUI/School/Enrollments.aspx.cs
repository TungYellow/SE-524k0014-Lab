using System;
using System.Linq;
using System.Web.UI.WebControls;
using BLL;

namespace WebUI.School
{
    /// <summary>Homework sub-form: enrollments of the selected course via EnrollmentService (BLL).</summary>
    public partial class Enrollments : SecurePage
    {
        private readonly EnrollmentService _enrollments = new EnrollmentService();
        private readonly StudentService _students = new StudentService();
        private readonly CourseService _courses = new CourseService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            var courses = _courses.GetAll();
            ddlCourses.DataSource = courses; ddlCourses.DataBind();
            ddlMoveTo.DataSource = courses; ddlMoveTo.DataBind();
            ddlStudents.DataSource = _students.GetAll(); ddlStudents.DataBind();
            BindGrid();
        }

        private int CourseId => int.Parse(ddlCourses.SelectedValue);

        private void BindGrid()
        {
            if (ddlCourses.Items.Count == 0) return;
            var names = _students.GetAll().ToDictionary(s => s.StudentID, s => s.StudentName);
            gvEnrollments.DataSource = _enrollments.GetByCourse(CourseId)
                .Select(x => new { x.StudentID, StudentName = names.TryGetValue(x.StudentID, out var n) ? n : "?" }).ToList();
            gvEnrollments.DataBind();
        }

        private void Run(Action action, string ok)
        {
            try { action(); ShowMessage(ok); BindGrid(); }
            catch (BusinessException ex) { ShowMessage(ex.Message, false); }
            catch (Exception ex) { ShowMessage("Error: " + ex.GetBaseException().Message, false); }
        }

        protected void ddlCourses_SelectedIndexChanged(object sender, EventArgs e) => BindGrid();

        protected void btnAdd_Click(object sender, EventArgs e) =>
            Run(() => _enrollments.Enroll(int.Parse(ddlStudents.SelectedValue), CourseId), "Student enrolled.");

        protected void gvEnrollments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "MoveRow" && e.CommandName != "DeleteRow") return;
            int studentId = (int)gvEnrollments.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
            if (e.CommandName == "DeleteRow")
                Run(() => _enrollments.Remove(studentId, CourseId), "Enrollment removed.");
            else
                Run(() => _enrollments.Move(studentId, CourseId, int.Parse(ddlMoveTo.SelectedValue)), "Enrollment moved.");
        }
    }
}
