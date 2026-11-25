namespace ShopApp.Models;

public class SortOption
{
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;

    public SortOption(string name, string key)
    {
        Name = name;
        Key = key;
    }

    public override string ToString() => Name;
}
