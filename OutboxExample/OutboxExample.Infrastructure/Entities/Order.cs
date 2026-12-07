namespace OutboxExample.Infrastructure.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = default!;
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Order() { }

    public static Order Create(string customerName, decimal totalAmount) => new()
    {
        Id = Guid.NewGuid(),
        CustomerName = customerName,
        TotalAmount = totalAmount,
        CreatedAt = DateTime.UtcNow
    };
}
