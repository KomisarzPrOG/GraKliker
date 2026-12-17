using System.Collections.ObjectModel;

namespace GraKlikanie
{
    public partial class MainPage : ContentPage
    {
        Player player = null!;
        GameManager gameManager = null!;
        Enemy currentEnemy = null!;

        public ObservableCollection<Log> Logs { get; set; } = new ObservableCollection<Log>();

        private IDispatcherTimer _timer;
        private static readonly Color SelectedTileColor = Color.FromArgb("#553C9A");
        private static readonly Color NormalTileColor = Color.FromArgb("#2A2D40");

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
            grd_logs.IsVisible = false;
            scrlVw_stats.IsVisible = false;
        }

        private void OpenLogs(object sender, EventArgs e)
        {
            scrlVw_inventory.IsVisible = false;
            grd_logs.IsVisible = true;
            scrlVw_stats.IsVisible = false;
        }

        private void OpenStatistics(object sender, EventArgs e)
        {
            scrlVw_inventory.IsVisible = false;
            grd_logs.IsVisible = false;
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
                AddLog(LogType.Death, $"Gracz zabił {currentEnemy.Name}");
                AddLog(LogType.Transaction, $"Zdobyto {goldPayout} G!");
                currentEnemy = gameManager.NextEnemy();
                UpdateQueueIcons();
            }

            UpdateUI();
        }

        private void UpgradeWeapon(object sender, EventArgs e)
        {
            if (gameManager.IsGameOver) return;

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
            UpdateBattleUI();
            UpdateHeaderUI();
            UpdateStatsUI();
            UpdateInventoryUI();
        }


        private void UpdateBattleUI()
        {
            prgBr_playerHP.Progress = (double)player.CurrentHealthPoints / player.HealthPoints;
            prgBr_enemyHP.Progress = (double)currentEnemy.CurrentHealthPoints / currentEnemy.HealthPoints;
            prgBr_attackCooldown.Progress = currentEnemy.CooldownProgress;

            img_playerSprite.Source = player.CurrentSprite;
            img_enemySprite.Source = currentEnemy.EnemySprite;
        }


        private void UpdateHeaderUI()
        {
            lbl_waveCount.Text = $"Wave: {gameManager.Wave}";
            lbl_goldCount.Text = $"{player.Gold} G";
        }


        private void UpdateStatsUI()
        {
            // Player Stats
            lbl_statsHP.Text = $"HP: {player.CurrentHealthPoints} / {player.HealthPoints}";
            lbl_statsAT.Text = $"ATK: {player.Strength}";
            lbl_statsDF.Text = $"DEF: {player.Defence}";

            lbl_statsHPLvl.Text = $"LV: {player.HealthLevel}  (+5 HP za poziom)";
            lbl_statsATLvl.Text = $"LV: {player.StrengthLevel}  (+1 ATK za poziom)";
            lbl_statsDFLvl.Text = $"LV: {player.DefenceLevel}  (+1 DEF za poziom)";

            btn_upgradeHealth.Text = $"Upgrade {player.HealthCost} G";
            btn_upgradeStrength.Text = $"Upgrade {player.StrengthCost} G";
            btn_upgradeDefence.Text = $"Upgrade {player.DefenceCost} G";

            btn_upgradeHealth.IsEnabled = player.Gold >= player.HealthCost;
            btn_upgradeStrength.IsEnabled = player.Gold >= player.StrengthCost;
            btn_upgradeDefence.IsEnabled = player.Gold >= player.DefenceCost;

            // Enemy Stats
            lbl_enemyName.Text = currentEnemy.Name;
            lbl_enemyStatsHP.Text = $"HP: {currentEnemy.CurrentHealthPoints} / {currentEnemy.HealthPoints}";
            lbl_enemyStatsAT.Text = $"ATK: {currentEnemy.Strength}";
            lbl_enemyStatsDF.Text = $"DEF: {currentEnemy.Defence}";
            lbl_enemyStatsG.Text = $"G Payout: {currentEnemy.GoldPayout}";
        }


        private void UpdateInventoryUI()
        {
            Label[] levelLabels = { lbl_swordLvl, lbl_bowLvl, lbl_staffLvl };
            Label[] statLabels = { lbl_swordStat, lbl_bowStat, lbl_staffStat };
            Button[] upgradeButtons = { btn_swordUpgrade, btn_bowUpgrade, btn_staffUpgrade };
            VisualElement[] tiles = { grd_sword, grd_bow, grd_staff };

            for (int i = 0; i < player.Weapons.Count; i++)
            {
                Weapon weapon = player.Weapons[i];

                levelLabels[i].Text = $"LV: {weapon.Level}";
                statLabels[i].Text = weapon.Pierce > 0
                                    ? $"DMG: {weapon.Attack}  PIR: {(int)(weapon.Pierce * 100)}%"
                                    : $"DMG: {weapon.Attack}";

                upgradeButtons[i].Text = $"Upgrade {weapon.UpgradeCost} G";
                upgradeButtons[i].IsEnabled = player.Gold >= weapon.UpgradeCost;

                tiles[i].BackgroundColor = weapon == player.EquippedWeapon
                    ? SelectedTileColor
                    : NormalTileColor;
            }
        }

        private void UpdateQueueIcons()
        {
            stk_enemyQueue.Children.Clear();

            int i = 0;
            foreach(var enemy in gameManager.EnemyQueue)
            {
                stk_enemyQueue.Children.Add(new Image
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
            if (gameManager.IsGameOver) return;

            if (sender is not Element element || !int.TryParse(element.ClassId, out int index)) return;
            
            player.EquipWeapon(player.Weapons[index]);
            UpdateUI();
        }

        private void UpgradeStrength(object sender, EventArgs e) { if (gameManager.IsGameOver) return; UpgradeStat("Siłę", player.StrengthCost, player.UpgradeStrength); }
        private void UpgradeDefence(object sender, EventArgs e) { if (gameManager.IsGameOver) return; UpgradeStat("Obronę", player.DefenceCost, player.UpgradeDefence); }
        private void UpgradeHealth(object sender, EventArgs e) { if (gameManager.IsGameOver) return; UpgradeStat("Zdrowie", player.HealthCost, player.UpgradeHealth); }

        private void UpgradeStat(string name, int cost, Func<bool> upgrade)
        {
            if (gameManager.IsGameOver) return;

            if (upgrade())
                AddLog(LogType.Transaction, $"Ulepszono {name} za {cost} G");

            UpdateUI();
        }
    }
}
