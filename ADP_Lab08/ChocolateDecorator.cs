namespace ADP_Lab08;

public class ChocolateDecorator: BeverageDecorator
{
    public ChocolateDecorator(IBeverage beverage) : base(beverage) {  }
    
    public override decimal GetCost()
    {
        var cost = base.GetCost();
        return cost + 66.1m;
    }

    public override string GetDescription()
    {
        
        var description = base.GetDescription();
        
        return description + " Shokolad";
        
    }

}