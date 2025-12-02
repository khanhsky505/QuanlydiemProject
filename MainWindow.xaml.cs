using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using QuanlydiemProject.Models;

namespace QuanlydiemProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        QldContext context = new QldContext();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
        }
        private void RedirectLink(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "http://localhost:9999/mavenproject1",
                UseShellExecute = true
            });
        }

        private void login(object sender, RoutedEventArgs e)
        {
            string username_ = username.Text;
            string pass_ = password.Password;

            var user = context.Users.Where(x => x.UserName.Equals(username_)).FirstOrDefault();
            if (user != null)
            {
                if (user.Status == 0)
                {
                    MessageBox.Show("Account ban !!!");
                    return;
                }
                if (user.Password.Equals(pass_))
                {
                    var role = user.RoleId;
                    if (role == 1)
                    {
                        Dashboard dashboard = new Dashboard();
                        dashboard.Show();
                        this.Close();
                    }
                    if (role == 2)
                    {
                        ViewCourse course = new ViewCourse(user.UserId);   
                        course.Show();
                        this.Close();
                    }
                    if (role == 3)
                    {
                        ViewMark viewMark = new ViewMark(user.UserId);
                        viewMark.Show();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Password incorrect !!!");
                }
            }
            else
            {
                MessageBox.Show("User not exits !!!");
            }
        }
    }
}