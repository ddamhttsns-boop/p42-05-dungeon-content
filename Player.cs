public class Player
{
    public int X { get; set; }
    public int Y { get; set; }
    
    public int Health { get; private set; } = 20;
    public const int MaxHealth = 20;
    
    public int Attack => 3 + (Weapon != null ? Weapon.Power : 0);
    
    public int Gold { get; private set; }
    
    public Inventory Bag { get; } = new Inventory();
    public Item Weapon { get; private set; }
    
    public bool IsAlive => Health > 0;

    public int Kills { get; private set; }

    public Player(int x, int y)
    {
        X = x;
        Y = y;
        Health = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        Health = Math.Max(0, Health - damage);
    }

    public void Heal(int amount)
    {
        Health = Math.Min(MaxHealth, Health + amount);
    }

    public void AddGold(int amount)
    {
        Gold += amount;
    }

    public bool SpendGold(int amount)
    {
        if (Gold >= amount)
        {
            Gold -= amount;
            return true;
        }
        return false;
    }

    public void MoveTo(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Equip(Item weapon)
    {
        Weapon = weapon;
    }

    public void EquipWeapon(Item weapon)
    {
        Weapon = weapon;
    }

    public void AddKill()
    {
        Kills++;
    }
}