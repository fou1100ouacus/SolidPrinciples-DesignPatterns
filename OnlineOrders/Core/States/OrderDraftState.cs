namespace OnlineOrders.Core.States;

internal class OrderDraftState : OrderStateBase
{
    public OrderDraftState(Order order) : base(order) { }

    public override OrderState Name => OrderState.Draft;

    public override void Confirm() => Order.State = new OrderConfirmedState(Order);
}
