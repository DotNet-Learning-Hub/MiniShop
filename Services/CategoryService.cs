using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Enums;
using MiniShop.Repository.Contracts;
using MiniShop.Services.Contracts;

namespace MiniShop.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;

    public CategoryService(ICategoryRepository categories)
    {
        _categories = categories;
    }

    public Result<List<Category>> GetAll()
    {
        return Result<List<Category>>.Success(_categories.GetAll(), "Categories loaded.");
    }

    public Result<Category> Add(User? admin, string name)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<Category>.Failure("Admin access required.");
        name = name.Trim();
        if (name.Length == 0 || _categories.FindByName(name) != null)
            return Result<Category>.Failure("Category name is empty or already exists.");

        Category category = new Category(_categories.GetNextId(), name);
        if (!_categories.Add(category))
            return Result<Category>.Failure("Category could not be added.");
        return Result<Category>.Success(category, "Category added.");
    }

    public Result<Category> Rename(User? admin, int id, string name)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<Category>.Failure("Admin access required.");
        Category? category = _categories.FindById(id);
        if (category == null)
            return Result<Category>.Failure("Category not found.");
        name = name.Trim();
        Category? existing = _categories.FindByName(name);
        if (name.Length == 0 || (existing != null && existing.Id != id))
            return Result<Category>.Failure("Category name is empty or already exists.");

        category.Rename(name);
        if (!_categories.Update(category))
            return Result<Category>.Failure("Category not found.");
        return Result<Category>.Success(category, "Category renamed.");
    }
}
