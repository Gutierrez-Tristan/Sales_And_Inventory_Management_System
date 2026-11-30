using Microsoft.Data.SqlClient;
using SAIMS.BusinessLogic.Repository;

namespace SAIMS.BusinessLogic
{
    public static class ProductUnitStore
    {
        // The product's Box / Pack / Kg unit, or null if it is sold per piece only
        public static (string Name, int Pieces, decimal Price)? Get(int productId)
        {
            using var conn = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand(
                @"SELECT TOP 1 UnitName, PiecesPerUnit, Price FROM tblProductUnit
                  WHERE ProductID=@id AND UnitName<>'Piece'", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            conn.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return (r.GetString(0), r.GetInt32(1), r.GetDecimal(2));
        }

        // unit = "None" removes the extra unit
        public static void Save(int productId, string unit, int pieces, decimal price)
        {
            using var conn = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand(
                @"SET XACT_ABORT ON;
                  BEGIN TRANSACTION;
                  DELETE FROM tblProductUnit WHERE ProductID=@id AND UnitName<>'Piece';
                  IF @unit <> 'None'
                      INSERT INTO tblProductUnit (ProductID, UnitName, PiecesPerUnit, Price)
                      VALUES (@id, @unit, @pieces, @price);
                  COMMIT TRANSACTION;", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.Parameters.AddWithValue("@unit", unit);
            cmd.Parameters.AddWithValue("@pieces", pieces);
            cmd.Parameters.AddWithValue("@price", price);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}