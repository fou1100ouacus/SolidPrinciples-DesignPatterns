namespace OnlineOrders.Core.States;

internal class OrderCanceledState : OrderStateBase
{
    public OrderCanceledState(Order order) : base(order) { }

    public override OrderState Name => OrderState.Canceled;
}
