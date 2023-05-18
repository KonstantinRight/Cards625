using Cards625.Core.Models;

namespace Cards625.Core.Services;
public interface ICardStorage
{
    void Add(Card card);
    List<Card> GetByCategory(Category category);
    void Remove(Card card);
    void Update(Card card);
}