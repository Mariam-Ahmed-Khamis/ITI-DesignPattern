namespace DesignPatternsAssignment.Q1_DependencyInjection
{
    public class InvoiceService
    {
        private readonly ITaxService _taxService;

        public InvoiceService(ITaxService taxService)
        {
            _taxService = taxService;
        }

        public void PrintInvoice(double subtotal)
        {
            if (subtotal <= 0)
            {
                Console.WriteLine("Error: Amount must be greater than zero.");
                return;
            }

            double tax   = _taxService.CalculateTax(subtotal);
            double total = subtotal + tax;
            string cur   = _taxService.CurrencyCode;

            Console.WriteLine($"--- {cur} Tax System ---");
            Console.WriteLine($"Subtotal : {subtotal} {cur}");
            Console.WriteLine($"{_taxService.TaxLabel}: {tax} {cur}");
            Console.WriteLine($"Total    : {total} {cur}");
        }
    }
}
