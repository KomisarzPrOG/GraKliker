namespace GraKlikanie
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void OpenInventory(object sender, EventArgs e)
        {
            scrlVw_inventory.IsVisible = true;
            scrlVw_logs.IsVisible = false;
        }

        private void OpenLogs(object sender, EventArgs e)
        {
            scrlVw_inventory.IsVisible = false;
            scrlVw_logs.IsVisible = true;
        }
    }
}
