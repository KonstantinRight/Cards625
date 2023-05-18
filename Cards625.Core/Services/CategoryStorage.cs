using Cards625.Core.Database;
using Cards625.Core.Models;

namespace Cards625.Core.Services;
public class CategoryStorage : ICategoryStorage
{
    private readonly CardsContext _context;
    public CategoryStorage(CardsContext context)
    {
        _context = context;
    }

    public List<Category> GetAll()
    {
        if (!_context.Categories.Any())
        {
            var noCategory = new Category() { Name = "No Category" };
            _context.Categories.Add(noCategory);
            _context.SaveChanges();
        }
        return _context.Categories.ToList();
    }
    public void Add(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();
    }
    public void Remove(Category category)
    {
        var count = _context.Categories.Count();
        _context.Categories.Remove(category);
        if (count == 0)
        {
            var noCategory = new Category() { Name = "No Category" };
            _context.Categories.Add(noCategory);
        }
        _context.SaveChanges();
    }
    public void Update(Category category)
    {
        _context.Categories.Update(category);
        _context.SaveChanges();
    }
}
