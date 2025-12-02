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
    /// Interaction logic for ViewDetailCourse.xaml
    /// </summary>
    public partial class ViewDetailCourse : Window, INotifyPropertyChanged
    {


        QldContext context = new QldContext();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<User> _data;

        public ObservableCollection<User> users
        {
            get { return _data; }
            set
            {
                _data = value;
                OnPropertyChanged();
            }
        }

        public int courseid;
        public int teacherid;
        public Course course { get; set; }
        public ViewDetailCourse(int courseid, int teacherid)
        {
            InitializeComponent();
            this.DataContext = this;

            var students = from c in context.Courses
                           join l in context.Lops on c.IdLop equals l.Id
                           join tl in context.ThuocLops on l.Id equals tl.IdLop
                           join u in context.Users on tl.UserId equals u.UserId
                           where c.Id == courseid
                           select u;

            var listStudent = students.Include(x => x.Role).ToList();
            _data = new ObservableCollection<User>(listStudent);
            users = _data;
            course = context.Courses.Where(x => x.Id == courseid).Include(c => c.IdLopNavigation).SingleOrDefault();
            this.teacherid = teacherid;
            this.courseid = courseid;
            @class.Text = context.Courses.Where(c => c.Id == courseid).Include(c => c.IdLopNavigation).Select(c => c.IdLopNavigation.TenLop).SingleOrDefault();
        }

        public int UserId;

        public void selectStudent(object sender, RoutedEventArgs e)
        {
            var select = (User)(sender as ListView).SelectedItem;
            var mark = context.Marks.Where(c => c.CourseId == this.courseid && c.UserId == select.UserId).SingleOrDefault();

            UserId = select.UserId;
            studentname.Text = select.FullName;
            code.Text = select.Mssv;
            @class.Text = course.IdLopNavigation.TenLop;

            if (mark != null)
            {
                pt1.Text = mark.Pt1.ToString();
                pt2.Text = mark.Pt2.ToString();
                pt3.Text = mark.Pt3.ToString();
                final.Text = mark.Fe.ToString();
            }
            else
            {
                pt1.Text = "";
                pt2.Text = "";
                pt3.Text = "";
                final.Text = "";
            }

        }

        //private int teacherId;
        public void back(object sender, RoutedEventArgs e)
        {
            ViewCourse viewcourse = new ViewCourse(this.teacherid);
            viewcourse.Show();
            this.Close();
        }

        public void save(object sender, RoutedEventArgs e)
        {
            // Hàm kiểm tra: chỉ validate khi có nhập
            bool TryGetScore(string text, out bool hasValue, out double? value)
            {
                hasValue = false;
                value = null;

                // Nếu để trống -> hợp lệ, nhưng không có giá trị
                if (string.IsNullOrWhiteSpace(text))
                {
                    return true;
                }

                hasValue = true;

                double tmp;
                if (!double.TryParse(text, out tmp))
                {
                    MessageBox.Show("Points must be numbers!");
                    return false;
                }
                if (tmp < 0 || tmp > 10)
                {
                    MessageBox.Show("Score must be between 0 and 10!");
                    return false;
                }

                value = tmp;
                return true;
            }

            // Validate từng textbox
            if (!TryGetScore(pt1.Text, out bool hasPt1, out double? pt1Val)) return;
            if (!TryGetScore(pt2.Text, out bool hasPt2, out double? pt2Val)) return;
            if (!TryGetScore(pt3.Text, out bool hasPt3, out double? pt3Val)) return;
            if (!TryGetScore(final.Text, out bool hasFe, out double? feVal)) return;

            // Tìm mark
            var mark = context.Marks
                .SingleOrDefault(c => c.UserId == this.UserId && c.CourseId == this.courseid);

            if (mark != null)
            {
                // Chỉ update ô nào có nhập
                if (hasPt1) mark.Pt1 = pt1Val;
                if (hasPt2) mark.Pt2 = pt2Val;
                if (hasPt3) mark.Pt3 = pt3Val;
                if (hasFe) mark.Fe = feVal;

                context.SaveChanges();
                MessageBox.Show("Update successfully !!!");
            }
            else
            {
                // Insert mới: ô trống -> null
                mark = new Mark
                {
                    UserId = this.UserId,
                    CourseId = this.courseid,

                    Pt1 = pt1Val,  // null nếu chưa nhập
                    Pt2 = pt2Val,
                    Pt3 = pt3Val,
                    Fe = feVal
                };

                context.Add(mark);
                context.SaveChanges();
                MessageBox.Show("Insert successfully !!!");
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
