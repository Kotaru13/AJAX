using ApplicationForm.Models;
using ApplicationForm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApplicationForm.Pages;

public class SuccessModel : PageModel
{
    private readonly ApplicationStore _store;

    public SuccessModel(ApplicationStore store) => _store = store;

    public Submission Item { get; private set; } = default!;

    public IActionResult OnGet(Guid id)
    {
        var item = _store.Get(id);
        if (item is null) return NotFound();
        Item = item;
        return Page();
    }
}
