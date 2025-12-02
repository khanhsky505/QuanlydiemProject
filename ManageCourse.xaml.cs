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
    /// Interaction logic for ManageCourse.xaml
    /// </summary>
    public partial class ManageCourse : Window, INotifyPropertyChanged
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
        public ManageCourse()
        {
            InitializeComponent();
            this.DataContext = this;

            _courses = new ObservableCollection<Course>(context.Courses.Include(x=>x.IdLopNavigation).Include(x=>x.MaMonNavigation).Include(x=>x.TeacherNavigation).ToList());
            courses = _courses;

            var teacher = context.Users.Where(x=>x.RoleId==2).ToList();
            teacherCombo.ItemsSource = teacher; 
            teacherCombo.SelectedIndex = 0;

            var lop_ = context.Lops.ToList();
            lop.ItemsSource = lop_;
            lop.SelectedIndex = 0;

            var sbj = context.MonHocs.ToList();
            subject.ItemsSource = sbj;
            subject.SelectedIndex = 0;


            

        }

        public void Create(object sender, RoutedEventArgs e)
        {
            try
            {
                var lop_ = (int)lop.SelectedValue;
                var mamon_ =(string) subject.SelectedValue;
                var teacher = (int)teacherCombo.SelectedValue;

                Course course = new Course();
                course.IdLop = lop_;
                course.MaMon = mamon_;
                course.Teacher = teacher;
                context.Add(course);
                context.SaveChanges();


                _courses = new ObservableCollection<Course>(context.Courses.Include(x => x.IdLopNavigation).Include(x => x.MaMonNavigation).Include(x => x.TeacherNavigation).ToList());
                courses = _courses;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void search(object sender, RoutedEventArgs e)
        {
            var class_ss = class_s.Text.Trim();
            var subject = subject_s.Text.Trim();
            var teacher  =teacher_s.Text.Trim();

            var query = context.Courses.Include(x=>x.MaMonNavigation).Include(x=>x.IdLopNavigation).Include(x=>x.TeacherNavigation).AsQueryable();

            if (!string.IsNullOrEmpty(class_ss)) 
            {
                query = query.Where(x => x.IdLopNavigation.TenLop.Contains(class_ss));
            }

            if (!string.IsNullOrEmpty(subject))
            {
                query = query.Where(x => x.MaMonNavigation.MaMon.Contains(subject));
            }

            if (!string.IsNullOrEmpty(teacher))
            {
                query = query.Where(x => x.TeacherNavigation.UserName.Contains(teacher));
            }

            courses = new ObservableCollection<Course>(query.ToList());
            courses = _courses;
        }

        public void update(object sender, RoutedEventArgs e)
        {
            try
            {
                var courese_id_ = int.Parse(courese_id.Text.Trim());
                var lop_ = (int)lop.SelectedValue;
                var mamon_ = (string)subject.SelectedValue;
                var teacher = (int)teacherCombo.SelectedValue;



                Course course = context.Courses.Where(x=>x.Id==courese_id_).SingleOrDefault();
                course.IdLop = lop_;
                course.MaMon = mamon_;
                course.Teacher = teacher;


                context.Entry(course).State = EntityState.Modified;
                context.SaveChanges();

                _courses = new ObservableCollection<Course>(context.Courses.Include(x => x.IdLopNavigation).Include(x => x.MaMonNavigation).Include(x => x.TeacherNavigation).ToList());
                courses = _courses;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void selectC(object sender, RoutedEventArgs e)
        {
            var select = (Course)(sender as ListView).SelectedItem;

            courese_id.Text = select.Id.ToString();
            lop.SelectedValue = select.IdLop;
            subject.SelectedValue  = select.MaMon.ToString();
            teacherCombo.SelectedValue = select.Teacher.ToString();
            courese_id.IsEnabled = false;
        }

        private void Refresh(object sender, RoutedEventArgs e)
        {
            courese_id.Text = "";
            lop.SelectedIndex = 0;
            subject.SelectedIndex = 0;
            courese_id.IsEnabled = false;
        }

        public void back(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();  
            dashboard.Show();
            this.Close();
        }
    }
}
