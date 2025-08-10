using AuthWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuthWebApp.Pages;

public class IndexModel : PageModel
{
    private readonly AuthService _authService;
    
    public IndexModel(AuthService authService)
    {
        _authService = authService;
    }
    
    [BindProperty]
    public string Username { get; set; }
    
    [BindProperty]
    public string Password { get; set; }
    
    public string Message { get; set; }
    
    public void OnGet()
    {
    }
    
    public IActionResult OnPost()
    {
        if (_authService.ValidateUser(Username, Password))
        {
            return RedirectToPage("/Welcome");
        }
        
        Message = "Usuario o contraseña incorrectos";
        return Page();
    }
}