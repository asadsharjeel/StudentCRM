using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StudentCRM.Pages.Complaints
{
    // This page handles adding a new complaint to the database
    public class CreateModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public int StudentId { get; set; }

        [BindProperty]
        public int CategoryId { get; set; }

        [BindProperty]
        public string Description { get; set; } = "";

        [BindProperty]
        public string Status { get; set; } = "Pending";

        public List<StudentDropdown> Students { get; set; } = new();
        public List<CategoryDropdown> Categories { get; set; } = new();

        public CreateModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OnGet()
        {
            // Load students and categories for dropdowns
            LoadDropdowns();
        }

        public IActionResult OnPost()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"INSERT INTO Complaints 
                            (StudentID, CategoryID, Description, Status, DateSubmitted) 
                            VALUES 
                            (@StudentID, @CategoryID, @Description, @Status, @DateSubmitted)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", StudentId);
            cmd.Parameters.AddWithValue("@CategoryID", CategoryId);
            cmd.Parameters.AddWithValue("@Description", Description);
            cmd.Parameters.AddWithValue("@Status", Status);
            cmd.Parameters.AddWithValue("@DateSubmitted", DateTime.Now);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }

        private void LoadDropdowns()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            // Load students
            string studentQuery = "SELECT StudentID, FullName FROM Students";
            using var cmd1 = new SqlCommand(studentQuery, conn);
            using var reader1 = cmd1.ExecuteReader();
            while (reader1.Read())
            {
                Students.Add(new StudentDropdown
                {
                    StudentId = (int)reader1["StudentID"],
                    FullName = reader1["FullName"].ToString()!
                });
            }
            reader1.Close();

            // Load categories
            string categoryQuery = "SELECT CategoryID, CategoryName FROM ComplaintCategories";
            using var cmd2 = new SqlCommand(categoryQuery, conn);
            using var reader2 = cmd2.ExecuteReader();
            while (reader2.Read())
            {
                Categories.Add(new CategoryDropdown
                {
                    CategoryId = (int)reader2["CategoryID"],
                    CategoryName = reader2["CategoryName"].ToString()!
                });
            }
        }
    }

    public class StudentDropdown
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
    }

    public class CategoryDropdown
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
    }
}