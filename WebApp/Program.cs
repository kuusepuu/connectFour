using Microsoft.EntityFrameworkCore;
using DataAccessLayer;
using BLL;
using WebApp.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
homeDirectory = homeDirectory + Path.DirectorySeparatorChar;

connectionString = connectionString.Replace("<db_file>", $"{homeDirectory}app.db");

// dbcontext is using AddScoped
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// custom dependencies
// AddScoped - instance is created once for web request
// AddSingleton -  instance is created once
// AddTransient - new instance is created every time
// choose one: either EF based or file system based repo
builder.Services.AddScoped<IRepository<GameConfiguration>, ConfigRepositoryEF>();
builder.Services.AddScoped<IRepository<GameSession>, SessionRepositoryEF>();
//builder.Services.AddScoped<IRepository<GameConfiguration>, ConfigRepositoryJson>();
//builder.Services.AddScoped<IRepository<GameSession>, SessionRepositoryJson>();



builder.Services.AddRazorPages();

// Add SignalR services
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

// Map SignalR hub
app.MapHub<GameHub>("/gamehub");

app.Run();