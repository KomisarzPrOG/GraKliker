using System.Diagnostics;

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
        /// Metoda debugująca: wypisuje dane istoty w oknie Output.
        /// Virtual, aby klasy pochodne mogły dopisać własne informacje.
        /// </summary>
        public virtual void ShowData()
        {
            Debug.WriteLine("====================================");
            Debug.WriteLine($"{Name} ma {HealthPoints} HP i jego statystyki to:");
            Debug.WriteLine($"Siła: {Strength}");
            Debug.WriteLine($"Obrona: {Defence}");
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

        /// <summary>
        /// Zadaje obrażenia celowi. Domyślnie są równe sile istoty (±20%).
        /// </summary>
        /// <param name="target">Istota, która otrzymuje obrażenia.</param>
        /// <returns>Faktycznie zadane obrażenia (po odjęciu obrony celu).</returns>
        public virtual int Attack(Entity target)
        {
            int damage = Randomize(Strength);
            return target.ReceiveDamage(damage);
        }

        /// <summary>
        /// Odejmuje od obrażeń obronę istoty, a resztę od punktów życia (HP nie spadnie poniżej zera).
        /// </summary>
        /// <param name="damage">Obrażenia przed uwzględnieniem obrony.</param>
        /// <param name="armorIgnore">Jaka część obrony jest ignorowana (0–1, domyślnie 0).</param>
        /// <returns>Faktycznie otrzymane obrażenia; 0 oznacza, że obrona pochłonęła cały cios.</returns>
        public virtual int ReceiveDamage(int damage, float armorIgnore = 0)
        {
            damage -= (int)(Defence * (1.0 - armorIgnore));
            damage = Math.Max(0, damage);

            CurrentHealthPoints = Math.Max(0, CurrentHealthPoints - damage);

            return damage;
        }
    }
}
