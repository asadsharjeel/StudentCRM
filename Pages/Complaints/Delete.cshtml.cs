using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StudentCRM.Pages.Complaints
{
    // This page handles deleting a complaint record from the database
    public class DeleteModel : PageModel
    {
        private readonly string _connectionString;

        [BindProperty]
        public int ComplaintId { get; set; }
        public string StudentName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "";

        public DeleteModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OnGet(int id)
        {
            // Load complaint details to show before deleting
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"SELECT c.ComplaintID, s.FullName AS StudentName,
                             cc.CategoryName, c.Description, c.Status
                             FROM Complaints c
                             JOIN Students s ON c.StudentID = s.StudentID
                             JOIN ComplaintCategories cc ON c.CategoryID = cc.CategoryID
                             WHERE c.ComplaintID = @Id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                ComplaintId = (int)reader["ComplaintID"];
                StudentName = reader["StudentName"].ToString()!;
                CategoryName = reader["CategoryName"].ToString()!;
                Description = reader["Description"].ToString()!;
                Status = reader["Status"].ToString()!;
            }
        }

        public IActionResult OnPost()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = "DELETE FROM Complaints WHERE ComplaintID = @ComplaintID";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ComplaintID", ComplaintId);
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}