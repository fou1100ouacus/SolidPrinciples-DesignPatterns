namespace OnlineOrders.Core.States;

internal class OrderShippedState : OrderStateBase
{
    public OrderShippedState(Order order) : base(order) { }

    public override OrderState Name => OrderState.Shipped;

    public override void Deliver() => Order.State = new OrderDeliveredState(Order);
}
