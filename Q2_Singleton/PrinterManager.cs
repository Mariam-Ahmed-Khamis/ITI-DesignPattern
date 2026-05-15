namespace DesignPatternsAssignment.Q2_Singleton
{
    public class PrinterManager
    {
        private static PrinterManager _instance = null;
        private int _printedCount = 0;

        private PrinterManager()
        {
            Console.WriteLine("Printer initialized.");
        }

        public static PrinterManager GetInstance()
        {
            if (_instance == null)
                _instance = new PrinterManager();

            return _instance;
        }

        public void PrintDocument(string documentName)
        {
            if (string.IsNullOrWhiteSpace(documentName))
            {
                Console.WriteLine("Error: Document name cannot be empty.");
                return;
            }

            _printedCount++;
            Console.WriteLine($"Printing: {documentName}  (Total printed: {_printedCount})");
        }
    }
}
