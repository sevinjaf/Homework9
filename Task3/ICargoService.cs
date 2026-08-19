public interface ICargoService
{
    List<Customer> Customers { get; }
    List<Courier> Couriers { get; }
    List<CargoOrder> CargoOrders { get; }

    void AddCustomer (Customer customer);
    void AddCourier   (Courier courier);
    void CreateOrder (CargoOrder order);
    void CompleteOrder( int id);
}