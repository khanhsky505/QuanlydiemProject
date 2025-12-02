using System;
using System.Collections.Generic;

namespace QuanlydiemProject.Models;

public partial class Course
{
    public int Id { get; set; }

    public int? IdLop { get; set; }

    public string? MaMon { get; set; }

    public int? Teacher { get; set; }

    public virtual Lop? IdLopNavigation { get; set; }

    public virtual MonHoc? MaMonNavigation { get; set; }

    public virtual ICollection<Mark> Marks { get; set; } = new List<Mark>();

    public virtual User? TeacherNavigation { get; set; }
}
