namespace GraKlikanie
{
    internal class GameManager
    {
        public Player Player { get; private set; }
        public int Wave { get; private set; }
        public List<Enemy> EnemyQueue { get; private set; } = new List<Enemy>();

        private readonly List<Func<int, Enemy>> _spawner = new List<Func<int, Enemy>>
        {
            wave => new MeleeEnemy("Goblin", 10, Scale(1, wave), Scale(1, wave), 0.02f, Scale(10, wave), 3, "goblinsprite", "goblinicon"),
            wave => new MeleeEnemy("Bandyta", 15, Scale(2, wave), Scale(1, wave), 0.02f, Scale(15, wave), 5, "banditsprite", "banditicon"),
        };
        private static int Scale(int baseValue, int wave) => (int)(baseValue * (1 + 0.2 * (wave - 1)));

        private Random _random = new Random();


        public GameManager(Player player)
        {
            Player = player;
            Wave = 1;
            GenerateQueue();
        }

        public void GenerateQueue()
        {
            EnemyQueue.Clear();
            for(int i = 0; i < 6; i++)
            {
                int nextIndex = _random.Next(_spawner.Count);
                var spawn = _spawner[nextIndex];
                EnemyQueue.Add(spawn(Wave));
            }
        }

        public Enemy NextEnemy()
        {
            EnemyQueue.RemoveAt(0);
            if (EnemyQueue.Count == 0) NextWave();

            return EnemyQueue[0];
        }

        public void NextWave()
        {
            Wave++;
            GenerateQueue();
        }
    }
}
