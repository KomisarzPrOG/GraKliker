using System.Collections.ObjectModel;
using System.Diagnostics;

namespace GraKlikanie
{
    public partial class MainPage : ContentPage
    {
        Player player;
        GameManager gameManager;
        Enemy currentEnemy;

        public ObservableCollection<Log> Logs { get; set; } = new ObservableCollection<Log>();

        private IDispatcherTimer _timer;
        private int _equipedWeaponIndex;

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(100);
            _timer.Tick += OnGameTick;
            StartGame();
        }

        public void StartGame()
        {
            Logs.Clear();
            player = new Player();
            _equipedWeaponIndex = 0;
            gameManager = new GameManager(player);
            img_playerSprite.Source = player.CurrentSprite;
            currentEnemy = gameManager.EnemyQueue[0];
            UpdateUI();
            UpdateQueueIcons();

            _timer.Start();
        }

        private void OnGameTick(object? sender, EventArgs e)
        {
            int? damage = gameManager.Tick(0.1f);
            prgBr_attackCooldown.Progress = (double)currentEnemy.CooldownProgress;
            if (damage is null) return;

            if (damage == 0)
                AddLog(LogType.Defend, $"Gracz obronił atak {currentEnemy.Name}");
            else
                AddLog(LogType.Attack, $"{currentEnemy.Name} zaatakował Gracza i zadał mu {damage} DMG");

            UpdateUI();

            if (gameManager.IsGameOver) EndGame();
        }

        private void EndGame()
        {
            _timer.Stop();
            lbl_gameInfo.Text = $"Dotarłeś do fali {gameManager.Wave} i zdobyłeś {player.Gold} G";
            AddLog(LogType.Death, "Gracz umarł");
            grd_gameOver.IsVisible = true;
        }

        private void RestartGame(object sender, EventArgs e)
        {
            grd_gameOver.IsVisible = false;
            StartGame();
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
            if (gameManager.IsGameOver) return;

            int damage = player.Attack(currentEnemy);

            switch(damage)
            {
                case -1: AddLog(LogType.Dodge, $"{currentEnemy.Name} uniknął ataku"); break;
                case 0:  AddLog(LogType.Defend, $"{currentEnemy.Name} obronił atak Gracza"); break;
                default: AddLog(LogType.Attack, $"Gracz zaatakował {currentEnemy.Name} i zadał mu {damage} DMG"); break;
            }

            if (currentEnemy.CurrentHealthPoints <= 0)
            {
                int goldPayout = currentEnemy.GoldPayout;
                AddLog(LogType.Transaction, $"Zdobyto {goldPayout} G!");
                AddLog(LogType.Death, $"Gracz zabił {currentEnemy.Name}");
                currentEnemy = gameManager.NextEnemy();
                UpdateQueueIcons();
            }

            UpdateUI();
        }

        private void UpgradeWeapon(object sender, EventArgs e)
        {
            if (sender is not Element element || !int.TryParse(element.ClassId, out int index)) return;

            Weapon weapon = player.Weapons[index];
            int cost = weapon.UpgradeCost;
            if (player.UpgradeWeapon(weapon))
            {
                AddLog(LogType.Transaction, $"Ulepszono {weapon.Name} za {cost} do poziomu {weapon.Level}");
            }
            UpdateUI();
        }

        private void UpdateUI()
        {
            prgBr_enemyHP.Progress = (double)currentEnemy.CurrentHealthPoints / currentEnemy.HealthPoints;
            img_enemySprite.Source = currentEnemy.EnemySprite;
            prgBr_playerHP.Progress = (double)player.CurrentHealthPoints / player.HealthPoints;
            prgBr_attackCooldown.Progress = (double)currentEnemy.CooldownProgress;
            img_playerSprite.Source = player.CurrentSprite;

            lbl_waveCount.Text = "Wave: " + gameManager.Wave.ToString();

            lbl_statsHP.Text = $"{player.CurrentHealthPoints} / {player.HealthPoints.ToString()} HP";
            lbl_statsAT.Text = "ATK: " + player.Strength.ToString();
            lbl_statsDF.Text = "DEF: " + player.Defence.ToString();

            lbl_goldCount.Text = player.Gold.ToString() + " G";

            lbl_swordLvl.Text = "LV: " + player.Weapons[0].Level;
            lbl_bowLvl.Text = "LV: " + player.Weapons[1].Level;
            lbl_staffLvl.Text = "LV: " + player.Weapons[2].Level;

            lbl_swordStat.Text = "DMG: " + player.Weapons[0].Attack.ToString();
            lbl_bowStat.Text = "DMG: " + player.Weapons[1].Attack.ToString();
            lbl_staffStat.Text = "DMG: " + player.Weapons[2].Attack.ToString();

            btn_swordUpgrade.Text = $"Upgrade {player.Weapons[0].UpgradeCost.ToString()} G";
            btn_bowUpgrade.Text = $"Upgrade {player.Weapons[1].UpgradeCost.ToString()} G";
            btn_staffUpgrade.Text = $"Upgrade {player.Weapons[2].UpgradeCost.ToString()} G";


            btn_swordUpgrade.IsEnabled = player.Gold >= player.Weapons[0].UpgradeCost;
            btn_bowUpgrade.IsEnabled = player.Gold >= player.Weapons[1].UpgradeCost;
            btn_staffUpgrade.IsEnabled = player.Gold >= player.Weapons[2].UpgradeCost;

            switch(_equipedWeaponIndex)
            {
                case 0:
                    flxLt_sword.BackgroundColor = Color.FromRgba(238, 238, 238, 100);
                    flxLt_bow.BackgroundColor = Colors.Transparent;
                    flxLt_staff.BackgroundColor = Colors.Transparent;
                    break;
                case 1:
                    flxLt_sword.BackgroundColor = Colors.Transparent;
                    flxLt_bow.BackgroundColor = Color.FromRgba(238, 238, 238, 100);
                    flxLt_staff.BackgroundColor = Colors.Transparent;
                    break;
                case 2:
                    flxLt_sword.BackgroundColor = Colors.Transparent;
                    flxLt_bow.BackgroundColor = Colors.Transparent;
                    flxLt_staff.BackgroundColor = Color.FromRgba(238, 238, 238, 100);
                    break;
            }
        }

        private void UpdateQueueIcons()
        {
            fxLt_enemyQue.Children.Clear();

            int i = 0;
            foreach(var enemy in gameManager.EnemyQueue)
            {
                fxLt_enemyQue.Children.Add(new Image
                {
                    Source = enemy.EnemyIcon,
                    WidthRequest = 28,
                    HeightRequest = 28,
                    Aspect = Aspect.AspectFit,
                    Margin = new Thickness(1),
                    Opacity = i == 0 ? 1 : 0.6
                });
                i++;
            }
        }

        public void AddLog(LogType type, string message)
        {
            Log newLog = new Log(type, message);

            Logs.Insert(0, newLog);
            if (Logs.Count > 50) Logs.RemoveAt(Logs.Count - 1);
        }

        private void EquipWeapon(object sender, TappedEventArgs e)
        {
            if (sender is not Element element || !int.TryParse(element.ClassId, out int index)) return;
            
            player.EquipWeapon(player.Weapons[index]);
            _equipedWeaponIndex = index;
            UpdateUI();
        }
    }
}
