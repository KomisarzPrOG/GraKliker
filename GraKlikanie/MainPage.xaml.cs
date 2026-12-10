using System.Collections.ObjectModel;

namespace GraKlikanie
{
    public partial class MainPage : ContentPage
    {
        Player player = new Player();
        GameManager gameManager = null;
        Enemy currentEnemy = null;

        public ObservableCollection<Log> Logs { get; set; } = new ObservableCollection<Log>();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            StartGame();
        }

        public void StartGame()
        {
            gameManager = new GameManager(player);

            lbl_statsHP.Text = $"{player.CurrentHealthPoints} / {player.HealthPoints.ToString()} HP";
            lbl_statsAT.Text = "ATK: " + player.Strength.ToString();
            lbl_statsDF.Text = "DEF: " + player.Defence.ToString();

            lbl_waveCount.Text = gameManager.Wave.ToString();

            lbl_goldCount.Text = player.Gold.ToString();

            prgBr_playerHP.Progress = player.CurrentHealthPoints / player.HealthPoints;

            currentEnemy = gameManager.EnemyQueue[0];
            prgBr_enemyHP.Progress = currentEnemy.CurrentHealthPoints / currentEnemy.HealthPoints;

            img_playerSprite.Source = player.CurrentSprite;
            img_enemySprite.Source = currentEnemy.EnemySprite;
        }

        private void OpenInventory(object sender, EventArgs e)
        {
            scrlVw_inventory.IsVisible = true;
            scrlVw_logs.IsVisible = false;
            scrlVw_stats.IsVisible = false;
        }

        private void OpenLogs(object sender, EventArgs e)
        {
            scrlVw_inventory.IsVisible = false;
            scrlVw_logs.IsVisible = true;
            scrlVw_stats.IsVisible = false;
        }

        private void OpenStatistics(object sender, EventArgs e)
        {
            scrlVw_inventory.IsVisible = false;
            scrlVw_logs.IsVisible = false;
            scrlVw_stats.IsVisible = true;
        }

        private void OnEnemyTapped(object sender, TappedEventArgs e)
        {
            int damage = player.Attack(currentEnemy);

            AddLog(LogType.Attack, $"Gracz zaatakował {currentEnemy.Name} i zadał mu {damage} DMG");

            if (currentEnemy.CurrentHealthPoints <= 0)
            {
                currentEnemy = gameManager.NextEnemy();
            }

            UpdateUI();
        }

        private void UpdateUI()
        {
            prgBr_enemyHP.Progress = Math.Round((double)(currentEnemy.CurrentHealthPoints / currentEnemy.HealthPoints), 2);
            img_enemySprite.Source = currentEnemy.EnemySprite;
            prgBr_playerHP.Progress = player.CurrentHealthPoints / player.HealthPoints;

            lbl_waveCount.Text = "Wave: " + gameManager.Wave.ToString();
        }

        public void AddLog(LogType type, string message)
        {
            Log newLog = new Log(type, message);

            Logs.Insert(0, newLog);
        }
    }
}
