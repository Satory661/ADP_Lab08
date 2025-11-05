using ADP_Lab08;

namespace ADP_Lab08;

internal class Program
{
    private static void Main(string[] args)
    
    {
        IBeverage coffe = new BaseBeverage();
        Console.WriteLine($"{coffe.GetDescription()}  {coffe.GetCost()}");

        while (true)
        {
            Console.WriteLine("Would you like more?");
            var input = Console.ReadLine();
            switch (input)
            
            {
                case "SLIVKIIII":
                    coffe = new SlivkiDecorator(coffe);
                    Console.WriteLine($"{coffe.GetDescription()}  {coffe.GetCost()}");
                    break;
                
                case "Saharok":
                    coffe = new SugarDecorator(coffe);
                    Console.WriteLine($"{coffe.GetDescription()}  {coffe.GetCost()}");
                    break;
                
                case "chocolate":
                    coffe = new ChocolateDecorator(coffe);
                    Console.WriteLine($"{coffe.GetDescription()}  {coffe.GetCost()}");
                    break;
                
                case "milk":
                    coffe = new MilkDecorator(coffe);
                    Console.WriteLine($"{coffe.GetDescription()}  {coffe.GetCost()}");
                    break;
                
                
                case "exit":
                    return;
                default:
                    Console.WriteLine("NE POLUCHILOS ;( poprobuy pozhe");
                    break;
                
            }
        }
    }
}