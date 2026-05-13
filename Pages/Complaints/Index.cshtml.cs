using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace StudentCRM.Pages.Complaints
{
    // This page loads and displays all complaints from the database
    public class IndexModel : PageModel
    {
        private readonly string _connectionString;

        public List<ComplaintViewModel> Complaints { get; set; } = new();

        public IndexModel(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OnGet()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"SELECT c.ComplaintID, s.FullName AS StudentName,
                             cc.CategoryName, c.Description, 
                             c.Status, c.DateSubmitted
                             FROM Complaints c
                             JOIN Students s ON c.StudentID = s.StudentID
                             JOIN ComplaintCategories cc ON c.CategoryID = cc.CategoryID";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Complaints.Add(new ComplaintViewModel
                {
                    ComplaintId = (int)reader["ComplaintID"],
                    StudentName = reader["StudentName"].ToString()!,
                    CategoryName = reader["CategoryName"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    Status = reader["Status"].ToString()!,
                    CreatedAt = (DateTime)reader["DateSubmitted"]
                });
            }
        }
    }

    public class ComplaintViewModel
    {
        public int ComplaintId { get; set; }
        public string StudentName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}