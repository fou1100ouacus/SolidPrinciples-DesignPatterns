namespace OnlineOrders.Core.States;

internal interface IOrderState
{
    OrderState Name { get; }
    void Confirm();
    void Cancel();
    void Process();
    void Ship();
    void Deliver();
    void Return();
}
