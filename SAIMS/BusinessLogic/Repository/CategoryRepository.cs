using Microsoft.Data.SqlClient;
using SAIMS.Model;

namespace SAIMS.BusinessLogic.Repository
{
    internal class CategoryRepository
    {
        private const string ConnStr = DbConfig.ConnStr;

        public List<CategoryModel> GetAll(string? search = null)
        {
            const string sql = @"
                SELECT c.CategoryID, c.Name, COUNT(p.ProductID) AS ProductCount
                FROM tblCategory c
                LEFT JOIN tblProduct p ON p.CategoryID = c.CategoryID
                WHERE (@search IS NULL OR c.Name LIKE '%' + @search + '%')
                GROUP BY c.CategoryID, c.Name
                ORDER BY c.Name";

            var list = new List<CategoryModel>();
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search",
                string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim());

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new CategoryModel
                {
                    CategoryID = r.GetInt32(0),
                    Name = r.GetString(1),
                    ProductCount = r.GetInt32(2)
                });
            }
            return list;
        }

        // Is there already another category with this name? (exceptId = 0 when adding)
        public bool NameExists(string name, int exceptId)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM tblCategory WHERE Name=@name AND CategoryID<>@id", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", exceptId);
            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }

        public void Add(string name)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand("INSERT INTO tblCategory (Name) VALUES (@name)", conn);
            cmd.Parameters.AddWithValue("@name", name);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public bool Update(int id, string name)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(
                "UPDATE tblCategory SET Name=@name WHERE CategoryID=@id", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool InUse(int id)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM tblProduct WHERE CategoryID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand("DELETE FROM tblCategory WHERE CategoryID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}