namespace OnlineOrders.Core;

internal class OrderLine
{
    public int ProductId { get; set; }
    public double Quantity { get; set; }
    public double UnitPrice { get; set; }
}
