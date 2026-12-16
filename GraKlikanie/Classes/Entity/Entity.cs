namespace GraKlikanie
{
    public abstract class Entity
    {
        public string Name { get; protected set; }
        public int HealthPoints { get; protected set; }
        public int CurrentHealthPoints { get; protected set; }
        public int Strength { get; protected set; }
        public int Defence { get; protected set; }

        public Entity(string name, int healthPoints, int strength, int defence)
        {
            Name = name;
            HealthPoints = healthPoints;
            CurrentHealthPoints = healthPoints;
            Strength = strength;
            Defence = defence;
        }
            
        /// <summary>
        /// Metoda do debugująca. Służy do wyświetlenia informacji o danej istocie. Virtual aby móc wyświetlać inne informacje o danych istotach.
        /// </summary>
        public virtual void ShowData()
        {
            Console.WriteLine("====================================");
            Console.WriteLine($"{Name} ma {HealthPoints} i jego statystki to:");
            Console.WriteLine($"Siła: {Strength}");
            Console.WriteLine($"Obrona: {Defence}");
        }

        /// <summary>
        /// Losowo zmienia wartość o ±spread (domyślnie 20%, ale co najmniej ±1).
        /// Wynik nigdy nie jest ujemny.
        /// </summary>
        protected static int Randomize(int value, float spread = 0.2f)
        {
            if (value <= 0) return 0;

            int range = Math.Max(1, (int)Math.Round(value * spread));
            return Math.Max(0, value + Random.Shared.Next(-range, range + 1));
        }

        public virtual int Attack(Entity target)
        {
            int damage = Randomize(Strength);
            return target.ReceiveDamage(damage);
        }

        /// <summary>
        /// Metoda do otrzymania obrażeń.
        /// Przyjmuje wartość dodatnią damage
        /// Od wartości obrażeń odejmuje defensywe isoty, a następnie odejmuje pozostałe obrażenia od punktów życia. Jeżeli HealthPoints zejdzie do zera, wywołuje metode Die.
        /// Przyjmuje wartość armorIgnore (domyślnie 0, wartość od 0 do 1) wskazującą ile procent defensywy jest ignorowane.
        /// </summary>
        /// <param name="damage"></param>
        /// <param name="armorIgnore"></param>
        /// <returns></returns>
        public virtual int ReceiveDamage(int damage, float armorIgnore = 0)
        {
            damage -= (int)(Defence * (1.0 - armorIgnore));
            damage = Math.Max(0, damage);

            CurrentHealthPoints = Math.Max(0, CurrentHealthPoints - damage);

            return damage;
        }
    }
}
