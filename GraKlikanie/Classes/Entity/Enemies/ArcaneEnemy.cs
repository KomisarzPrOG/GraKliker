namespace GraKlikanie
{
    public partial class MainPage
    {
        public class ArcaneEnemy : Enemy
        {
            int _magic { get; set; }

            /// <summary>
            /// Modyfikacja podstawowej metody Entity.Attack().
            /// Damage zamiast Strength przyjmuje _magic.
            /// Ignorowane jest 100% defensywy przeciwnika.
            /// </summary>
            /// <param name="target">Instacja klasy Entity</param>
            public override void Attack(Entity target)
            {
                int damage = _magic;
                float armorIgnore = 1.0f;
                target.ReciveDamage(damage, armorIgnore);
            }
        }
    }
}
