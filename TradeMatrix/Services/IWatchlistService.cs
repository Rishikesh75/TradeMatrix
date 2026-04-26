using System.Collections.ObjectModel;
using TradeMatrix.Models;

namespace TradeMatrix.Services;

public interface IWatchlistService
{
    ObservableCollection<WatchlistListDefinition> ListDefinitions { get; }
    ObservableCollection<WatchlistEntry> Entries { get; }

    bool AddList(WatchlistSurface surface, string name, out Guid listId);
    bool AddEntry(WatchlistSurface surface, Guid listId, string symbol, out string? error);
    bool RemoveEntry(Guid id);
    string? GetListName(Guid listId);
    Guid? GetDefaultListId(WatchlistSurface surface);
    IEnumerable<WatchlistListDefinition> ListsFor(WatchlistSurface surface);
}
