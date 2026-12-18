using Android.Content;
using Microsoft.Maui.Controls.PlatformConfiguration;
using System.Security.Cryptography;
using static Android.Graphics.MeshSpecification;

namespace GraKlikanie
{
    internal class GameManager
    {
        public Player Player { get; private set; }
        public int Wave { get; private set; }
        public bool IsGameOver => Player.CurrentHealthPoints <= 0;
        public List<Enemy> EnemyQueue { get; private set; } = new List<Enemy>();

        private const double HpGrowth = 1.22;
        private const double StrGrowth = 1.13;
        private const double DefGrowth = 1.10;
        private const double GoldGrowth = 1.15;

        private static int Scale(int baseValue, int wave, double growth)
            => (int)Math.Round(baseValue * Math.Pow(growth, wave - 1));

        private static int ScaleHp(int b, int wave) => Scale(b, wave, HpGrowth);
        private static int ScaleStr(int b, int wave) => Scale(b, wave, StrGrowth);
        private static int ScaleDef(int b, int wave) => Scale(b, wave, DefGrowth);
        private static int ScaleGold(int b, int wave) => Scale(b, wave, GoldGrowth);
        
        private readonly List<(int MinWave, Func<int, Enemy> Create)> _spawner = new()
        {
            (1, w => new MeleeEnemy("Goblin", ScaleHp(16, w), ScaleStr(2, w), ScaleDef(0, w), 0.05f, ScaleGold(8, w), 2.5f, "goblinsprite", "goblinicon", false)),
            (2, w => new MeleeEnemy("Bandyta", ScaleHp(28, w), ScaleStr(3, w), ScaleDef(1, w), 0.08f, ScaleGold(14, w), 3.5f, "banditsprite", "banditicon", false)),
            (3, w => new RangedEnemy("Łucznik", ScaleHp(20, w), ScaleStr(3, w), ScaleDef(0, w), 0.12f, ScaleGold(12, w), 3.0f, "archersprite", "archericon", 0.3f, false)),
            (4, w => new RangedEnemy("Kusznik", ScaleHp(32, w), ScaleStr(5, w), ScaleDef(1, w), 0.04f, ScaleGold(18, w), 5.0f, "crosbowmansprite", "crosbowmanicon", 0.5f, false)),
            (4, w => new ArcaneEnemy("Czarnoksiężnik", ScaleHp(18, w), ScaleStr(4, w), ScaleDef(0, w), 0.06f, ScaleGold(16, w), 4.5f, "darkmagesprite", "darkmageicon", ScaleStr(4, w), false)),
            (5, w => new ArcaneEnemy("Paladyn", ScaleHp(52, w), ScaleStr(2, w), ScaleDef(2, w), 0.00f, ScaleGold(22, w), 4.0f, "paladinsprite", "paladinicon", ScaleStr(2, w), false)),
            (10, w => new MeleeEnemy("Król Goblinów", ScaleHp(80, w), ScaleStr(5, w), ScaleDef(2, w), 0.00f, ScaleGold(150, w), 3.5f, "goblinkingsprite", "goblinkingicon", true)),
        };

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

            if (Wave % 10 == 0)
            {
                EnemyQueue.Add(_spawner.First(s => s.MinWave == 10).Create(Wave));   // boss
                return;
            }

            var available = _spawner.Where(s => s.MinWave <= Wave && s.MinWave != 10).ToList();
            for (int i = 0; i < 6; i++)
                EnemyQueue.Add(available[_random.Next(available.Count)].Create(Wave));
        }

        public Enemy NextEnemy()
        {
            GivePlayerPayout();

            EnemyQueue.RemoveAt(0);
            if (EnemyQueue.Count == 0) NextWave();

            return EnemyQueue[0];
        }

        public void GivePlayerPayout()
        {
            Player.Gold += EnemyQueue[0].GoldPayout;

            Player.RecoverHealth();
        }

        public void NextWave()
        {
            Wave++;
            Player.RecoverHealth(true);
            GenerateQueue();
        }

        public int? Tick(float dt) 
        {
            if (IsGameOver) return null;
            return EnemyQueue[0].Tick(dt, Player);
        }
    }
}
