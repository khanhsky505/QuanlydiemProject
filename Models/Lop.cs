using System;
using System.Collections.Generic;

namespace QuanlydiemProject.Models;

public partial class Lop
{
    public int Id { get; set; }

    public string? TenLop { get; set; }

    public int? Status { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<ThuocLop> ThuocLops { get; set; } = new List<ThuocLop>();
}
