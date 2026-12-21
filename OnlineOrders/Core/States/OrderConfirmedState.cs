namespace OnlineOrders.Core.States;

internal class OrderConfirmedState : OrderStateBase
{
    public OrderConfirmedState(Order order) : base(order) { }

    public override OrderState Name => OrderState.Confirmed;

    public override void Cancel() => Order.State = new OrderCanceledState(Order);

    public override void Process() => Order.State = new OrderProcessedState(Order);
}
