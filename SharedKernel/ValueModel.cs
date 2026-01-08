namespace SharedKernel;

public record ValueModel
{
    public ValueModel()
    {
    }

    public ValueModel(string? name, int age, int balance)
    {
        Name = name;
        Age = age;
        Balance = balance;
    }

    public string? Name { get; set; }
    public int Age { get; set; }
    public int Balance { get; set; }
}
