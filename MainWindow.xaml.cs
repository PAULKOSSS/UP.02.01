using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Navigation;
using UP._02._01.Helpers;
using UP._02._01.Pages;

namespace UP._02._01
{
    /// <summary>Главное окно приложения.</summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ImageSource? icon = ImageHelper.LoadWindowIcon();
            if (icon != null)
            {
                Icon = icon;
            }
            MainFrame.Navigate(new LoginPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is System.Windows.Controls.Page page)
            {
                if (!string.IsNullOrWhiteSpace(page.Title))
                {
                    Title = $"ООО «МирИгрушек» — {page.Title}";
                }
                else
                {
                    Title = "ООО «МирИгрушек»";
                }
            }
        }
    }
}
