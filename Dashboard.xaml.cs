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

namespace QuanlydiemProject
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();
            this.DataContext = this;
        }


        private void user(object sender, RoutedEventArgs e)
        {
            ManageUser user = new ManageUser();
            user.Show();
            this.Close();

        }

        private void classBTN(object sender, RoutedEventArgs e)
        {
            ManageClass user = new ManageClass();
            user.Show();
            this.Close();
        }
        private void SUBJECT(object sender, RoutedEventArgs e)
        {
            ManageSubject user = new ManageSubject();
            user.Show();
            this.Close();
        }

        private void course(object sender, RoutedEventArgs e)
        {
            ManageCourse manageCourse = new ManageCourse(); 
            manageCourse.Show();
            this.Close();
        }

        private void logout(object sender, RoutedEventArgs e)
        {
            MainWindow  mainWindow = new MainWindow();  
            mainWindow.Show();
            this.Close();
        }
    }
}
