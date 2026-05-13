using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StudentCRM.Pages.Students
{
    // This page loads and displays all students from the database
    public class IndexModel : PageModel
    {
        private readonly string _connectionString;

        public List<StudentViewModel> Students { get; set; } = new();

        public IndexModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OnGet()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"SELECT s.StudentID, s.FullName, s.Email, 
                             d.DepartmentName 
                             FROM Students s
                             JOIN Departments d ON s.DepartmentID = d.DepartmentID";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Students.Add(new StudentViewModel
                {
                    StudentId = (int)reader["StudentID"],
                    FullName = reader["FullName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    DepartmentName = reader["DepartmentName"].ToString()!
                });
            }
        }
    }

    public class StudentViewModel
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string DepartmentName { get; set; } = "";
    }
}