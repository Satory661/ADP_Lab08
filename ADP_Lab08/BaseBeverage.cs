namespace ADP_Lab08;

public class BaseBeverage: IBeverage
{
    public decimal GetCost()
    {
        
        return 0.5m;
    }

    
    public string GetDescription()
    {
        return "Standartniy Napitok for SHREK";
    }
}