using System.Reflection.PortableExecutable;

namespace GraKlikanie
{
    public partial class MainPage
    {
        public class FlyingEnemy : Enemy
        {
            float _pierce { get; set; }

            /// <summary>
            /// Modyfikacja podstawowej metody Entity.Attack().
            /// Damage zamiast Strength przyjmuje _magic.
            /// Ignorowane jest 100% defensywy przeciwnika.
            /// </summary>
            /// <param name="target">Instacja klasy Entity</param>
            public override void Attack(Entity target)
            {
                int damage = Strength;
                float armorIgnore = _pierce;
                target.ReciveDamage(damage, armorIgnore);
            }
        }

    }
}
