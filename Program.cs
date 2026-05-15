using DesignPatternsAssignment.Q1_DependencyInjection;
using DesignPatternsAssignment.Q2_Singleton;
using DesignPatternsAssignment.Q3_Builder;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("   DESIGN PATTERNS - ASSIGNMENT 1");
        Console.WriteLine("========================================\n");

        RunQ1();
        RunQ2();
        RunQ3();
    }

    static void RunQ1()
    {
        Console.WriteLine("════════════════════════════════════════");
        Console.WriteLine("  Question 1 : Dependency Injection");
        Console.WriteLine("════════════════════════════════════════\n");

        double amount = 1000;

        var egyptInvoice = new InvoiceService(new EgyptTaxService());
        egyptInvoice.PrintInvoice(amount);

        Console.WriteLine();

        var saudiInvoice = new InvoiceService(new SaudiTaxService());
        saudiInvoice.PrintInvoice(amount);

        Console.WriteLine();
    }

    static void RunQ2()
    {
        Console.WriteLine("════════════════════════════════════════");
        Console.WriteLine("  Question 2 : Singleton");
        Console.WriteLine("════════════════════════════════════════\n");

        PrinterManager printer1 = PrinterManager.GetInstance();
        PrinterManager printer2 = PrinterManager.GetInstance();
        PrinterManager printer3 = PrinterManager.GetInstance();

        printer1.PrintDocument("Report.pdf");
        printer2.PrintDocument("Invoice.docx");
        printer3.PrintDocument("Contract.pdf");

        Console.WriteLine("\nTesting if same instance:");
        Console.WriteLine($"printer1 == printer2: {ReferenceEquals(printer1, printer2)}");
        Console.WriteLine($"printer1 == printer3: {ReferenceEquals(printer1, printer3)}");

        Console.WriteLine();
    }

    static void RunQ3()
    {
        Console.WriteLine("════════════════════════════════════════");
        Console.WriteLine("  Question 3 : Builder");
        Console.WriteLine("════════════════════════════════════════\n");

        Computer gamingPC = new ComputerBuilder()
            .SetProcessor("Intel i9")
            .SetRAM(32)
            .SetStorage(1000)
            .SetGraphicsCard(true)
            .SetOperatingSystem("Windows 11")
            .Build();

        Console.WriteLine("--- Gaming Computer ---");
        gamingPC.PrintSpecs();

        Console.WriteLine();

        Computer officePC = new ComputerBuilder()
            .SetProcessor("Intel i5")
            .SetRAM(8)
            .SetStorage(256)
            .SetGraphicsCard(false)
            .SetOperatingSystem("Windows 10")
            .Build();

        Console.WriteLine("--- Office Computer ---");
        officePC.PrintSpecs();
    }
}
