using Cards625.Core.Database;
using Cards625.Core.Models;

namespace Cards625.Core.Services;
public class CardStorage : ICardStorage
{
    private readonly CardsContext _context;
    public CardStorage(CardsContext context)
    {
        _context = context;
    }
    public List<Card> GetByCategory(Category category)
    {
        return _context.Cards.Where(x => x.Category == category).ToList();
    }
    public void Add(Card card)
    {
        _context.Cards.Add(card);
        _context.SaveChanges();
    }
    public void Remove(Card card)
    {
        _context.Cards.Remove(card);
        _context.SaveChanges();
    }
    public void Update(Card card)
    {
        _context.Cards.Update(card);
        _context.SaveChanges();
    }
}