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
    /// Interaction logic for ManageSubject.xaml
    /// </summary>
    public partial class ManageSubject : Window, INotifyPropertyChanged
    {
        QldContext context = new QldContext();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<MonHoc> _courses;

        public ObservableCollection<MonHoc> monhoc
        {
            get { return _courses; }
            set
            {
                _courses = value;
                OnPropertyChanged();
            }
        }


        public ManageSubject()
        {
            InitializeComponent();
            this.DataContext = this;

            var statusList = new List<string>();
            var statusList2 = new List<string>();
            statusList.Add("active");
            statusList.Add("deactive");
            statusList2.Add("all");
            statusList2.Add("active");
            statusList2.Add("deactive");
            status.ItemsSource = statusList;
            _courses = new ObservableCollection<MonHoc>(context.MonHocs.ToList());
            monhoc = _courses;
            status_s.ItemsSource = statusList2;
            status_s.SelectedIndex = 0;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        private void selectS(object sender, RoutedEventArgs e)
        {
            code.IsEnabled = false;
            var select = (MonHoc)(sender as ListView).SelectedItem;
            if (select == null)
            {
                return;
            }
            code.Text = select.MaMon;
            subject.Text = select.TenMon;
            status.SelectedValue = select.Status == 0 ? "deactive" : "active";
        }

        private void Refresh(object sender, RoutedEventArgs e)
        {
            code.Text = "";
            subject.Text = "";
            status.SelectedIndex = 0;
            code.IsEnabled = true;
        }
        private void Create(object sender, RoutedEventArgs e)
        {
            try
            {
                var code_ = code.Text;
                var subject_ = subject.Text;
                var status_ = status.SelectedValue.Equals("active") ? 1 : 0;

                MonHoc monHoc = new MonHoc();
                monHoc.MaMon = code_;
                monHoc.TenMon = subject_;
                monHoc.Status = status_;
                context.Add(monHoc);
                context.SaveChanges();

                _courses = new ObservableCollection<MonHoc>(context.MonHocs.ToList());
                monhoc = _courses;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Can't not initialize !!! Pls rollback");
            }

        }

        private void Update(object sender, RoutedEventArgs e)
        {
            var code_ = code.Text;
            if (string.IsNullOrEmpty(code_))
            {
                MessageBox.Show("Please choose subject");
                return;
            }
            var subject_ = subject.Text;
            var status_ = status.SelectedValue.Equals("active") ? 1 : 0;

            var monHoc = new MonHoc();
            monHoc = context.MonHocs.Where(x => x.MaMon.Equals(code_)).FirstOrDefault();
            monHoc.TenMon = subject_;
            monHoc.Status = status_;
            context.Entry(monHoc).State = EntityState.Modified;
            context.SaveChanges();

            _courses = new ObservableCollection<MonHoc>(context.MonHocs.ToList());
            monhoc = _courses;
        }
        public void Search(object sender, RoutedEventArgs e)
        {
            string code = code_s.Text;
            string name = name_s.Text;
            string status = (string)status_s.SelectedValue;

            int status_int = -1;
            if (status.Equals("active"))
            {
                status_int = 1;
            }else if (status.Equals("deactive"))
            {
                status_int = 0;
            }
            
            var monHocs = context.MonHocs.
                Where(x=>string.IsNullOrEmpty(code)||x.MaMon.Contains(code)).
                Where(x=>string.IsNullOrEmpty(name)|| x.TenMon.Contains(name)).
                Where(x=>status_int==-1||x.Status==status_int).ToList();
            _courses = new ObservableCollection<MonHoc>(monHocs);
            monhoc = _courses;
        }
    }
}
