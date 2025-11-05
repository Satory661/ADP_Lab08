namespace ADP_Lab08;

public class MilkDecorator : BeverageDecorator
{
    public MilkDecorator(IBeverage beverage) : base(beverage)
    { }
    
    public override decimal GetCost()
    {
        var c = base.GetCost();
        
        return c + 66m;
    }
    public override string GetDescription()
    {
        var description = base.GetDescription();
        
        
        return description + "nemnoshko molochka";
    }
}