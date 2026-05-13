using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StudentCRM.Pages.Complaints
{
    // This page handles editing an existing complaint record
    public class EditModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public int ComplaintId { get; set; }

        [BindProperty]
        public int StudentId { get; set; }

        [BindProperty]
        public int CategoryId { get; set; }

        [BindProperty]
        public string Description { get; set; } = "";

        [BindProperty]
        public string Status { get; set; } = "";

        public List<StudentDropdown> Students { get; set; } = new();
        public List<CategoryDropdown> Categories { get; set; } = new();

        public EditModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OnGet(int id)
        {
            // Load existing complaint data
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"SELECT ComplaintID, StudentID, CategoryID, 
                             Description, Status 
                             FROM Complaints 
                             WHERE ComplaintID = @Id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                ComplaintId = (int)reader["ComplaintID"];
                StudentId = (int)reader["StudentID"];
                CategoryId = (int)reader["CategoryID"];
                Description = reader["Description"].ToString()!;
                Status = reader["Status"].ToString()!;
            }
            reader.Close();

            LoadDropdowns(conn);
        }

        public IActionResult OnPost()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"UPDATE Complaints 
                             SET StudentID = @StudentID,
                                 CategoryID = @CategoryID,
                                 Description = @Description,
                                 Status = @Status
                             WHERE ComplaintID = @ComplaintID";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", StudentId);
            cmd.Parameters.AddWithValue("@CategoryID", CategoryId);
            cmd.Parameters.AddWithValue("@Description", Description);
            cmd.Parameters.AddWithValue("@Status", Status);
            cmd.Parameters.AddWithValue("@ComplaintID", ComplaintId);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }

        private void LoadDropdowns(SqlConnection conn)
        {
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
}