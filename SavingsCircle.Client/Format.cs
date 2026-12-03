namespace SavingsCircle.Client;

// Small helpers so every page shows money and statuses the same way
public static class Format
{
    public static string Money(decimal amount, string currency) =>
        currency == "EUR" ? $"€{amount:0.00}" : $"{amount:0.00} {currency}";

    // Bootstrap badge colour for a group status or round state
    public static string Badge(string value) => value switch
    {
        "Active" or "Collecting" => "bg-primary",
        "Open" => "bg-info text-dark",
        "ReadyForPayout" => "bg-warning text-dark",
        "Completed" or "PaidOut" => "bg-success",
        _ => "bg-secondary"
    };
}