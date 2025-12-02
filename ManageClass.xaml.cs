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
using QuanlydiemProject.Models;

namespace QuanlydiemProject
{
    /// <summary>
    /// Interaction logic for ManageClass.xaml
    /// </summary>
    public partial class ManageClass : Window, INotifyPropertyChanged
    {
        QldContext context = new QldContext();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<Lop> _courses;

        public ObservableCollection<Lop> Lops
        {
            get { return _courses; }
            set
            {
                _courses = value;
                OnPropertyChanged();
            }
        }
        public ManageClass()
        {
            InitializeComponent();
            this.DataContext = this;

            _courses = new ObservableCollection<Lop>(context.Lops.ToList());
            Lops = _courses;

            var statuslist = new List<string>();
            statuslist.Add("active");
            statuslist.Add("deactive");


            var statuslist_ = new List<string>();
            statuslist_.Add("all");
            statuslist_.Add("active");
            statuslist_.Add("deactive");


            
        }

        private void Refresh(object sender, RoutedEventArgs e)
        {
            id.Text = "";
            tenlop.Text = "";

        }
        private void back(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();  
            dashboard.Show();
            this.Close();
        }

        public void double_click(object sender, RoutedEventArgs e)
        {
            
        }

        public void selectC(object sender, RoutedEventArgs e)
        {
            var select = (Lop)(sender as ListView).SelectedItem;
            if (select != null)
            {
                id.Text = select.Id + "";
                tenlop.Text = select.TenLop;
            }
        }

        public void Create(object sender, RoutedEventArgs e)
        {
            CreateClass createClass = new CreateClass();
            createClass.Show();
            this.Close();
        }

        public void update(object sender, RoutedEventArgs e)
        {
            int id_ = 0;
            try
            {
                id_=  int.Parse(id.Text);
            }
            catch (Exception ex) {
                MessageBox.Show("Pls rollback");
                return;
            }
            UpdateClass updateClass = new UpdateClass(id_);
            updateClass.Show();
            this.Close();
        }

        public void Search(object sender, RoutedEventArgs e)
        {
            var name = name_s.Text;
            var idText = id_s.Text?.Trim();

            var lopsss = context.Lops.AsQueryable();


            if (!string.IsNullOrEmpty(name))
            {
                lopsss = lopsss.Where(x => x.TenLop.ToLower().Contains(name.ToLower()));
            }
            if (int.TryParse(idText, out int id))
            {
                lopsss = lopsss.Where(x => x.Id == id); 
            }

            _courses = new ObservableCollection<Lop>(lopsss.ToList());
            Lops = _courses;

        }
    }
}
