public class Courier
{
    private static int _id;

    public int Id { get; }
    public string Name { get; set; }
    public bool IsAvailable { get; set; }

    public Courier(string name)
    {
        Id = ++_id;
        Name = name;
        IsAvailable = true;
    }
}