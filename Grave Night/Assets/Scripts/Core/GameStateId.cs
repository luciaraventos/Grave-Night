namespace GraveNight.Core
{
    /// <summary>Identificador de cada estado del bucle de juego.</summary>
    public enum GameStateId
    {
        Menu,
        Playing,
        Paused,
        Caught,
        Victory,
        Defeat
    }

    /// <summary>Salida por la que el jugador escapa (los dos finales).</summary>
    public enum EscapeRoute
    {
        MainGate,
        Tractor
    }

    /// <summary>Nivel de alerta de la abuela, útil para la música y el HUD.</summary>
    public enum AlertLevel
    {
        Calm,
        Suspicious,
        Chasing,
        Stunned
    }
}
