using PlugInBase;

namespace AmCellsDRSCommand
{
    public class AmCellsDRS : IDigitalScaleCommand
    {
        public string Name => "AmCells DRS";

        public string Description => "AmCells DRS Command";

        public decimal? Invoke()
        {
            Random random = new Random();
            // Calculate the range
            decimal range = 100 - 0;
            // Generate a random double between 0.0 and 1.0
            double nextDouble = random.NextDouble();
            // Scale and shift the value to the desired decimal range
            return 0 + ((decimal)nextDouble * range);
        }
    }
}
