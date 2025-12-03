using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class GameConfigurationModel : PageModel
{
    private readonly ILogger<GameConfigurationModel> _logger;

    public GameConfigurationModel(ILogger<GameConfigurationModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
    }
}