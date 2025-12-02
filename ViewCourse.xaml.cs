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
    /// Interaction logic for ViewCourse.xaml
    /// </summary>
    ///
    
    public partial class ViewCourse : Window, INotifyPropertyChanged
    {

        QldContext context = new QldContext();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<Course> _courses;

        public ObservableCollection<Course> courses
        {
            get { return _courses; }
            set
            {
                _courses = value;
                OnPropertyChanged();
            }
        }
        public int teacherId;
        public ViewCourse(int teacherId)
        {
            InitializeComponent();
            this.DataContext = this;

            _courses = new ObservableCollection<Course>(context.Courses.Where(x=>x.Teacher==teacherId).Include(x => x.IdLopNavigation).Include(x => x.MaMonNavigation).Include(x => x.TeacherNavigation).ToList());
            courses = _courses;
            this.teacherId = teacherId;

        }


        public int courseid =-1;


        public void selectC(object sender, RoutedEventArgs e)
        {
            var select = (Course)(sender as ListView).SelectedItem;
            if (select != null) {
                courseid = select.Id;

            }
        }

        public void detail(object sender, RoutedEventArgs e)
        {
            if (courseid != -1)
            {
                ViewDetailCourse viewDetailCourse = new ViewDetailCourse(courseid, this.teacherId);
                viewDetailCourse.Show();
                this.Close();

            }
            else
            {
                MessageBox.Show("please choose course");
            }
        }

        public void Exit(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
