namespace GraveNight.Core
{
    /// <summary>
    /// Algo que acepta un código numérico (el candado del mausoleo).
    /// La UI solo conoce esta interfaz, no la clase concreta del candado.
    /// </summary>
    public interface ICodeReceiver
    {
        int CodeLength { get; }
        bool TrySubmitCode(string attempt);
    }
}
