using System;
using System.Collections;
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
using QuanlydiemProject.DTOs;
using QuanlydiemProject.Models;
using System.Linq;

namespace QuanlydiemProject
{
    /// <summary>
    /// Interaction logic for UpdateClass.xaml
    /// </summary>
    public partial class UpdateClass : Window, INotifyPropertyChanged
    {
        public Lop Lop = new Lop();
        private bool _isInitialized = false;
        QldContext context = new QldContext();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<UserDTO> _courses;

        public ObservableCollection<UserDTO> users
        {
            get { return _courses; }
            set
            {
                _courses = value;
                OnPropertyChanged();
            }
        }
        public int classId;

        public UpdateClass(int classId)
        {

            InitializeComponent();

            this.DataContext = this;
            Lop = context.Lops.Where(x => x.Id == classId).Include(x => x.ThuocLops).SingleOrDefault();
            tenlop.Text = Lop.TenLop;
            var listIdStudent = Lop.ThuocLops.Select(x => x.UserId).ToList();


            var lisstStudentDTO = context.Users.Include(x => x.Role).Where(x => x.RoleId == 3).Select(x => new UserDTO
            {
                UserId = x.UserId,
                Mssv = x.Mssv,
                FullName = x.FullName,
                UserName = x.UserName,
                Password = x.Password,
                RoleId = x.RoleId,
                Status = x.Status,
                Role = x.Role,
                IsSelected = listIdStudent.Contains(x.UserId),
            }).ToList();

            _courses = new ObservableCollection<UserDTO>(lisstStudentDTO);
            users = _courses;
            studentlist.ItemsSource = users;
            this.classId = classId;

            _isInitialized = true;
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
            if (!_isInitialized) return; // bỏ qua khi đang khởi tạo
            var checkbox = sender as CheckBox;
            if (checkbox?.DataContext is UserDTO row)
            {
                //MessageBox.Show($"Checked UserId: {row.UserId}");
                StudentsList.Add(row.UserId);
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized) return; // bỏ qua khi đang khởi tạo
            var checkbox = sender as CheckBox;
            if (checkbox?.DataContext is UserDTO row)
            {
                //MessageBox.Show($"Checked UserId: {row.UserId}");
                if (StudentsList.Contains(row.UserId))
                {
                    StudentsList.Remove(row.UserId);
                }
            }
        }

        public void save(object sender, RoutedEventArgs e)
        {
            try
            {
                //StudentsList
                var Lophientai = context.Lops.Where(x => x.Id == classId).Include(x => x.ThuocLops).SingleOrDefault();
                var TenLopStr = tenlop.Text;
                if (string.IsNullOrEmpty(TenLopStr))
                {
                    MessageBox.Show("Class name not entered.");
                    return;
                }

                if (Lophientai != null)
                {
                    Lophientai.TenLop = TenLopStr;
                    context.Entry(Lophientai).Property(x => x.TenLop).IsModified = true;
                    context.SaveChanges();

                    // Lấy danh sách hiện tại (chắc chắn là List<int>)
                    var StudentId_hientai = Lophientai.ThuocLops
                        .Where(x => x.UserId.HasValue)
                        .Select(x => x.UserId.Value)
                        .ToList();

                    var StudentId_bixoa = new List<int>();
                    var StudentId_them = new List<int>();

                    // Tìm danh sách bị xóa
                    foreach (var id in StudentId_hientai)
                    {
                        if (!StudentsList.Contains(id))
                        {
                            StudentId_bixoa.Add(id);
                        }
                    }

                    // Tìm danh sách thêm mới
                    foreach (var id in StudentsList)
                    {
                        if (!StudentId_hientai.Contains(id))
                        {
                            StudentId_them.Add(id);
                        }
                    }

                    // Thêm mới
                    foreach (var id in StudentId_them)
                    {
                        context.Add(new ThuocLop
                        {
                            IdLop = classId,
                            UserId = id,
                            Status = 1
                        });
                    }

                    // Xóa
                    foreach (var id in StudentId_bixoa)
                    {
                        var thuocLop = context.ThuocLops
                            .SingleOrDefault(x => x.IdLop == classId && x.UserId == id);
                        if (thuocLop != null)
                        {
                            context.Remove(thuocLop);
                        }
                    }

                    // Chỉ gọi SaveChanges 1 lần
                    context.SaveChanges();
                    ManageClass manageClass = new ManageClass();
                    manageClass.Show();
                    this.Close();
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
