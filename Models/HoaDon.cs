using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Nhom02_CircleK_DA01.Models;

public partial class HoaDon
{
    public int MaHoaDon { get; set; }

    public int? MaKhachHang { get; set; }

    public int? IdNhanVien { get; set; }

    public int? IdHinhThucThanhToan { get; set; }

    public DateOnly? NgayBan { get; set; }

    public string? TrangThai { get; set; }
	[Browsable(false)]
	public virtual ICollection<HoaDonChiTiet> HoaDonChiTiets { get; set; } = new List<HoaDonChiTiet>();
	[Browsable(false)]
	public virtual HinhThucThanhToan? IdHinhThucThanhToanNavigation { get; set; }
	[Browsable(false)]
	public virtual NhanVien? IdNhanVienNavigation { get; set; }
	[Browsable(false)]
	public virtual KhachHang? MaKhachHangNavigation { get; set; }
}
