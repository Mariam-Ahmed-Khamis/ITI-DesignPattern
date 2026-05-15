namespace DesignPatternsAssignment.Q1_DependencyInjection
{
    public class EgyptTaxService : ITaxService
    {
        public string CurrencyCode => "EGP";
        public string TaxLabel     => "Tax (14%)";

        public double CalculateTax(double amount) => amount * 0.14;
    }
}
