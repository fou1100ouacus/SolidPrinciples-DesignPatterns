namespace SalesSystem.Core;

internal class Invoice
{
    public required Customer Customer { get; set; }
    public IEnumerable<InvoiceLine> Lines { get; set; } = Array.Empty<InvoiceLine>();
    public double DiscountPercentage { get; set; }
    public double Taxes { get; set; }

    public double TotalPrice => Lines.Sum(line => line.Quantity * line.UnitPrice);
    public double DiscountAmount => TotalPrice * DiscountPercentage;
    public double NetPrice => TotalPrice - DiscountAmount + Taxes;
}

