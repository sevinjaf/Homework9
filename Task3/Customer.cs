public class Customer
{
    private static int _id;

    public int Id { get; }
    public string Name { get; set; }
    public string City { get; set; }

    public Customer(string name, string city)
    {
        Id = ++_id
        Name = name;
        City = city;
    }
}