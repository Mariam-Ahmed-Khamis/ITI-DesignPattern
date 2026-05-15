namespace DesignPatternsAssignment.Q1_DependencyInjection
{
    public class SaudiTaxService : ITaxService
    {
        public string CurrencyCode => "SAR";
        public string TaxLabel     => "Tax (15%)";

        public double CalculateTax(double amount) => amount * 0.15;
    }
}
