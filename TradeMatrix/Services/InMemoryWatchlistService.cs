using System.Collections.ObjectModel;
using System.Collections.Specialized;
using TradeMatrix.Models;

namespace TradeMatrix.Services;

public sealed class InMemoryWatchlistService : IWatchlistService
{
    public ObservableCollection<WatchlistListDefinition> ListDefinitions { get; } = new();
    public ObservableCollection<WatchlistEntry> Entries { get; } = new();

    public InMemoryWatchlistService()
    {
        foreach (var surface in new[] { WatchlistSurface.Stocks, WatchlistSurface.Fno, WatchlistSurface.MutualFunds })
        {
            AddListInternal(surface, "Default", out _);
            AddListInternal(surface, "Favorites", out _);
        }
    }

    public IEnumerable<WatchlistListDefinition> ListsFor(WatchlistSurface surface) =>
        ListDefinitions.Where(l => l.Surface == surface);

    public string? GetListName(Guid listId) =>
        ListDefinitions.FirstOrDefault(l => l.Id == listId)?.Name;

    public Guid? GetDefaultListId(WatchlistSurface surface) =>
        ListDefinitions.FirstOrDefault(l => l.Surface == surface && l.Name == "Default")?.Id
        ?? ListDefinitions.FirstOrDefault(l => l.Surface == surface)?.Id;

    public bool AddList(WatchlistSurface surface, string name, out Guid listId)
    {
        listId = Guid.Empty;
        name = name.Trim();
        if (name.Length == 0)
            return false;
        if (ListDefinitions.Any(l => l.Surface == surface && l.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return false;

        listId = AddListInternal(surface, name, out _);
        return true;
    }

    private Guid AddListInternal(WatchlistSurface surface, string name, out bool added)
    {
        added = true;
        var id = Guid.NewGuid();
        ListDefinitions.Add(new WatchlistListDefinition
        {
            Id = id,
            Surface = surface,
            Name = name
        });
        return id;
    }

    public bool AddEntry(WatchlistSurface surface, Guid listId, string symbol, out string? error)
    {
        error = null;
        symbol = symbol.Trim().ToUpperInvariant();
        if (symbol.Length == 0)
        {
            error = "Enter a symbol.";
            return false;
        }

        var list = ListDefinitions.FirstOrDefault(l => l.Id == listId && l.Surface == surface);
        if (list is null)
        {
            error = "List not found.";
            return false;
        }

        if (Entries.Any(e => e.ListId == listId && e.Symbol == symbol))
        {
            error = "Symbol is already in this list.";
            return false;
        }

        Entries.Add(new WatchlistEntry
        {
            Id = Guid.NewGuid(),
            ListId = listId,
            Surface = surface,
            Symbol = symbol,
            ListName = list.Name,
            AddedAt = DateTime.Now
        });
        return true;
    }

    public bool RemoveEntry(Guid id)
    {
        var e = Entries.FirstOrDefault(x => x.Id == id);
        if (e is null)
            return false;
        return Entries.Remove(e);
    }
}
