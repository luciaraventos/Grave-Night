namespace GraveNight.AI
{
    /// <summary>
    /// Un sentido de la abuela. El cerebro solo conoce esta interfaz
    /// (inversión de dependencias): se pueden añadir sentidos sin tocarlo.
    /// </summary>
    public interface ISensor
    {
        void Sense(IDetectable target, GrannyMemory memory, float time);
    }
}
