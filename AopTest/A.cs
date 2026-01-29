namespace AopTest;

public class A
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public override string ToString()
    {
        return $"(Id: {Id}, Name: {Name})";
    }
}