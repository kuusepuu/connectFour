using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BLL;
using DataAccessLayer;

namespace WebApp.Pages;

public class IndexModel : PageModel
{
    private readonly IRepository<GameSession> _sessionRepo;
    
    public IndexModel(IRepository<GameSession> sessionRepo)
    {
        _sessionRepo = sessionRepo;
    }

    public List<(string id, string description)> Sessions { get; set; } = default!;

    [BindProperty] public string SessionId { get; set; } = default!;
    
    public async void OnGetAsync()
    {
        Sessions = await _sessionRepo.ListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            await _sessionRepo.DeleteAsync(id);
        }
        
        return RedirectToPage();
    }
    
}