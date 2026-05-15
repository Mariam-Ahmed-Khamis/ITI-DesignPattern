namespace DesignPatternsAssignment.Q3_Builder
{
    public class ComputerBuilder
    {
        private Computer _computer = new Computer();

        public ComputerBuilder SetProcessor(string processor)
        {
            _computer.Processor = processor;
            return this;
        }

        public ComputerBuilder SetRAM(int ram)
        {
            _computer.RAM = ram;
            return this;
        }

        public ComputerBuilder SetStorage(int storage)
        {
            _computer.Storage = storage;
            return this;
        }

        public ComputerBuilder SetGraphicsCard(bool hasGPU)
        {
            _computer.HasGraphicsCard = hasGPU;
            return this;
        }

        public ComputerBuilder SetOperatingSystem(string os)
        {
            _computer.OperatingSystem = os;
            return this;
        }

        public Computer Build()
        {
            return _computer;
        }
    }
}
