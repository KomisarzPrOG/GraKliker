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
        /// Metoda do zadawania obrażeń innej instacji klasy Entity. Domyślnie zadaje obrażenia równe statystyce siły.
        /// </summary>
        /// <param name="target">Instacja klasy Entity</param>
        public virtual int Attack(Entity target)
        {
            int damage = Strength;
            target.ReciveDamage(damage);
            return damage;
        }

        /// <summary>
        /// Metoda do otrzymania obrażeń.
        /// Przyjmuje wartość dodatnią damage
        /// Od wartości obrażeń odejmuje defensywe isoty, a następnie odejmuje pozostałe obrażenia od punktów życia. Jeżeli HealthPoints zejdzie do zera, wywołuje metode Die.
        /// Przyjmuje wartość armorIgnore (domyślnie 0, wartość od 0 do 1) wskazującą ile procent defensywy jest ignorowane.
        /// </summary>
        /// <param name="damage">Dodatnia wartość całkowita</param>
        /// <param name="armorIgnore">Dodatnia wartość zmiennoprzecinkowa 0-1, domyślnie 0</param>
        /// <exception cref="Exception"></exception>
        public virtual void ReciveDamage(int damage, float armorIgnore = 0)
        {
            damage -= (int)(Defence * (1.0 - armorIgnore));
            if (damage < 0)
            {
                Console.WriteLine("Zadano ujemne obrażenia!");
                return;
            }

            CurrentHealthPoints -= damage;

            if (CurrentHealthPoints <= 0) Die();
        }

        /// <summary>
        /// Metoda wywoływana przy zejściu życia do 0. Usuwa istotę z rozgrywki. 
        /// </summary>
        protected virtual void Die()
        {

        }
    }
}
