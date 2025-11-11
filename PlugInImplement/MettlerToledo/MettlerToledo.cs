using PlugInBase;

namespace MettlerToledo
{
    public class MettlerToledo : IDigitalScaleCommand
    {
        public string Name => "Mettler Toledo";

        public string Description => "Mettler Toledo Command";

        public decimal? Invoke()
        {
            return 0m;
        }
    }
}
