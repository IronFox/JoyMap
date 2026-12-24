namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// A detected input spike.
    /// </summary>
    /// <param name="Start">Time of the first wrong value</param>
    /// <param name="End">Time of the first good value afterwards</param>
    internal readonly record struct Spike(TimeSpan Start, TimeSpan End)
    {
        public TimeSpan Duration => End - Start;
    }
}
