namespace GraKlikanie.Classes.GameManager
{
    internal class GameManager
    {
        public Player player { get; private set; }
        public List<Enemy> enemyQueue { get; private set; }

        public int wave { get; private set; }
        
        private List<Enemy> enemyList { get; set; }

        public GameManager(Player player, List<Enemy> enemyQueue, int wave, List<Enemy> enemyList)
        {
            this.player = player;
            this.enemyQueue = new List<Enemy>();
            this.wave = wave;

            enemyList = new List<Enemy>();
            MeleeEnemy goblin = new MeleeEnemy("Goblin", 10, 1, 1, 0.05f, 10, 3, "goblinsprite", "goblinsprite");
            MeleeEnemy bandit = new MeleeEnemy("Bandyta", 15, 2, 1, 0.05f, 20, 5, "banditsprite", "banditsprite");

            enemyList.Add(goblin);
            enemyList.Add(bandit);
        }

        public void GenerateQueue()
        {
            Random random = new Random();
            for(int i = 0; i < 6; i++)
            {
                int enemyIndex = random.Next()
            }
        }
    }
}
