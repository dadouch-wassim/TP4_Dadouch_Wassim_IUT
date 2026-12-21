using System;

public static class GameEvents
{
    public static event Action OnTankDestroyed;
    public static event Action OnTurretDestroyed;

    public static void TankDestroyed()
    {
        OnTankDestroyed?.Invoke();
    }

    public static void TurretDestroyed()
    {
        OnTurretDestroyed?.Invoke();
    }
}
