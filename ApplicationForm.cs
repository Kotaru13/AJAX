using System.ComponentModel.DataAnnotations;

namespace ApplicationForm.Models;

/// <summary>Данные, которые человек вводит в форме.</summary>
public class ApplicationFormModel
{
    [Required(ErrorMessage = "Укажите ФИО")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "ФИО должно содержать от 5 до 100 символов")]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Укажите email")]
    [EmailAddress(ErrorMessage = "Введите email в формате name@example.com")]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Укажите телефон")]
    [RegularExpression(@"^\+?[0-9\s\-()]{7,20}$", ErrorMessage = "Телефон: только цифры, пробелы, +, - и скобки")]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Укажите дату рождения")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата рождения")]
    public DateTime? BirthDate { get; set; }

    [Required(ErrorMessage = "Укажите город")]
    [StringLength(60)]
    [Display(Name = "Город")]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Выберите направление")]
    [Display(Name = "Направление")]
    public string Direction { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Не более 1000 символов")]
    [Display(Name = "О себе")]
    public string? About { get; set; }

    [Display(Name = "Согласие на обработку данных")]
    public bool Consent { get; set; }
}

/// <summary>Сохранённая заявка (анкета).</summary>
public class Submission
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public required ApplicationFormModel Data { get; init; }
    public string Number => "№ " + Id.ToString("N")[..8].ToUpper();
}
