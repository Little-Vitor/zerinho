using ExpenseService.Domain.Entities;

namespace ExpenseService.Infrastructure.Persistence;

public static class DefaultCategories
{
    public static readonly Guid AlimentacaoId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    public static readonly Guid TransporteId = Guid.Parse("00000000-0000-0000-0000-000000000002");
    public static readonly Guid HospedagemId = Guid.Parse("00000000-0000-0000-0000-000000000003");
    public static readonly Guid PasseiosId = Guid.Parse("00000000-0000-0000-0000-000000000004");
    public static readonly Guid ComprasId = Guid.Parse("00000000-0000-0000-0000-000000000005");
    public static readonly Guid OutrosId = Guid.Parse("00000000-0000-0000-0000-000000000006");

    public static Category[] Seed() =>
    [
        Category.CreateDefault(AlimentacaoId, "Alimentação", "restaurant", "#F2994A"),
        Category.CreateDefault(TransporteId, "Transporte", "directions_car", "#2F80ED"),
        Category.CreateDefault(HospedagemId, "Hospedagem", "hotel", "#9B51E0"),
        Category.CreateDefault(PasseiosId, "Passeios", "hiking", "#27AE60"),
        Category.CreateDefault(ComprasId, "Compras", "shopping_bag", "#EB5757"),
        Category.CreateDefault(OutrosId, "Outros", "category", "#828282"),
    ];
}
