namespace OnlineOrders.Core.States;

internal class OrderDeliveredState : OrderStateBase
{
    public OrderDeliveredState(Order order) : base(order) { }

    public override OrderState Name => OrderState.Delivered;

    public override void Return() => Order.State = new OrderReturnedState(Order);
}
