using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StudentCRM.Pages.Students
{
    // This page handles deleting a student record from the database
    public class DeleteModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string DepartmentName { get; set; } = "";

        public DeleteModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OnGet(int id)
        {
            // Load student details to show before deleting
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"SELECT s.StudentID, s.FullName, s.Email, 
                             d.DepartmentName 
                             FROM Students s
                             JOIN Departments d ON s.DepartmentID = d.DepartmentID
                             WHERE s.StudentID = @Id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                StudentId = (int)reader["StudentID"];
                FullName = reader["FullName"].ToString()!;
                Email = reader["Email"].ToString()!;
                DepartmentName = reader["DepartmentName"].ToString()!;
            }
        }

        public IActionResult OnPost()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            // First delete related complaints
            string deleteComplaintsQuery = "DELETE FROM Complaints WHERE StudentID = @StudentID";
            using var deleteComplaintsCmd = new SqlCommand(deleteComplaintsQuery, conn);
            deleteComplaintsCmd.Parameters.AddWithValue("@StudentID", StudentId);
            deleteComplaintsCmd.ExecuteNonQuery();

            // Then delete the student
            string deleteStudentQuery = "DELETE FROM Students WHERE StudentID = @StudentID";
            using var deleteStudentCmd = new SqlCommand(deleteStudentQuery, conn);
            deleteStudentCmd.Parameters.AddWithValue("@StudentID", StudentId);
            deleteStudentCmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}