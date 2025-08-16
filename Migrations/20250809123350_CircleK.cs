using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nhom02_CircleK_DA01.Migrations
{
    /// <inheritdoc />
    public partial class CircleK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "HinhThucThanhToan",
            //    columns: table => new
            //    {
            //        ID_HinhThucThanhToan = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        TenHinhThucThanhToan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK__HinhThuc__4E2F5D7FD8218167", x => x.ID_HinhThucThanhToan);
            //    });

            //    migrationBuilder.CreateTable(
            //        name: "KhachHang",
            //        columns: table => new
            //        {
            //            MaKhachHang = table.Column<int>(type: "int", nullable: false)
            //                .Annotation("SqlServer:Identity", "1, 1"),
            //            TenKhachHang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //            NgaySinh = table.Column<DateOnly>(type: "date", nullable: true),
            //            SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
            //            DiaChi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__KhachHan__88D2F0E5AC887EE0", x => x.MaKhachHang);
            //        });

            //    migrationBuilder.CreateTable(
            //        name: "KhuyenMai",
            //        columns: table => new
            //        {
            //            ID_KhuyenMai = table.Column<int>(type: "int", nullable: false)
            //                .Annotation("SqlServer:Identity", "1, 1"),
            //            TenKhuyenMai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //            PhanTramKhuyenMai = table.Column<double>(type: "float", nullable: true),
            //            NgayBatDau = table.Column<DateOnly>(type: "date", nullable: true),
            //            NgayKetThuc = table.Column<DateOnly>(type: "date", nullable: true),
            //            DieuKienApDung = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__KhuyenMa__E93749B4481C6430", x => x.ID_KhuyenMai);
            //        });

            //    migrationBuilder.CreateTable(
            //        name: "NhanVien",
            //        columns: table => new
            //        {
            //            ID_NhanVien = table.Column<int>(type: "int", nullable: false)
            //                .Annotation("SqlServer:Identity", "1, 1"),
            //            TenNhanVien = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //            NgaySinh = table.Column<DateOnly>(type: "date", nullable: true),
            //            SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
            //            DiaChi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__NhanVien__EF603D1271540D4D", x => x.ID_NhanVien);
            //        });

            //    migrationBuilder.CreateTable(
            //        name: "SanPham",
            //        columns: table => new
            //        {
            //            ID_SanPham = table.Column<int>(type: "int", nullable: false)
            //                .Annotation("SqlServer:Identity", "1, 1"),
            //            TenSanPham = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //            GiaBan = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
            //            ID_KhuyenMai = table.Column<int>(type: "int", nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__SanPham__617EA3925241D993", x => x.ID_SanPham);
            //            table.ForeignKey(
            //                name: "FK__SanPham__ID_Khuy__38996AB5",
            //                column: x => x.ID_KhuyenMai,
            //                principalTable: "KhuyenMai",
            //                principalColumn: "ID_KhuyenMai");
            //        });

            //    migrationBuilder.CreateTable(
            //        name: "ChamCong",
            //        columns: table => new
            //        {
            //            MaChamCong = table.Column<int>(type: "int", nullable: false)
            //                .Annotation("SqlServer:Identity", "1, 1"),
            //            MaNhanVien = table.Column<int>(type: "int", nullable: true),
            //            NgayLamViec = table.Column<DateOnly>(type: "date", nullable: true),
            //            GioVaoCa = table.Column<TimeOnly>(type: "time", nullable: true),
            //            GioRaCa = table.Column<TimeOnly>(type: "time", nullable: true),
            //            GhiChu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__ChamCong__307331A166E003F3", x => x.MaChamCong);
            //            table.ForeignKey(
            //                name: "FK__ChamCong__MaNhan__5070F446",
            //                column: x => x.MaNhanVien,
            //                principalTable: "NhanVien",
            //                principalColumn: "ID_NhanVien");
            //        });

            //    migrationBuilder.CreateTable(
            //        name: "HoaDon",
            //        columns: table => new
            //        {
            //            MaHoaDon = table.Column<int>(type: "int", nullable: false)
            //                .Annotation("SqlServer:Identity", "1, 1"),
            //            MaKhachHang = table.Column<int>(type: "int", nullable: true),
            //            ID_NhanVien = table.Column<int>(type: "int", nullable: true),
            //            ID_HinhThucThanhToan = table.Column<int>(type: "int", nullable: true),
            //            NgayBan = table.Column<DateOnly>(type: "date", nullable: true),
            //            TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__HoaDon__835ED13BE5B207BA", x => x.MaHoaDon);
            //            table.ForeignKey(
            //                name: "FK__HoaDon__ID_HinhT__49C3F6B7",
            //                column: x => x.ID_HinhThucThanhToan,
            //                principalTable: "HinhThucThanhToan",
            //                principalColumn: "ID_HinhThucThanhToan");
            //            table.ForeignKey(
            //                name: "FK__HoaDon__ID_NhanV__48CFD27E",
            //                column: x => x.ID_NhanVien,
            //                principalTable: "NhanVien",
            //                principalColumn: "ID_NhanVien");
            //            table.ForeignKey(
            //                name: "FK__HoaDon__MaKhachH__47DBAE45",
            //                column: x => x.MaKhachHang,
            //                principalTable: "KhachHang",
            //                principalColumn: "MaKhachHang");
            //        });

            //    migrationBuilder.CreateTable(
            //        name: "PhieuNhapHang",
            //        columns: table => new
            //        {
            //            MaNhapHang = table.Column<int>(type: "int", nullable: false)
            //                .Annotation("SqlServer:Identity", "1, 1"),
            //            ID_SanPham = table.Column<int>(type: "int", nullable: true),
            //            ID_NhanVien = table.Column<int>(type: "int", nullable: true),
            //            TenSanPham = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //            NgayNhap = table.Column<DateOnly>(type: "date", nullable: true),
            //            SoLuong = table.Column<int>(type: "int", nullable: true),
            //            GiaBan = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__PhieuNha__42ECBDEAE6051555", x => x.MaNhapHang);
            //            table.ForeignKey(
            //                name: "FK__PhieuNhap__ID_Nh__412EB0B6",
            //                column: x => x.ID_NhanVien,
            //                principalTable: "NhanVien",
            //                principalColumn: "ID_NhanVien");
            //            table.ForeignKey(
            //                name: "FK__PhieuNhap__ID_Sa__403A8C7D",
            //                column: x => x.ID_SanPham,
            //                principalTable: "SanPham",
            //                principalColumn: "ID_SanPham");
            //        });

            //    migrationBuilder.CreateTable(
            //        name: "SanPhamChiTiet",
            //        columns: table => new
            //        {
            //            ID_SanPhamChiTiet = table.Column<int>(type: "int", nullable: false)
            //                .Annotation("SqlServer:Identity", "1, 1"),
            //            ID_SanPham = table.Column<int>(type: "int", nullable: true),
            //            HanSuDung = table.Column<DateOnly>(type: "date", nullable: true),
            //            SoLuong = table.Column<int>(type: "int", nullable: true),
            //            DonViTinh = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
            //            MoTa = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__SanPhamC__1C0978961E6CE317", x => x.ID_SanPhamChiTiet);
            //            table.ForeignKey(
            //                name: "FK__SanPhamCh__ID_Sa__3B75D760",
            //                column: x => x.ID_SanPham,
            //                principalTable: "SanPham",
            //                principalColumn: "ID_SanPham");
            //        });

            //    migrationBuilder.CreateTable(
            //        name: "HoaDonChiTiet",
            //        columns: table => new
            //        {
            //            MaHoaDon = table.Column<int>(type: "int", nullable: false),
            //            ID_SanPhamChiTiet = table.Column<int>(type: "int", nullable: false),
            //            SoLuong = table.Column<int>(type: "int", nullable: true),
            //            GiaBan = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
            //        },
            //        constraints: table =>
            //        {
            //            table.PrimaryKey("PK__HoaDonCh__F29E46B24091036D", x => new { x.MaHoaDon, x.ID_SanPhamChiTiet });
            //            table.ForeignKey(
            //                name: "FK__HoaDonChi__ID_Sa__4D94879B",
            //                column: x => x.ID_SanPhamChiTiet,
            //                principalTable: "SanPhamChiTiet",
            //                principalColumn: "ID_SanPhamChiTiet");
            //            table.ForeignKey(
            //                name: "FK__HoaDonChi__MaHoa__4CA06362",
            //                column: x => x.MaHoaDon,
            //                principalTable: "HoaDon",
            //                principalColumn: "MaHoaDon");
            //        });

            //    migrationBuilder.CreateIndex(
            //        name: "IX_ChamCong_MaNhanVien",
            //        table: "ChamCong",
            //        column: "MaNhanVien");

            //    migrationBuilder.CreateIndex(
            //        name: "IX_HoaDon_ID_HinhThucThanhToan",
            //        table: "HoaDon",
            //        column: "ID_HinhThucThanhToan");

            //    migrationBuilder.CreateIndex(
            //        name: "IX_HoaDon_ID_NhanVien",
            //        table: "HoaDon",
            //        column: "ID_NhanVien");

            //    migrationBuilder.CreateIndex(
            //        name: "IX_HoaDon_MaKhachHang",
            //        table: "HoaDon",
            //        column: "MaKhachHang");

            //    migrationBuilder.CreateIndex(
            //        name: "IX_HoaDonChiTiet_ID_SanPhamChiTiet",
            //        table: "HoaDonChiTiet",
            //        column: "ID_SanPhamChiTiet");

            //    migrationBuilder.CreateIndex(
            //        name: "IX_PhieuNhapHang_ID_NhanVien",
            //        table: "PhieuNhapHang",
            //        column: "ID_NhanVien");

            //    migrationBuilder.CreateIndex(
            //        name: "IX_PhieuNhapHang_ID_SanPham",
            //        table: "PhieuNhapHang",
            //        column: "ID_SanPham");

            //    migrationBuilder.CreateIndex(
            //        name: "IX_SanPham_ID_KhuyenMai",
            //        table: "SanPham",
            //        column: "ID_KhuyenMai");

            //    migrationBuilder.CreateIndex(
            //        name: "IX_SanPhamChiTiet_ID_SanPham",
            //        table: "SanPhamChiTiet",
            //        column: "ID_SanPham");
        }

            ///// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //    migrationBuilder.DropTable(
            //        name: "ChamCong");

            //    migrationBuilder.DropTable(
            //        name: "HoaDonChiTiet");

            //    migrationBuilder.DropTable(
            //        name: "PhieuNhapHang");

            //    migrationBuilder.DropTable(
            //        name: "SanPhamChiTiet");

            //    migrationBuilder.DropTable(
            //        name: "HoaDon");

            //    migrationBuilder.DropTable(
            //        name: "SanPham");

            //    migrationBuilder.DropTable(
            //        name: "HinhThucThanhToan");

            //    migrationBuilder.DropTable(
            //        name: "NhanVien");

            //    migrationBuilder.DropTable(
            //        name: "KhachHang");

            //    migrationBuilder.DropTable(
            //        name: "KhuyenMai");
        }
    }
}
