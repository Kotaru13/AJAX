using ApplicationForm.Models;
using ApplicationForm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ApplicationForm.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationStore _store;

    public IndexModel(ApplicationStore store) => _store = store;

    [BindProperty]
    public ApplicationFormModel Form { get; set; } = new();

    public List<SelectListItem> Directions { get; } = new()
    {
        new("Веб-разработка (ASP.NET Core)", "Веб-разработка (ASP.NET Core)"),
        new("Мобильная разработка", "Мобильная разработка"),
        new("Анализ данных", "Анализ данных"),
        new("Тестирование ПО", "Тестирование ПО"),
    };

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (Form.BirthDate is { } d && d.Date > DateTime.Today)
            ModelState.AddModelError("Form.BirthDate", "Дата рождения не может быть в будущем");

        if (!Form.Consent)
            ModelState.AddModelError("Form.Consent", "Нужно согласие на обработку данных");

        if (!ModelState.IsValid)
            return Page();

        var submission = _store.Add(Form);
        return RedirectToPage("Success", new { id = submission.Id }); // PRG: защита от повторной отправки
    }
}
