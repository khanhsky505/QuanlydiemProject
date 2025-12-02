using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
using Microsoft.EntityFrameworkCore;
using QuanlydiemProject.Models;

namespace QuanlydiemProject
{
    /// <summary>
    /// Interaction logic for CreateClass.xaml
    /// </summary>
    public partial class CreateClass : Window, INotifyPropertyChanged
    {
        QldContext context = new QldContext();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<User> _courses;

        public ObservableCollection<User> users
        {
            get { return _courses; }
            set
            {
                _courses = value;
                OnPropertyChanged();
            }
        }
        public CreateClass()
        {
            InitializeComponent();
            this.DataContext = this;
            _courses = new ObservableCollection<User>(context.Users.Where(x => x.RoleId == 3).Include(x => x.Role).ToList());
            users = _courses;
            studentlist.ItemsSource = users;
        }

        public void cancel(object sender, RoutedEventArgs e)
        {
            ManageClass manageClass = new ManageClass();
            manageClass.Show();
            this.Close();
        }
        public List<int> StudentsList = new List<int>();

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            var checkbox = sender as CheckBox;
            if (checkbox?.DataContext is User row)
            {
                //MessageBox.Show($"Checked UserId: {row.UserId}");
                StudentsList.Add(row.UserId);
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            var checkbox = sender as CheckBox;
            if (checkbox?.DataContext is User row)
            {
                //MessageBox.Show($"Unchecked UserId: {row.UserId}");
                StudentsList.Remove(row.UserId);
            }
        }

        public void create(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Do you want create class ", "Confirm", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (result == MessageBoxResult.OK)
            {
                if (string.IsNullOrEmpty(tenlop.Text))
                {
                    MessageBox.Show("Class name has not been entered.");
                    return;
                }
                Lop lop = new Lop();
                lop.TenLop = tenlop.Text;
                lop.Status = 1;
                context.Add(lop);
                context.SaveChanges();

                int idlop = lop.Id;

                foreach (var student in StudentsList)
                {
                    ThuocLop thuocLop = new ThuocLop();
                    thuocLop.IdLop = idlop;
                    thuocLop.UserId = student;
                    thuocLop.Status = 1;
                    context.Add(thuocLop);
                    context.SaveChanges();
                }
                ManageClass manageClass = new ManageClass();
                manageClass.Show();
                this.Close();
            }
            else
            {
                return;
            }
        }
    }
}
