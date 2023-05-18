using Cards625.Core.Models;

namespace Cards625.Core.Services;
public interface ICategoryStorage
{
    void Add(Category category);
    List<Category> GetAll();
    void Remove(Category category);
    void Update(Category category);
}