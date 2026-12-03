namespace GraKlikanie
{
    public partial class MainPage
    {
        public class Player : Entity
        {
            int _gold { get; set; }
            List<Weapon> weapons { get; set; }
            
            /// <summary>
            /// Konstruktor
            /// </summary>
            public Player()
            {
                Name = "Gracz";
                HealthPoints = 100;
                Strength = 1;
                Defence = 1;
                _gold = 0;
                weapons = new List<Weapon>();
            }

            /// <summary>
            /// Metoda wywoływana przy zejściu życia do 0. Po jej wywołaniu pojawia się ekran końcowy gry.
            /// </summary>
            protected override void Die()
            {
                base.Die();
            }
        }
    }
}
