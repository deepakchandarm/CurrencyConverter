namespace CurrencyConverter.Application.Providers;

public sealed class ProviderContext
{
    public string? ClientId { get; init; }
    public string? Role { get; init; }
    public string? Environment { get; init; }
}
