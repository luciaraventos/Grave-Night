namespace GraveNight.Noise
{
    /// <summary>Cualquier cosa que pueda oír ruidos (el oído de la abuela).</summary>
    public interface INoiseListener
    {
        void OnNoiseHeard(NoiseEvent noise);
    }
}
