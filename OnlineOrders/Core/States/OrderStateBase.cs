namespace OnlineOrders.Core.States;

internal abstract class OrderStateBase : IOrderState
{
    protected readonly Order Order;

    protected OrderStateBase(Order order)
    {
        Order = order;
    }

    public abstract OrderState Name { get; }

    public virtual void Confirm() => Reject(nameof(Confirm));
    public virtual void Cancel() => Reject(nameof(Cancel));
    public virtual void Process() => Reject(nameof(Process));
    public virtual void Ship() => Reject(nameof(Ship));
    public virtual void Deliver() => Reject(nameof(Deliver));
    public virtual void Return() => Reject(nameof(Return));

    private void Reject(string action)
    {
        throw new InvalidOperationException($"Cannot {action.ToLowerInvariant()} an order in the {Name} state.");
    }
}
