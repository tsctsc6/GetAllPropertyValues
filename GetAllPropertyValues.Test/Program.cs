using GetAllPropertyValues.Abstraction;
using GetAllPropertyValues.SourceCode;

namespace GetAllPropertyValues.Test;

class BaseClass
{
    public string Name { get; set; } = string.Empty;

    public virtual string Age { get; set; } = string.Empty;
}

[GetAllPropertyValues]
class ClassA : BaseClass
{
    public override string Age { get; set; } = "222";

    [GetAllPropertyValuesIgnore]
    public string Address { get; set; } = "DDDDD";

    private string Title { get; set; } = string.Empty;

    public int Count { get; set; }

    public IReadOnlyCollection<ClassB> ClassBList { get; set; } = [];

    public ClassB ClassB { get; set; } = new() { Name = "Bob" };

    public List<string> StringList { get; set; } = ["aaa"];
}

class ClassB
{
    public string Name { get; set; } = string.Empty;

    public List<string> StringList { get; set; } = ["aaa"];
}

class Program
{
    static void Main(string[] args)
    {
        var x = new ClassA { Name = "John Doe", ClassBList = [new() { Name = "Alice" }] };
        foreach (var kv in x.GetAllStringPropertyValues())
        {
            Console.WriteLine(kv);
        }
        Console.WriteLine();
        Console.WriteLine(string.Join(",", x.GetAllStringPropertyValues().Select(kv => kv.Value)));
    }
}
