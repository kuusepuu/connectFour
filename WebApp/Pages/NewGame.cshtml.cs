using Microsoft.AspNetCore.Mvc.RazorPages;
using BLL;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages;
public class NewGame : PageModel
{
    private readonly IRepository<GameConfiguration> _configRepo;
    private readonly IRepository<GameSession> _sessionRepo;
    
    public NewGame(IRepository<GameConfiguration> configRepo, 
        IRepository<GameSession> sessionRepo)
    {
        _configRepo = configRepo;
        _sessionRepo = sessionRepo;
    }

    public List<(string id, string description)> Configs { get; set; } = default!;
    [BindProperty]
    public string ConfigId { get; set; } = default!;
    
    // Example
    // [BindProperty]
    // [Length(3, 32)]
    // public string Player1Name { get; set; } = default!;

    
    public async Task OnGetAsync()
    {
        Configs = await _configRepo.ListAsync();
    }
    
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Configs = await _configRepo.ListAsync();;
            return Page();
        }
        
        var conf = await _configRepo.LoadAsync(ConfigId);
        conf.RecomputeHash(); //TODO: remember your fuck up, never again
        var session = new GameSession(conf);
        await _sessionRepo.SaveAsync(session);
        
        // Use SourceFileName for JSON repos, Id for EF repos
        string redirectId = !string.IsNullOrEmpty(session.SourceFileName)
            ? session.SourceFileName
            : session.Id.ToString();
        
        // redirect to gameplay
        return RedirectToPage("./GamePlay", new { id = redirectId });
    }
    
    public async Task<IActionResult> OnPostDeleteAsync(string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            await _configRepo.DeleteAsync(id);
        }

        return RedirectToPage(); // refresh the current page
    }
    
}