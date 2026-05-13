using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StudentCRM.Pages.Students
{
    // This page handles editing an existing student record
    public class EditModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public int StudentId { get; set; }

        [BindProperty]
        public string FullName { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public int DepartmentId { get; set; }

        public List<DepartmentViewModel> Departments { get; set; } = new();

        public EditModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OnGet(int id)
        {
            // Load existing student data
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = "SELECT StudentID, FullName, Email, DepartmentID FROM Students WHERE StudentID = @Id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                StudentId = (int)reader["StudentID"];
                FullName = reader["FullName"].ToString()!;
                Email = reader["Email"].ToString()!;
                DepartmentId = (int)reader["DepartmentID"];
            }

            reader.Close();
            LoadDepartments(conn);
        }

        public IActionResult OnPost()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"UPDATE Students 
                             SET FullName = @FullName, 
                                 Email = @Email, 
                                 DepartmentID = @DepartmentID 
                             WHERE StudentID = @StudentID";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", FullName);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@DepartmentID", DepartmentId);
            cmd.Parameters.AddWithValue("@StudentID", StudentId);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }

        private void LoadDepartments(SqlConnection conn)
        {
            string query = "SELECT DepartmentID, DepartmentName FROM Departments";
            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Departments.Add(new DepartmentViewModel
                {
                    DepartmentId = (int)reader["DepartmentID"],
                    DepartmentName = reader["DepartmentName"].ToString()!
                });
            }
        }
    }
}