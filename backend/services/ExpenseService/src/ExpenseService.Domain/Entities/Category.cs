namespace ExpenseService.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Icon { get; private set; } = default!;
    public string Color { get; private set; } = default!;
    public Guid? TripId { get; private set; }
    public bool IsDefault { get; private set; }

    private Category() { }

    public Category(string name, string icon, string color, Guid? tripId, bool isDefault)
    {
        Id = Guid.NewGuid();
        Name = name.Trim();
        Icon = icon;
        Color = color;
        TripId = tripId;
        IsDefault = isDefault;
    }

    /// <summary>Usado apenas para seed de categorias padrão com Id determinístico (migrations).</summary>
    public static Category CreateDefault(Guid id, string name, string icon, string color) => new()
    {
        Id = id,
        Name = name,
        Icon = icon,
        Color = color,
        TripId = null,
        IsDefault = true,
    };
}
