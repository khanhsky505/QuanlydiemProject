using System;
using System.Collections.Generic;

namespace QuanlydiemProject.Models;

public partial class MonHoc
{
    public string MaMon { get; set; } = null!;

    public string? TenMon { get; set; }

    public int? Status { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
