namespace QLBH.Forms
{
    partial class frmHoaDon_ChiTiet
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gpbThongTinLoai = new GroupBox();
            lblGhiChu = new Label();
            txtGhiChuHoaDon = new TextBox();
            cboKhachHang = new ComboBox();
            lblKhachHang = new Label();
            cboNhanVien = new ComboBox();
            lblTenNVLap = new Label();
            gpbThongtinchitiethoadon = new GroupBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            SoLuongBan = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            btnXoa = new Button();
            btnXacNhanBan = new Button();
            numSoLuongBan = new NumericUpDown();
            numDonGiaBan = new NumericUpDown();
            lblSoLuongBan = new Label();
            lblDonGiaBan = new Label();
            cboSanPham = new ComboBox();
            lblSanPham = new Label();
            btnLuuHoaDon = new Button();
            btnInHoaDon = new Button();
            btnThoat = new Button();
            gpbThongTinLoai.SuspendLayout();
            gpbThongtinchitiethoadon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).BeginInit();
            SuspendLayout();
            // 
            // gpbThongTinLoai
            // 
            gpbThongTinLoai.Controls.Add(lblGhiChu);
            gpbThongTinLoai.Controls.Add(txtGhiChuHoaDon);
            gpbThongTinLoai.Controls.Add(cboKhachHang);
            gpbThongTinLoai.Controls.Add(lblKhachHang);
            gpbThongTinLoai.Controls.Add(cboNhanVien);
            gpbThongTinLoai.Controls.Add(lblTenNVLap);
            gpbThongTinLoai.Location = new Point(12, 12);
            gpbThongTinLoai.Name = "gpbThongTinLoai";
            gpbThongTinLoai.Size = new Size(970, 103);
            gpbThongTinLoai.TabIndex = 1;
            gpbThongTinLoai.TabStop = false;
            gpbThongTinLoai.Text = "Thông tin hóa đơn";
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(28, 59);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(127, 20);
            lblGhiChu.TabIndex = 12;
            lblGhiChu.Text = "Ghi Chú Hóa Đơn:";
            // 
            // txtGhiChuHoaDon
            // 
            txtGhiChuHoaDon.Location = new Point(189, 58);
            txtGhiChuHoaDon.Name = "txtGhiChuHoaDon";
            txtGhiChuHoaDon.Size = new Size(707, 27);
            txtGhiChuHoaDon.TabIndex = 11;
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(574, 24);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(322, 28);
            cboKhachHang.TabIndex = 10;
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(456, 27);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(112, 20);
            lblKhachHang.TabIndex = 9;
            lblKhachHang.Text = "Khách Hàng (*):";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(189, 24);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(239, 28);
            cboNhanVien.TabIndex = 8;
            // 
            // lblTenNVLap
            // 
            lblTenNVLap.AutoSize = true;
            lblTenNVLap.Location = new Point(28, 27);
            lblTenNVLap.Name = "lblTenNVLap";
            lblTenNVLap.Size = new Size(155, 20);
            lblTenNVLap.TabIndex = 0;
            lblTenNVLap.Text = "Tên Nhân Viên Lập (*):";
            // 
            // gpbThongtinchitiethoadon
            // 
            gpbThongtinchitiethoadon.Controls.Add(dataGridView);
            gpbThongtinchitiethoadon.Controls.Add(btnXoa);
            gpbThongtinchitiethoadon.Controls.Add(btnXacNhanBan);
            gpbThongtinchitiethoadon.Controls.Add(numSoLuongBan);
            gpbThongtinchitiethoadon.Controls.Add(numDonGiaBan);
            gpbThongtinchitiethoadon.Controls.Add(lblSoLuongBan);
            gpbThongtinchitiethoadon.Controls.Add(lblDonGiaBan);
            gpbThongtinchitiethoadon.Controls.Add(cboSanPham);
            gpbThongtinchitiethoadon.Controls.Add(lblSanPham);
            gpbThongtinchitiethoadon.Location = new Point(12, 121);
            gpbThongtinchitiethoadon.Name = "gpbThongtinchitiethoadon";
            gpbThongtinchitiethoadon.Size = new Size(970, 407);
            gpbThongtinchitiethoadon.TabIndex = 2;
            gpbThongtinchitiethoadon.TabStop = false;
            gpbThongtinchitiethoadon.Text = "Thông tin chi tiết hóa đơn";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenSanPham, DonGiaBan, SoLuongBan, ThanhTien });
            dataGridView.Location = new Point(12, 102);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(958, 318);
            dataGridView.TabIndex = 17;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.FillWeight = 16.04278F;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            DonGiaBan.HeaderText = "Đơn giá bán";
            DonGiaBan.MinimumWidth = 6;
            DonGiaBan.Name = "DonGiaBan";
            // 
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            SoLuongBan.HeaderText = "Số lượng bán";
            SoLuongBan.MinimumWidth = 6;
            SoLuongBan.Name = "SoLuongBan";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(822, 48);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 28);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhanBan
            // 
            btnXacNhanBan.Location = new Point(706, 48);
            btnXacNhanBan.Name = "btnXacNhanBan";
            btnXacNhanBan.Size = new Size(110, 28);
            btnXacNhanBan.TabIndex = 15;
            btnXacNhanBan.Text = "Xác Nhận Bán";
            btnXacNhanBan.UseVisualStyleBackColor = true;
            btnXacNhanBan.Click += btnXacNhanBan_Click;
            // 
            // numSoLuongBan
            // 
            numSoLuongBan.Location = new Point(510, 50);
            numSoLuongBan.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuongBan.Name = "numSoLuongBan";
            numSoLuongBan.Size = new Size(171, 27);
            numSoLuongBan.TabIndex = 14;
            numSoLuongBan.ThousandsSeparator = true;
            // 
            // numDonGiaBan
            // 
            numDonGiaBan.Location = new Point(297, 51);
            numDonGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGiaBan.Name = "numDonGiaBan";
            numDonGiaBan.Size = new Size(171, 27);
            numDonGiaBan.TabIndex = 13;
            numDonGiaBan.ThousandsSeparator = true;
            // 
            // lblSoLuongBan
            // 
            lblSoLuongBan.AutoSize = true;
            lblSoLuongBan.Location = new Point(510, 27);
            lblSoLuongBan.Name = "lblSoLuongBan";
            lblSoLuongBan.Size = new Size(124, 20);
            lblSoLuongBan.TabIndex = 12;
            lblSoLuongBan.Text = "Số Lượng Bán (*):";
            // 
            // lblDonGiaBan
            // 
            lblDonGiaBan.AutoSize = true;
            lblDonGiaBan.Location = new Point(297, 27);
            lblDonGiaBan.Name = "lblDonGiaBan";
            lblDonGiaBan.Size = new Size(115, 20);
            lblDonGiaBan.TabIndex = 9;
            lblDonGiaBan.Text = "Đơn Giá Bán (*):";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(28, 50);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(239, 28);
            cboSanPham.TabIndex = 8;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(28, 27);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(97, 20);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "Sản Phẩm (*):";
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.ForeColor = Color.Blue;
            btnLuuHoaDon.Location = new Point(330, 547);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(110, 28);
            btnLuuHoaDon.TabIndex = 18;
            btnLuuHoaDon.Text = "Lưu hóa đơn";
            btnLuuHoaDon.UseVisualStyleBackColor = true;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Location = new Point(456, 547);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(110, 28);
            btnInHoaDon.TabIndex = 19;
            btnInHoaDon.Text = "In hóa đơn… ";
            btnInHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = Color.Red;
            btnThoat.Location = new Point(586, 547);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(110, 28);
            btnThoat.TabIndex = 20;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(994, 587);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(btnInHoaDon);
            Controls.Add(btnThoat);
            Controls.Add(gpbThongtinchitiethoadon);
            Controls.Add(gpbThongTinLoai);
            Name = "frmHoaDon_ChiTiet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa Đơn Chi Tiết";
            Load += frmHoaDon_ChiTiet_Load;
            gpbThongTinLoai.ResumeLayout(false);
            gpbThongTinLoai.PerformLayout();
            gpbThongtinchitiethoadon.ResumeLayout(false);
            gpbThongtinchitiethoadon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gpbThongTinLoai;
        private Label lblKhachHang;
        private ComboBox cboNhanVien;
        private Label lblTenNVLap;
        private ComboBox cboKhachHang;
        private Label lblGhiChu;
        private TextBox txtGhiChuHoaDon;
        private GroupBox gpbThongtinchitiethoadon;
        private Label lblSoLuongBan;
        private Label lblDonGiaBan;
        private ComboBox cboSanPham;
        private Label lblSanPham;
        private NumericUpDown numDonGiaBan;
        private NumericUpDown numSoLuongBan;
        private Button btnXoa;
        private Button btnXacNhanBan;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridViewTextBoxColumn ThanhTien;
        private Button btnLuuHoaDon;
        private Button btnInHoaDon;
        private Button btnThoat;
    }
}