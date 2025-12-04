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
    
    public IEnumerable<SelectListItem> Player1Colors { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Player2Colors { get; set; } = Array.Empty<SelectListItem>();

    public void OnGet()
    {
        LoadColorOptions();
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
        
        return RedirectToPage("./Index"); //TODO: maybe send somewhere else
    }
}