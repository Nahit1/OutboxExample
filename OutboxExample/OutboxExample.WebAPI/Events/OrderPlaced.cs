namespace OutboxExample.WebAPI.Events;

// Siparis olusturuldugunda diger servislere duyurulacak event
public record OrderPlaced(Guid OrderId, string CustomerName, decimal TotalAmount, DateTime OccurredAt);
