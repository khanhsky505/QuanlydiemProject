using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanlydiemProject.Models;

namespace QuanlydiemProject.DTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }

        public string? Mssv { get; set; }

        public string? FullName { get; set; }

        public string? UserName { get; set; }

        public string? Password { get; set; }

        public int? RoleId { get; set; }

        public int? Status { get; set; }

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

        public virtual ICollection<Mark> Marks { get; set; } = new List<Mark>();

        public virtual Role? Role { get; set; }

        public virtual ICollection<ThuocLop> ThuocLops { get; set; } = new List<ThuocLop>();

        public bool IsSelected {  get; set; } 
    }
}
