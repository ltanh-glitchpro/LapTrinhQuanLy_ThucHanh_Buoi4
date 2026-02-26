using QLBH.Data;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace QLBH.Forms
{
    public partial class frmHoaDon_ChiTiet : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        int id;
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet =
            new BindingList<DanhSachHoaDon_ChiTiet>();

        public frmHoaDon_ChiTiet(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;
        }

        public void LayNhanVienVaoComboBox()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";
        }

        public void LayKhachHangVaoComboBox()
        {
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoVaTen";
        }

        public void LaySanPhamVaoComboBox()
        {
            cboSanPham.DataSource = context.SanPham.ToList();
            cboSanPham.ValueMember = "ID";
            cboSanPham.DisplayMember = "TenSanPham";
        }

        public void BatTatChucNang()
        {
            if (id == 0 && hoaDonChiTiet.Count == 0)
            {
                cboKhachHang.Text = "";
                cboNhanVien.Text = "";
                cboSanPham.Text = "";

                numSoLuongBan.Value = 1;
                numDonGiaBan.Value = 0;
            }

            btnLuuHoaDon.Enabled = hoaDonChiTiet.Count > 0;
            btnXoa.Enabled = hoaDonChiTiet.Count > 0;
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            LayNhanVienVaoComboBox();
            LayKhachHangVaoComboBox();
            LaySanPhamVaoComboBox();

            dataGridView.AutoGenerateColumns = false;
            if (id != 0) // Đã tồn tại chi tiết 
            {
                var hoaDon = context.HoaDon.Where(r => r.ID == id).SingleOrDefault();
                cboNhanVien.SelectedValue = hoaDon.NhanVienID;
                cboKhachHang.SelectedValue = hoaDon.KhachHangID;
                txtGhiChuHoaDon.Text = hoaDon.GhiChuHoaDon;

                var ct = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
                {
                    ID = r.ID,
                    HoaDonID = r.HoaDonID,
                    SanPhamID = r.SanPhamID,
                    TenSanPham = r.SanPham.TenSanPham,
                    SoLuongBan = r.SoLuongBan,
                    DonGiaBan = r.DonGiaBan,
                    ThanhTien = Convert.ToInt32(r.SoLuongBan * r.DonGiaBan)
                }).ToList();

                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
            }

            dataGridView.DataSource = hoaDonChiTiet;

            BatTatChucNang();
        }


        private void btnXacNhanBan_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm");
                return;
            }

            if (numSoLuongBan.Value <= 0)
            {
                MessageBox.Show("Số lượng phải > 0");
                return;
            }

            if (numDonGiaBan.Value <= 0)
            {
                MessageBox.Show("Đơn giá phải > 0");
                return;
            }

            int maSanPham =
                Convert.ToInt32(cboSanPham.SelectedValue);

            var chiTiet =
                hoaDonChiTiet.FirstOrDefault(
                x => x.SanPhamID == maSanPham);


            if (chiTiet != null)
            {
                chiTiet.SoLuongBan =
                    Convert.ToInt32(numSoLuongBan.Value);

                chiTiet.DonGiaBan =
                    Convert.ToInt32(numDonGiaBan.Value);

                chiTiet.ThanhTien =
                    Convert.ToInt32(
                        numSoLuongBan.Value *
                        numDonGiaBan.Value);

                dataGridView.Refresh();
            }
            else
            {
                DanhSachHoaDon_ChiTiet ct =
                    new DanhSachHoaDon_ChiTiet();

                ct.ID = 0;
                ct.HoaDonID = id;
                ct.SanPhamID = maSanPham;
                ct.TenSanPham = cboSanPham.Text;
                ct.SoLuongBan =
                    Convert.ToInt32(numSoLuongBan.Value);

                ct.DonGiaBan =
                    Convert.ToInt32(numDonGiaBan.Value);

                ct.ThanhTien =
                    Convert.ToInt32(
                        numSoLuongBan.Value *
                        numDonGiaBan.Value);

                hoaDonChiTiet.Add(ct);
            }

            BatTatChucNang();
        }



        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            int maSanPham =
              Convert.ToInt32(
              dataGridView.CurrentRow
              .Cells["SanPhamID"].Value);

            var chiTiet =
                hoaDonChiTiet.FirstOrDefault(
                x => x.SanPhamID == maSanPham);

            if (chiTiet != null)
                hoaDonChiTiet.Remove(chiTiet);

            BatTatChucNang();
        }


        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Chọn nhân viên");
                return;
            }

            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Chọn khách hàng");
                return;
            }


            if (id != 0)
            {
                HoaDon hd = context.HoaDon.Find(id);

                if (hd != null)
                {
                    hd.NhanVienID =
                        Convert.ToInt32(
                        cboNhanVien.SelectedValue);

                    hd.KhachHangID =
                        Convert.ToInt32(
                        cboKhachHang.SelectedValue);

                    hd.GhiChuHoaDon =
                        txtGhiChuHoaDon.Text;

                    context.HoaDon.Update(hd);


                    var old =
                      context.HoaDon_ChiTiet
                      .Where(r => r.HoaDonID == id)
                      .ToList();

                    context.HoaDon_ChiTiet.RemoveRange(old);


                    foreach (var item in hoaDonChiTiet)
                    {
                        HoaDon_ChiTiet ct =
                            new HoaDon_ChiTiet();

                        ct.HoaDonID = id;
                        ct.SanPhamID = item.SanPhamID;
                        ct.SoLuongBan = item.SoLuongBan;
                        ct.DonGiaBan = item.DonGiaBan;

                        context.HoaDon_ChiTiet.Add(ct);
                    }

                    context.SaveChanges();
                }
            }
            else
            {
                HoaDon hd = new HoaDon();

                hd.NhanVienID =
                    Convert.ToInt32(
                    cboNhanVien.SelectedValue);

                hd.KhachHangID =
                    Convert.ToInt32(
                    cboKhachHang.SelectedValue);

                hd.NgayLap = DateTime.Now;
                hd.GhiChuHoaDon =
                    txtGhiChuHoaDon.Text;

                context.HoaDon.Add(hd);
                context.SaveChanges();


                foreach (var item in hoaDonChiTiet)
                {
                    HoaDon_ChiTiet ct =
                        new HoaDon_ChiTiet();

                    ct.HoaDonID = hd.ID;
                    ct.SanPhamID = item.SanPhamID;
                    ct.SoLuongBan = item.SoLuongBan;
                    ct.DonGiaBan = item.DonGiaBan;

                    context.HoaDon_ChiTiet.Add(ct);
                }

                context.SaveChanges();
            }

            MessageBox.Show("Đã lưu thành công");
            // signal parent form that save happened
            this.DialogResult = DialogResult.OK;
            Close();
        }


        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
                return;

            int maSanPham =
                Convert.ToInt32(cboSanPham.SelectedValue);

            var sanPham =
                context.SanPham.Find(maSanPham);

            if (sanPham != null)
                numDonGiaBan.Value = sanPham.DonGia;
        }
    }
}