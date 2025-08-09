using System.Windows;
using System.Windows.Controls;
using EasyLab.Client.Desktop.Services;

namespace EasyLab.Client.Desktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly SyncService _sync = new SyncService();
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (this.FindName("SyncButton") is Button btn)
            {
                btn.Click += async (s, a) =>
                {
                    btn.IsEnabled = false;
                    var old = btn.Content?.ToString();
                    btn.Content = "جاري المزامنة...";
                    try
                    {
                        var result = await _sync.SyncAsync();
                        btn.Content = $"اكتملت المزامنة ({result.TotalChangesDownloadedFromServer + result.TotalChangesUploadedToServer} تغييرات)";
                    }
                    catch (System.Exception ex)
                    {
                        btn.Content = "فشلت المزامنة";
                        MessageBox.Show(ex.Message, "Sync Error");
                    }
                    finally
                    {
                        await System.Threading.Tasks.Task.Delay(1500);
                        btn.Content = old ?? "مزامنة";
                        btn.IsEnabled = true;
                    }
                };
            }
        }
    }
}