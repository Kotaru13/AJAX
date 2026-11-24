using System.Collections.Concurrent;
using ApplicationForm.Models;

namespace ApplicationForm.Services;

public class ApplicationStore
{
    private readonly ConcurrentDictionary<Guid, Submission> _items = new();

    public Submission Add(ApplicationFormModel data)
    {
        var s = new Submission { Data = data };
        _items[s.Id] = s;
        return s;
    }

    public Submission? Get(Guid id) => _items.TryGetValue(id, out var s) ? s : null;
}
