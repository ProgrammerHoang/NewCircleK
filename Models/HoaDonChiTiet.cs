using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Nhom02_CircleK_DA01.Models;

public partial class HoaDonChiTiet
{
    public int MaHoaDon { get; set; }

    public int IdSanPhamChiTiet { get; set; }

    public int? SoLuong { get; set; }

    public decimal? GiaBan { get; set; }
	[Browsable(false)]
	public virtual SanPhamChiTiet IdSanPhamChiTietNavigation { get; set; } = null!;
	[Browsable(false)]
	public virtual HoaDon MaHoaDonNavigation { get; set; } = null!;
}
