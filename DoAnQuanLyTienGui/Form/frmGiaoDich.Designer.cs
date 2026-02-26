namespace DoAnQuanLyTienGui.Form
{
    partial class frmGiaoDich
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
            cboNhanVien = new ComboBox();
            dtpNgayGD = new DateTimePicker();
            txtMaSo = new TextBox();
            label4 = new Label();
            btnLuu = new Button();
            groupBox1 = new GroupBox();
            cboLoaiGD = new ComboBox();
            txtSoTien = new TextBox();
            txtMaGD = new TextBox();
            label6 = new Label();
            label3 = new Label();
            label5 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvGiaoDich = new DataGridView();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(559, 94);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(197, 28);
            cboNhanVien.TabIndex = 3;
            // 
            // dtpNgayGD
            // 
            dtpNgayGD.Format = DateTimePickerFormat.Short;
            dtpNgayGD.Location = new Point(559, 25);
            dtpNgayGD.Name = "dtpNgayGD";
            dtpNgayGD.Size = new Size(197, 27);
            dtpNgayGD.TabIndex = 2;
            dtpNgayGD.Value = new DateTime(2026, 2, 5, 0, 0, 0, 0);
            // 
            // txtMaSo
            // 
            txtMaSo.Location = new Point(173, 91);
            txtMaSo.Name = "txtMaSo";
            txtMaSo.Size = new Size(183, 27);
            txtMaSo.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(476, 65);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 0;
            label4.Text = "Loại GD";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(539, 150);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 21;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboLoaiGD);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(dtpNgayGD);
            groupBox1.Controls.Add(txtMaSo);
            groupBox1.Controls.Add(txtSoTien);
            groupBox1.Controls.Add(txtMaGD);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(16, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(877, 138);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sổ tiết kiệm ";
            // 
            // cboLoaiGD
            // 
            cboLoaiGD.FormattingEnabled = true;
            cboLoaiGD.Items.AddRange(new object[] { "Gửi tiền ", "Rút tiền " });
            cboLoaiGD.Location = new Point(559, 60);
            cboLoaiGD.Name = "cboLoaiGD";
            cboLoaiGD.Size = new Size(197, 28);
            cboLoaiGD.TabIndex = 3;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(173, 55);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(183, 27);
            txtSoTien.TabIndex = 1;
            // 
            // txtMaGD
            // 
            txtMaGD.Location = new Point(173, 24);
            txtMaGD.Name = "txtMaGD";
            txtMaGD.Size = new Size(183, 27);
            txtMaGD.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(476, 97);
            label6.Name = "label6";
            label6.Size = new Size(56, 20);
            label6.TabIndex = 0;
            label6.Text = "Tên NV";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(476, 29);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 0;
            label3.Text = "Ngày GD";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(102, 94);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 0;
            label5.Text = "Mã sổ";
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
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã GD";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvGiaoDich);
            groupBox2.Location = new Point(17, 185);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(876, 285);
            groupBox2.TabIndex = 22;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách khách hàng mở sổ tiết kiệm ";
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Location = new Point(-1, 26);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.RowHeadersWidth = 51;
            dgvGiaoDich.Size = new Size(877, 273);
            dgvGiaoDich.TabIndex = 2;
            //dgvGiaoDich.RowPostPaint += dgvGiaoDich_RowPostPaint;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(660, 150);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới ";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(423, 150);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 18;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(295, 150);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 19;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(165, 150);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 20;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // frmGiaoDich
            // 
            ClientSize = new Size(913, 476);
            Controls.Add(btnLuu);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Name = "frmGiaoDich";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giao dịch ";
            Load += frmGiaoDich_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboNhanVien;
        private DateTimePicker dtpNgayGD;
        private TextBox txtMaSo;
        private Label label4;
        private Button btnLuu;
        private GroupBox groupBox1;
        private TextBox txtSoTien;
        private TextBox txtMaGD;
        private Label label6;
        private Label label3;
        private Label label5;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dgvGiaoDich;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cboLoaiGD;
    }
}