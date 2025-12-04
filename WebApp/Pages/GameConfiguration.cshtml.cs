using BLL;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages;

public class NewGameConfiguration : PageModel
{
    private readonly IRepository<GameConfiguration> _configRepo;

    public NewGameConfiguration(IRepository<GameConfiguration> configRepo)
    {
        _configRepo = configRepo;
    }
    
    [BindProperty]
    public GameConfiguration Config { get; set; } = new();
    
    public bool IsEdit { get; set; } = false;
    
    public IEnumerable<SelectListItem> Player1Colors { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Player2Colors { get; set; } = Array.Empty<SelectListItem>();
    
    public async Task<IActionResult> OnGetAsync(string? id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            var existing = await _configRepo.LoadAsync(id);
            Config = existing;
            IsEdit = true;
        }

        LoadColorOptions();
        return Page();
    }

    
    private void LoadColorOptions()
    {
        Player1Colors = ColorConfigurator
            .GetAvailableColors(Config, 1)
            .Select(c => new SelectListItem(c.ToString(), c.ToString()));

        Player2Colors = ColorConfigurator
            .GetAvailableColors(Config, 2)
            .Select(c => new SelectListItem(c.ToString(), c.ToString()));
    }
    
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (Config.WinCondition > Config.BoardHeight || Config.WinCondition > Config.BoardWidth)
        {
            ModelState.AddModelError(string.Empty, "Win condition too big");
            LoadColorOptions();
            return Page();
        }
        
        if (Config.Player1Color == Config.Player2Color)
        {
            ModelState.AddModelError(string.Empty, "Players cannot have the same color.");
            LoadColorOptions();
            return Page();
        }
        
        Config.RecomputeHash();

        await _configRepo.SaveAsync(Config);
        
        return RedirectToPage("./NewGame"); //TODO: maybe send somewhere else
    }
}