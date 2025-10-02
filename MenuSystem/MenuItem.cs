namespace MenuSystem;

public class MenuItem
{
    public string Key {get; set;} = string.Empty;
    public string Value {get; set;} = string.Empty;
    
    public Func<string>? MethodToRun {get; set;}

    public override string ToString()
    {
        return $"{Key}) {Value}";
    }
}