using System;
using System.Collections.Generic;

namespace QuanlydiemProject.Models;

public partial class Mark
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public double? Pt1 { get; set; }

    public double? Pt2 { get; set; }

    public double? Pt3 { get; set; }

    public double? Fe { get; set; }

    public int? CourseId { get; set; }

    public virtual Course? Course { get; set; }

    public virtual User? User { get; set; }
}
