namespace GraveNight.Player.Commands
{
    /// <summary>
    /// Patrón Command: cada acción del jugador es un objeto.
    /// Separa la tecla pulsada de lo que ocurre, y permite reasignar controles.
    /// </summary>
    public interface ICommand
    {
        void Execute();
    }
}
