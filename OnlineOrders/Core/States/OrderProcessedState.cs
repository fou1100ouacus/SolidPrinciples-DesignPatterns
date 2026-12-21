namespace OnlineOrders.Core.States;

internal class OrderProcessedState : OrderStateBase
{
    public OrderProcessedState(Order order) : base(order) { }

    public override OrderState Name => OrderState.UnderProcessing;

    public override void Ship() => Order.State = new OrderShippedState(Order);
}
