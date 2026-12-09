using System;

public class HealthSystem
{
    public int MaxHealth { get; } = 100;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth == 0;

    public event Action OnDeath;

    public HealthSystem()
    {
        Reset();
    }

    public bool TakeDamage(int amount)
    {
        if (amount < 0)
        {
            return false;
        }

        bool wasAlive = !IsDead;
        CurrentHealth -= Math.Min(amount, CurrentHealth);

        if (wasAlive && IsDead)
        {
            OnDeath?.Invoke();
        }

        return true;
    }

    public bool Heal(int amount)
    {
        if (amount < 0 || IsDead)
        {
            return false;
        }

        int missingHealth = MaxHealth - CurrentHealth;
        CurrentHealth += Math.Min(amount, missingHealth);
        return true;
    }

    public void Reset()
    {
        CurrentHealth = MaxHealth;
    }
}
