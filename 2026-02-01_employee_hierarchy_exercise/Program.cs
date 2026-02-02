using App.Classes;

internal class Program
{
    static void Main()
    {
        Developer dev = new Developer("Alice", 10);
        Console.WriteLine(dev.GetName());
        dev.WriteCode();

        Manager man = new Manager("Jim", 1000);
        man.ApproveBudget();
    }
}