using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StudentCRM.Pages.Students
{
    // This page handles adding a new student to the database
    public class CreateModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public string FullName { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public int DepartmentId { get; set; }

        public List<DepartmentViewModel> Departments { get; set; } = new();

        public CreateModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OnGet()
        {
            // Load departments for dropdown
            LoadDepartments();
        }

        public IActionResult OnPost()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = "INSERT INTO Students (FullName, Email, DepartmentID) VALUES (@FullName, @Email, @DepartmentID)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", FullName);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@DepartmentID", DepartmentId);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }

        private void LoadDepartments()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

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

    public class DepartmentViewModel
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = "";
    }
}