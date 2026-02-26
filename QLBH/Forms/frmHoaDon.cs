using QLBH.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBH.Forms
{
    public partial class frmHoaDon : Form
    {
        QLBHDbContext context = new QLBHDbContext();    // Khởi tạo biến ngữ cảnh CSDL 
        int id;                                         // Lấy mã hóa đơn (dùng cho Sửa và Xóa) 

        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;

            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            dataGridView.DataSource = hd;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                frmHoaDon_Load(sender, e); // Tải lại dữ liệu sau khi thêm mới hóa đơn
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Xóa hóa đơn
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                var hoaDon = context.HoaDon.Find(id);
                if (hoaDon != null)
                {
                    context.HoaDon.Remove(hoaDon);
                    context.SaveChanges();
                    MessageBox.Show("Xóa hóa đơn thành công!");
                    frmHoaDon_Load(sender, e); // Tải lại dữ liệu sau khi xóa
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Thoát khỏi form
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // tìm kiếm hóa đơn theo tên nhân viên hoặc khách hàng
            string keyword = txtTimKiem.Text.Trim().ToLower();
            var hd = context.HoaDon.Where(r => r.NhanVien.HoVaTen.ToLower().Contains(keyword) || r.KhachHang.HoVaTen.ToLower().Contains(keyword))
                .Select(r => new DanhSachHoaDon
                {
                    ID = r.ID,
                    NhanVienID = r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien.HoVaTen,
                    KhachHangID = r.KhachHangID,
                    HoVaTenKhachHang = r.KhachHang.HoVaTen,
                    NgayLap = r.NgayLap,
                    GhiChuHoaDon = r.GhiChuHoaDon,
                    TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                    XemChiTiet = "Xem chi tiết"
                }).ToList();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            // Xuất hóa đơn ra file Excel hoặc PDF (chưa triển khai)
             MessageBox.Show("Chức năng xuất hóa đơn chưa được triển khai.");
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            // In hóa đơn (chưa triển khai)
                MessageBox.Show("Chức năng in hóa đơn chưa được triển khai.");
        }
    }
}
