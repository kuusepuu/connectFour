using System.Text.Json.Serialization;

namespace BLL;

public abstract class BaseEntity
{
    // Let's create the id's on the code side, not in db
    [JsonIgnore]
    public Guid Id { get; set; } = Guid.NewGuid();

}