using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELOMS.Models.ViewModels;

/// <summary>
/// The Login and Register pages share one card with both forms, so the page can slide between them.
/// Each form is rendered with its own field prefix ("Login." / "Register.") so their errors never mix.
/// </summary>
public class AuthViewModel
{
    public LoginViewModel Login { get; set; } = new();
    public RegisterViewModel Register { get; set; } = new();
    public bool ShowRegister { get; set; }
    public SelectList Departments { get; set; } = new(Array.Empty<object>());
}
