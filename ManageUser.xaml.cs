using Microsoft.EntityFrameworkCore;
using QuanlydiemProject.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QuanlydiemProject
{
    /// <summary>
    /// Interaction logic for ManageUser.xaml
    /// </summary>
    public partial class ManageUser : Window, INotifyPropertyChanged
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


        public ManageUser()
        {
            InitializeComponent();
            this.DataContext = this;
            var allrole = context.Roles.ToList();
            role.ItemsSource = allrole;
            role.SelectedIndex = 0;
            var statusList = new List<string>();
            statusList.Add("active");
            statusList.Add("deactive");
            status.ItemsSource = statusList;
            status.SelectedIndex = 0;
            var allrole2 = context.Roles.ToList();
            allrole2.Add(new Role()
            {
                RoleId = 0,
                RoleName = "all",
            });

            // Gán lại danh sách cho ItemsSource
            role_s.ItemsSource = allrole2;
            role_s.SelectedIndex = allrole2.Count()-1;

            var statusList2 = new List<string>();

            statusList2.Add("all");
            statusList2.Add("active");
            statusList2.Add("deactive");

            status_s.ItemsSource = statusList2;
            status_s.SelectedIndex = 0;

            _courses = new ObservableCollection<User>(context.Users.Where(x => x.RoleId != 1).Include(x => x.Role).ToList());
            users = _courses;

        }

        private void selectU(object sender, RoutedEventArgs e)
        {
            var select = (User)(sender as ListView).SelectedItem;
            if (select == null)
            {
                return;
            }
            id.Text = select.UserId.ToString();
            username.Text = select.UserName;
            code.Text = select.Mssv;
            fullname.Text = select.FullName;
            role.SelectedValue = select.Role.RoleId;
            if (select.Status == 0)
            {
                status.SelectedValue = "deactive";
            }
            else
            {
                status.SelectedValue = "active";
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        //private void Refresh(object sender, RoutedEventArgs e)
        //{
        //    ID.Text = "";
        //    Name.Text = "";
        //    Male.IsChecked = false;
        //    Female.IsChecked = false;
        //    Date.SelectedDate = DateTime.Parse("14/12/2021", new CultureInfo("vi-VN"));

        //    Pos.SelectedIndex = 0;
        //}
        private void create(object sender, RoutedEventArgs e)
        {
            try
            {
                var username_ = username.Text;
                var code_ = code.Text;

                if (code_.Length != 6)
                {
                    MessageBox.Show("MSSV just 6Key", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                //if (username_.Length > 25)
                //{
                //    MessageBox.Show("Username", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                //    return;
                //}

                var role_ = (int)role.SelectedValue;
                var status_ = status.SelectedValue;
                var fullname_ = fullname.Text;
                var newUser = new User();
                newUser.UserName = username_;
                newUser.Password = "123";
                newUser.Mssv = code_;
                newUser.FullName = fullname_;
                newUser.RoleId = role_;
                newUser.Status = status_.Equals("active") ? 1 : 0;
                context.Add(newUser);
                context.SaveChanges();

                _courses = new ObservableCollection<User>(context.Users.Include(x => x.Role).Where(x => x.RoleId != 1).ToList());
                users = _courses;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Can't not initialize !!! Pls rollback");
            }
        }

        private void Refresh(object sender, RoutedEventArgs e)
        {
            id.Text = "";
            code.Text = "";
            fullname.Text = "";
            username.Text = "";
            role.SelectedIndex = 0;
            status.SelectedIndex = 0;

        }
        private void update(object sender, RoutedEventArgs e)
        {
            try
            {
                var id_ = int.Parse(id.Text);
            var username_ = username.Text;
            var code_ = code.Text;
            var role_ = (int)role.SelectedValue;
            var status_ = status.SelectedValue;
            var fullname_ = fullname.Text;

            var user = context.Users.Where(x => x.UserId == id_).FirstOrDefault();
            if (user != null)
            {
                user.UserName = username_;
                user.Mssv = code_;
                user.FullName = fullname_;
                user.RoleId = role_;
                user.Status = status_.Equals("active") ? 1 : 0;
                context.Entry(user).State = EntityState.Modified;
                context.SaveChanges();


                string fullanme = fullname_s.Text;
                string username = username_s.Text;
                var code = code_s.Text;
                int role = (int)role_s.SelectedValue;
                var status = (string)status_s.SelectedValue;

                int status_int = -1;
                if (status.Equals("active"))
                {
                    status_int = 1;
                }
                else if (status.Equals("deactive"))
                {
                    status_int = 0;
                }

                var studentSearch = context.Users.Where(x => string.IsNullOrEmpty(username) || x.UserName.Contains(username))
                    .Where(x => string.IsNullOrEmpty(fullanme) || x.FullName.Contains(fullanme))
                    .Where(x => string.IsNullOrEmpty(code) || x.Mssv.Contains(code))
                    .Where(x => role == 0 || x.RoleId == role)
                    .Where(x => status_int == -1 || x.Status == status_int)
                    .Where(x => x.RoleId != 1).ToList();

                _courses = new ObservableCollection<User>(studentSearch);
                users = _courses;
            }
            else
            {
                MessageBox.Show("User not exits !!!");
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Can't not initialize !!! Pls rollback");
            }
        }

        private void search(object sender, RoutedEventArgs e)
        {
            string fullanme = fullname_s.Text;
            string username = username_s.Text;
            var code = code_s.Text;
            int role = (int)role_s.SelectedValue;
            var status = (string)status_s.SelectedValue;

            int status_int = -1;
            if (status.Equals("active"))
            {
                status_int = 1;
            }
            else if (status.Equals("deactive"))
            {
                status_int = 0;
            }

            var studentSearch = context.Users.Where(x => string.IsNullOrEmpty(username) || x.UserName.Contains(username))
                .Where(x => string.IsNullOrEmpty(fullanme) || x.FullName.Contains(fullanme))
                .Where(x => string.IsNullOrEmpty(code) || x.Mssv.Contains(code))
                .Where(x => role == 0 || x.RoleId == role)
                .Where(x => status_int == -1 || x.Status == status_int)
                .Where(x => x.RoleId != 1).ToList();

            _courses = new ObservableCollection<User>(studentSearch);
            users = _courses;
        }
    }
}
