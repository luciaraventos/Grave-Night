namespace GraveNight.Weapons
{
    /// <summary>Algo que puede quedar aturdido por un arma (la abuela).</summary>
    public interface IStunnable
    {
        bool IsStunned { get; }
        void Stun(float seconds);
    }
}
