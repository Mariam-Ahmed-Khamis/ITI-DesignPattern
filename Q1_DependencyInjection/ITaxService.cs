namespace DesignPatternsAssignment.Q1_DependencyInjection
{
    public interface ITaxService
    {
        double CalculateTax(double amount);
        string CurrencyCode { get; }
        string TaxLabel { get; }
    }
}
