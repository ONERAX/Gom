using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Gom
{
    /// <summary>
    /// Логика взаимодействия для BossWindow.xaml
    /// </summary>
    public partial class BossWindow : Window
    {
        public BossWindow()
        {
            InitializeComponent();
        }

        private void RentalBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RentalPage());
        }

        private void ClientBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ClientPage());
        }

        private void JournalBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new JournalPage());
        }
    }
}
