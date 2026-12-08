namespace GraKlikanie
{
    public abstract class Weapon
    {
        public string Name { get; private set; }
        public int Attack { get; private set; }

        public Weapon(string name, int attack)
        {
            Name = name;
            Attack = attack;
        }

        public virtual void ShowData()
        {
            Console.WriteLine("====================================");
            Console.WriteLine($"{Name} ma {Attack} ATK");
        }
    }
}
