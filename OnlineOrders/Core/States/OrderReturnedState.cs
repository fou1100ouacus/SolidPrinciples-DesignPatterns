namespace OnlineOrders.Core.States;

internal class OrderReturnedState : OrderStateBase
{
    public OrderReturnedState(Order order) : base(order) { }

    public override OrderState Name => OrderState.Returned;
}
