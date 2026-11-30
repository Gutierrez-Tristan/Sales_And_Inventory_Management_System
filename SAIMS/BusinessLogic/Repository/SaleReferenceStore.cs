using Microsoft.Data.SqlClient;
using SAIMS.BusinessLogic.Repository;

namespace SAIMS.BusinessLogic
{
    public static class SaleReferenceStore
    {
        // Was this reference number already used for this payment method?
        public static bool Exists(string method, string referenceNo)
        {
            using var conn = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM tblSale WHERE PaymentMethod=@method AND ReferenceNo=@ref", conn);
            cmd.Parameters.AddWithValue("@method", method);
            cmd.Parameters.AddWithValue("@ref", referenceNo);
            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }

        // The saved reference number of a sale (null for cash sales)
        public static string? Get(int saleId)
        {
            using var conn = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand(
                "SELECT ReferenceNo FROM tblSale WHERE SaleID=@id", conn);
            cmd.Parameters.AddWithValue("@id", saleId);
            conn.Open();
            return cmd.ExecuteScalar() as string;
        }

        public static void Save(int saleId, string referenceNo)
        {
            using var conn = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand(
                "UPDATE tblSale SET ReferenceNo=@ref WHERE SaleID=@id", conn);
            cmd.Parameters.AddWithValue("@ref", referenceNo);
            cmd.Parameters.AddWithValue("@id", saleId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}