namespace ADP_Lab08;
public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(IBeverage beverage) : base(beverage)
    { }
    
    
    public override decimal GetCost()
    {
        
        var cost = base.GetCost();
        
        return cost + 10m;
        
    }

    public override string GetDescription()
    
    {
        var description = base.GetDescription();
        return description + "FoAM";
    }
}