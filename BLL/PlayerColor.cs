namespace BLL;

public class PlayerColor
{
    // here incase i want to do name, hex, rgb, sth (easy to add stuff to this later)
    // (if at the end i did not change this class ill just make player colors string type)
    public string Name { get; set; }     // e.g. "Red"
    
    public PlayerColor(string name)
    {
        Name = name;
    }

    public override string ToString() => Name;
}