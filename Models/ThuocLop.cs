using System;
using System.Collections.Generic;

namespace QuanlydiemProject.Models;

public partial class ThuocLop
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? IdLop { get; set; }

    public int? Status { get; set; }

    public virtual Lop? IdLopNavigation { get; set; }

    public virtual User? User { get; set; }
}
