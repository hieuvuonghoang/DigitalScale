namespace PlugInBase
{
    public interface IDigitalScaleCommand
    {
        public string Name { get; }
        public string Description { get; }
        decimal? Invoke();
    }
}
