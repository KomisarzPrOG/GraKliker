namespace GraKlikanie
{
    public partial class MainPage
    {
        public abstract class Enemy : Entity
        {
            protected int _dodgeChance { get; set; }
            protected int _goldPayout { get; set; }
            protected Weapon _weapon { get; set; }

            public override void Attack(Entity target)
            {
                base.Attack(target);
            }

            // Metoda wywoływana przy zejściu życia do 0. Usuwa przeciwnika z pola gry i nagradza gracza sumą złota.
            protected override void Die()
            {
                base.Die();
            }
        }
    }
}
