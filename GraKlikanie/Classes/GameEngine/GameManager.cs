namespace GraKlikanie
{
    internal class GameManager
    {
        public Player Player { get; private set; } = null;
        public int Wave { get; private set; } = 0;
        public List<Enemy> EnemyQueue { get; private set; } = new List<Enemy>();

        private readonly List<Func<int, Enemy>> _spawner = new List<Func<int, Enemy>>
        {
            wave => new MeleeEnemy("Goblin", 10, Scale(1, wave), Scale(1, wave), 0.02f, Scale(10, wave), 3, "goblinsprite", "goblinsprite"),
            wave => new MeleeEnemy("Bandyta", 15, Scale(2, wave), Scale(1, wave), 0.02f, Scale(15, wave), 5, "banditsprite", "banditsprite"),
        };
        private static int Scale(int baseValue, int wave) => (int)(baseValue * (1 + 0.2 * wave - 1));

        private Random _random = new Random();


        public GameManager(Player player)
        {
            Player = player;
            Wave = 1;
            GenerateQueue();
        }

        public void GenerateQueue()
        {
            for(int i = 0; i < 6; i++)
            {
                int nextIndex = _random.Next(_spawner.Count);
                var spawn = _spawner[nextIndex];
                EnemyQueue.Add(spawn(Wave));
            }
        }

        public Enemy NextEnemy()
        {
            Enemy enemy = null;

            if (EnemyQueue.Count == 1) NextWave();
            else
            {
                EnemyQueue.RemoveAt(0);
            }

            enemy = EnemyQueue[0];

            return enemy;
        }

        public void NextWave()
        {
            Wave++;
            GenerateQueue();
        }
    }
}
