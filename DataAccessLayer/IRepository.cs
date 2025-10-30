namespace DataAccessLayer;

/// <summary>
/// Crud operations for Game and Configuration
/// </summary>
/// <typeparam name="TData">either Game or Configuration</typeparam>

public interface IRepository<TData>
{
    List<(string id, string description)> List();

    // crud
    string Save(TData data);
    string SaveNew(TData data);
    TData Load(string id);
    void Delete(string id);
}
