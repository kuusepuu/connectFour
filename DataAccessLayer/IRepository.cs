namespace DataAccessLayer;

/// <summary>
/// Crud operations for Game and Configuration
/// </summary>
/// <typeparam name="TData">either Game or Configuration</typeparam>

// dotnet ef migrations add InitialCreate --project DataAccessLayer --startup-project ConsoleApp 
// dotnet ef migrations add xxxxx --project DataAccessLayer --startup-project ConsoleApp 
// dotnet ef database update --project DataAccessLayer --startup-project ConsoleApp 
public interface IRepository<TData>
{
    List<(string id, string description)> List();
    Task<List<(string id, string description)>> ListAsync();

    // crud
    string Save(TData data);
    Task<string> SaveAsync(TData data);
    //name parameter only for session
    string SaveNew(TData data, string? name = null);
    Task<string> SaveNewAsync(TData data, string? name = null);
    TData Load(string id);
    Task<TData> LoadAsync(string id);
    void Delete(string id);
    Task DeleteAsync(string id);
}
