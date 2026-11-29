using System.Windows;
using System.Windows.Navigation;
using UP._02._01.Pages;

namespace UP._02._01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is System.Windows.Controls.Page page)
            {
                if (!string.IsNullOrEmpty(page.Title))
                {
                    this.Title = page.Title;
                }
            }
        }
    }
}
