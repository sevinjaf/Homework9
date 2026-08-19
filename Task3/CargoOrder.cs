public class CargoOrder
{
    private static int _id;

    public int Id { get; }
    public int CustomerId { get; }
    public int CourierId { get; }
    public double TotalAmount { get; set; }
    public OrderStatus OrderStatus { get; private set; }
    public DateTime CreatedAt { get; }

    public CargoOrder    (int customerId, int courierId  double totalAmount)
    {
        Id = ++_id;
        CustomerId = customerId; 
        CourierId = courierId;
        TotalAmount = totalAmount;
        OrderStatus = OrderStatus.Created;
        CreatedAt = DateTime.Now;
    }

    public void UpdateStatus(OrderStatus status)
    {
        if (OrderStatus == OrderStatus.Cancelled ||
            OrderStatus == OrderStatus.Delivered)
        {
            throw new InvalidOperationException(
                "Cancelled or delivered order status cannot be changed.");
        }

        OrderStatus = status;
    }
}