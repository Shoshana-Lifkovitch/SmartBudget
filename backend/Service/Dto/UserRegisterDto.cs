using System.ComponentModel.DataAnnotations;

public class UserRegisterDto
{
    [Required(ErrorMessage = "חובה להזין שם")]
    public string Name { get; set; }

    [Required(ErrorMessage = "חובה להזין כתובת אימייל")]
    [EmailAddress(ErrorMessage = "פורמט האימייל אינו תקין")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "נא להזין אימייל חוקי (למשל: example@mail.com)")]
    public string Email { get; set; }

    [Required(ErrorMessage = "חובה להזין סיסמה")]
    [MinLength(6, ErrorMessage = "הסיסמה חייבת להכיל לפחות 6 תווים")]
    [MaxLength(20, ErrorMessage = "הסיסמה לא יכולה לעלות על 20 תווים")]
    public string Password { get; set; }
}