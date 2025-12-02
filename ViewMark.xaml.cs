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
    /// Interaction logic for ViewMark.xaml
    /// </summary>
    public partial class ViewMark : Window, INotifyPropertyChanged
    {
        QldContext context = new QldContext();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<Course> _courses;

        public ObservableCollection<Course> monHocs
        {
            get { return _courses; }
            set
            {
                _courses = value;
                OnPropertyChanged();
            }
        }
        public ViewMark(int userid)
        {
            InitializeComponent();
            this.DataContext = this;

            var thuoclop = context.ThuocLops.Where(x => x.UserId == userid).Select(x=>x.IdLop).ToList();
            var course = context.Courses.Where(x => thuoclop.Contains(x.IdLop)).Include(x => x.MaMonNavigation).Include(x => x.IdLopNavigation).Include(x => x.TeacherNavigation).ToList();

            _courses = new ObservableCollection<Course>(course);
            monHocs = _courses;
            //var monhoc = context.MonHocs.Where(x => thuoclop.con)
            currentUserId = userid;
        }




        private int currentUserId;

        public void SelectC(object sender, RoutedEventArgs e)
        {
            var select = (Course)(sender as ListView).SelectedItem;
            if (select == null)
            {
                return;
            }
            int id = select.Id;
            

            var mark = context.Marks.Where(x=>x.CourseId==id && 
            x.UserId == currentUserId).FirstOrDefault();

            subject.Text = select.MaMonNavigation.TenMon;
            @class.Text = select.IdLopNavigation.TenLop;

            var user = context.Users.Where(x => x.UserName.Contains(select.TeacherNavigation.UserName)).FirstOrDefault();

            teacher.Text = user.FullName;


            if (mark != null)
            {
                pt1.Text = mark.Pt1.HasValue ? mark.Pt1.ToString() : "---";
                pt2.Text = mark.Pt2.HasValue ? mark.Pt2.ToString() : "---";
                pt3.Text = mark.Pt3.HasValue ? mark.Pt3.ToString() : "---";
                final.Text = mark.Fe.HasValue ? mark.Fe.ToString() : "---";

                double?[] scores = { mark.Pt1, mark.Pt2, mark.Pt3, mark.Fe };
                var validScores = scores.Where(s => s.HasValue).Select(s => s.Value);

                double avgMark = validScores.Any() ? validScores.Average() : 0;

                avg.Text = avgMark.ToString();
            }
            else
            {
                pt1.Text = pt2.Text = pt3.Text = final.Text = "---"; 
            }


        }

        public void exit(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
