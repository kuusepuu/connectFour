namespace MenuSystem;

public class MenuItem
{
    public string Label { get; set; } = string.Empty;
    public Func<string>? MethodToRun { get; set; }

    public MenuItem(string label, Func<string>? methodToRun = null)
    {
        Label = label;
        MethodToRun = methodToRun;
    }

    public override string ToString() => Label;
}