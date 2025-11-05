namespace ADP_Lab08;

public class SlivkiDecorator : BeverageDecorator
{
    public SlivkiDecorator (IBeverage beverage) : base(beverage)
    {
    }

    public override string GetDescription()
    {
        var description = base.GetDescription();
        return description + "SLIVOCHKIII";
    }

    public override decimal GetCost()
    {
        var cost = base.GetCost();
        return cost + 11m;
    }
    
}