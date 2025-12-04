using BLL;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccessLayer;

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

    public void OnGet()
    {
        
    }
    
    /*public async Task LoadDataAsync()
    {
        Config = await _configRepo.LoadAsync(ConfigId);

        Player1ColorOptions = ColorConfigurator
            .GetAvailableColors(Config, 1)
            .Select(c => new SelectListItem(c.ToString(), c.ToString()))
            .ToList();

        Player2ColorOptions = ColorConfigurator
            .GetAvailableColors(Config, 2)
            .Select(c => new SelectListItem(c.ToString(), c.ToString()))
            .ToList();
    }*/
    
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Compute hash (your BLL requirement)
        Config.RecomputeHash();

        await _configRepo.SaveAsync(Config);

        // Redirect anywhere you like (list page, details page, etc.)
        return RedirectToPage("./Index"); //TODO: maybe send somewhere else
    }
}