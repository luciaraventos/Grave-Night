using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Lo único que la abuela puede saber de su objetivo (inversión de dependencias:
    /// la IA define la interfaz y el jugador la implementa). Con esto los sensores
    /// deciden si lo ven; nunca reciben la posición "gratis".
    /// </summary>
    public interface IDetectable
    {
        Vector3 Position { get; }
        Vector3 VisibilityPoint { get; }
        bool IsHidden { get; }
        bool IsLightOn { get; }
        bool IsCrouching { get; }
    }
}
