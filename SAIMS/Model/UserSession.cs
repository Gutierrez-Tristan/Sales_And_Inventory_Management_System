namespace SAIMS.Model
{
    public static class UserSession
    {
        public static UserModel? Current { get; set; }

        public static bool IsAdmin => Current?.Role == "Admin";
        public static bool IsCashier => Current?.Role == "Cashier";
    }
}