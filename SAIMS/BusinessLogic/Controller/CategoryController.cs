using Microsoft.Data.SqlClient;
using SAIMS.BusinessLogic.Repository;
using SAIMS.Model;

namespace SAIMS.BusinessLogic
{
    public class CategoryController
    {
        private const int MaxNameLength = 50;

        private readonly CategoryRepository _repo = new();

        public List<CategoryModel> GetAll(string? search = null) => _repo.GetAll(search);

        // Each method returns null when it worked, otherwise the error message
        public string? Add(string name)
        {
            name = (name ?? "").Trim();
            string? error = Validate(name);
            if (error != null) return error;
            if (_repo.NameExists(name, 0)) return "This category already exists.";

            _repo.Add(name);
            return null;
        }

        public string? Update(int id, string name)
        {
            name = (name ?? "").Trim();
            string? error = Validate(name);
            if (error != null) return error;
            if (_repo.NameExists(name, id)) return "Another category already has this name.";

            return _repo.Update(id, name) ? null : "Category not found.";
        }

        public string? Delete(int id)
        {
            if (_repo.InUse(id))
                return "This category is used by products, so it cannot be deleted. " +
                       "Move those products to another category first.";

            try { return _repo.Delete(id) ? null : "Category not found."; }
            catch (SqlException) { return "This category is still used by other records and cannot be deleted."; }
        }

        private static string? Validate(string name)
        {
            if (name.Length == 0) return "Enter the category name.";
            if (name.Length > MaxNameLength) return $"Category name is too long ({MaxNameLength} characters max).";
            return null;
        }
    }
}