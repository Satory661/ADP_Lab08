namespace ADP_Lab08;
public static class PaymentServiceFactory
{
    public static IPaymentProcessor PaymentProcessor(string paymentSystem)
    {
        switch (paymentSystem)
        {
            case "B":
                
                return new PaymentAdapterB(new ExternalPaymentSystemB());
            
            case "A":
                
                return new PaymentAdapterA(new ExternalPaymentSystemA());
            
            default:
                throw new NotSupportedException($"Sorry, Pay sistema CAPUT {paymentSystem}");
        }
    }
}