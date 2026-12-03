namespace GraKlikanie
{
    public partial class MainPage
    {
        public abstract class Weapon
        {
            public string Name { get; private set; }
            public int Attack { get; private set; }

            public virtual void ShowData()
            {
                Console.WriteLine("====================================");
                Console.WriteLine($"{Name} ma {Attack} ATK");
            }
        }
    }
}
