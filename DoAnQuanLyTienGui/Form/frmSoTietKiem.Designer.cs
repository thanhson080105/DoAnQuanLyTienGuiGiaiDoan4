namespace DoAnQuanLyTienGui.Form
{
    partial class frmSoTietKiem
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
            groupBox2 = new GroupBox();
            dgvSoTietKiem = new DataGridView();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtLaiSuat = new TextBox();
            txtSoTien = new TextBox();
            txtMaSo = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnLuu = new Button();
            groupBox1 = new GroupBox();
            cboKhachHang = new ComboBox();
            dtpNgayMo = new DateTimePicker();
            txtKyHan = new TextBox();
            label6 = new Label();
            label5 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSoTietKiem).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvSoTietKiem);
            groupBox2.Location = new Point(22, 187);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(876, 285);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách khách hàng mở sổ tiết kiệm ";
            // 
            // dgvSoTietKiem
            // 
            dgvSoTietKiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSoTietKiem.Location = new Point(-1, 26);
            dgvSoTietKiem.Name = "dgvSoTietKiem";
            dgvSoTietKiem.RowHeadersWidth = 51;
            dgvSoTietKiem.Size = new Size(877, 273);
            dgvSoTietKiem.TabIndex = 2;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(665, 152);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 10;
            btnLamMoi.Text = "Làm mới ";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(428, 152);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(300, 152);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 12;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(170, 152);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtLaiSuat
            // 
            txtLaiSuat.Location = new Point(559, 58);
            txtLaiSuat.Name = "txtLaiSuat";
            txtLaiSuat.Size = new Size(197, 27);
            txtLaiSuat.TabIndex = 1;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(173, 55);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(183, 27);
            txtSoTien.TabIndex = 1;
            txtSoTien.TextChanged += txtSoTien_TextChanged;
            // 
            // txtMaSo
            // 
            txtMaSo.Location = new Point(173, 24);
            txtMaSo.Name = "txtMaSo";
            txtMaSo.Size = new Size(183, 27);
            txtMaSo.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(476, 65);
            label4.Name = "label4";
            label4.Size = new Size(63, 20);
            label4.TabIndex = 0;
            label4.Text = "Lãi suất ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(476, 29);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 0;
            label3.Text = "Ngày mở";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(102, 58);
            label2.Name = "label2";
            label2.Size = new Size(59, 20);
            label2.TabIndex = 0;
            label2.Text = "Số tiền ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(102, 26);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã sổ";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(544, 152);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 14;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(dtpNgayMo);
            groupBox1.Controls.Add(txtLaiSuat);
            groupBox1.Controls.Add(txtKyHan);
            groupBox1.Controls.Add(txtSoTien);
            groupBox1.Controls.Add(txtMaSo);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(21, 8);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(877, 138);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sổ tiết kiệm ";
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(559, 94);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(197, 28);
            cboKhachHang.TabIndex = 3;
            // 
            // dtpNgayMo
            // 
            dtpNgayMo.Format = DateTimePickerFormat.Short;
            dtpNgayMo.Location = new Point(559, 25);
            dtpNgayMo.Name = "dtpNgayMo";
            dtpNgayMo.Size = new Size(197, 27);
            dtpNgayMo.TabIndex = 2;
            dtpNgayMo.Value = new DateTime(2026, 2, 5, 0, 0, 0, 0);
            // 
            // txtKyHan
            // 
            txtKyHan.Location = new Point(173, 91);
            txtKyHan.Name = "txtKyHan";
            txtKyHan.Size = new Size(183, 27);
            txtKyHan.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(476, 97);
            label6.Name = "label6";
            label6.Size = new Size(56, 20);
            label6.TabIndex = 0;
            label6.Text = "Tên KH";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(102, 94);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 0;
            label5.Text = "Kỳ hạn";
            // 
            // frmSoTietKiem
            // 
            ClientSize = new Size(910, 481);
            Controls.Add(groupBox2);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(groupBox1);
            Name = "frmSoTietKiem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sổ tiết kiệm ";
            Load += frmSoTietKiem_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSoTietKiem).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvSoTietKiem;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtLaiSuat;
        private TextBox txtSoTien;
        private TextBox txtMaSo;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnLuu;
        private GroupBox groupBox1;
        private DateTimePicker dtpNgayMo;
        private Label label5;
        private TextBox txtKyHan;
        private ComboBox cboKhachHang;
        private Label label6;
    }
}