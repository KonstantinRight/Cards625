using Cards625.Core.Models;

namespace Cards625.Core.Services;
public interface ICardStorage
{
    Card? GetById(int id);
    List<Card> GetByCategory(Category category);
    List<Card> GetByCategories(IEnumerable<Category> categories);
    void Add(Card card);
    void Remove(Card card);
    void Update(Card card);
}