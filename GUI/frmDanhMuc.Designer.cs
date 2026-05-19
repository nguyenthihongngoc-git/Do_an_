namespace GUI
{
    partial class frmDanhMuc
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
            this.tabDanhMuc = new System.Windows.Forms.TabControl();
            this.tabLopHoc = new System.Windows.Forms.TabPage();
            this.cboKhoi = new System.Windows.Forms.ComboBox();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.txtMaLop = new System.Windows.Forms.TextBox();
            this.dgvLopHoc = new System.Windows.Forms.DataGridView();
            this.btnLamMoiLop = new System.Windows.Forms.Button();
            this.btnXoaLop = new System.Windows.Forms.Button();
            this.btnSuaLop = new System.Windows.Forms.Button();
            this.btnThemLop = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabMonHoc = new System.Windows.Forms.TabPage();
            this.tabNamHoc = new System.Windows.Forms.TabPage();
            this.tabHocKy = new System.Windows.Forms.TabPage();
            this.tabLoaiDiem = new System.Windows.Forms.TabPage();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.txtMaMon = new System.Windows.Forms.TextBox();
            this.dgvMonHoc = new System.Windows.Forms.DataGridView();
            this.btnLamMoiMon = new System.Windows.Forms.Button();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.btnSuaMon = new System.Windows.Forms.Button();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTenNamHoc = new System.Windows.Forms.TextBox();
            this.txtMaNamHoc = new System.Windows.Forms.TextBox();
            this.dgvNamHoc = new System.Windows.Forms.DataGridView();
            this.btnLamMoiNamHoc = new System.Windows.Forms.Button();
            this.btnXoaNamHoc = new System.Windows.Forms.Button();
            this.btnSuaNamHoc = new System.Windows.Forms.Button();
            this.btnThemNamHoc = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cboNamHoc = new System.Windows.Forms.ComboBox();
            this.txtMaHocKy = new System.Windows.Forms.TextBox();
            this.dgvHocKy = new System.Windows.Forms.DataGridView();
            this.btnLamMoiHocKy = new System.Windows.Forms.Button();
            this.btnXoaHocKy = new System.Windows.Forms.Button();
            this.btnSuaHocKy = new System.Windows.Forms.Button();
            this.btnThemHocKy = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtMaLoaiDiem = new System.Windows.Forms.TextBox();
            this.dgvLoaiDiem = new System.Windows.Forms.DataGridView();
            this.btnLamMoiLoaiDiem = new System.Windows.Forms.Button();
            this.btnXoaLoaiDiem = new System.Windows.Forms.Button();
            this.btnSuaLoaiDiem = new System.Windows.Forms.Button();
            this.btnThemLoaiDiem = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.numHeSoMon = new System.Windows.Forms.NumericUpDown();
            this.cboTenHocKy = new System.Windows.Forms.ComboBox();
            this.numHeSoLoaiDiem = new System.Windows.Forms.NumericUpDown();
            this.txtTenLoaiDiem = new System.Windows.Forms.TextBox();
            this.tabDanhMuc.SuspendLayout();
            this.tabLopHoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHoc)).BeginInit();
            this.tabMonHoc.SuspendLayout();
            this.tabNamHoc.SuspendLayout();
            this.tabHocKy.SuspendLayout();
            this.tabLoaiDiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonHoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNamHoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocKy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiDiem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHeSoMon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHeSoLoaiDiem)).BeginInit();
            this.SuspendLayout();
            // 
            // tabDanhMuc
            // 
            this.tabDanhMuc.Controls.Add(this.tabLopHoc);
            this.tabDanhMuc.Controls.Add(this.tabMonHoc);
            this.tabDanhMuc.Controls.Add(this.tabNamHoc);
            this.tabDanhMuc.Controls.Add(this.tabHocKy);
            this.tabDanhMuc.Controls.Add(this.tabLoaiDiem);
            this.tabDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDanhMuc.Location = new System.Drawing.Point(0, 0);
            this.tabDanhMuc.Name = "tabDanhMuc";
            this.tabDanhMuc.SelectedIndex = 0;
            this.tabDanhMuc.Size = new System.Drawing.Size(695, 383);
            this.tabDanhMuc.TabIndex = 0;
            // 
            // tabLopHoc
            // 
            this.tabLopHoc.Controls.Add(this.cboKhoi);
            this.tabLopHoc.Controls.Add(this.txtTenLop);
            this.tabLopHoc.Controls.Add(this.txtMaLop);
            this.tabLopHoc.Controls.Add(this.dgvLopHoc);
            this.tabLopHoc.Controls.Add(this.btnLamMoiLop);
            this.tabLopHoc.Controls.Add(this.btnXoaLop);
            this.tabLopHoc.Controls.Add(this.btnSuaLop);
            this.tabLopHoc.Controls.Add(this.btnThemLop);
            this.tabLopHoc.Controls.Add(this.label3);
            this.tabLopHoc.Controls.Add(this.label2);
            this.tabLopHoc.Controls.Add(this.label1);
            this.tabLopHoc.Location = new System.Drawing.Point(4, 29);
            this.tabLopHoc.Name = "tabLopHoc";
            this.tabLopHoc.Padding = new System.Windows.Forms.Padding(3);
            this.tabLopHoc.Size = new System.Drawing.Size(687, 350);
            this.tabLopHoc.TabIndex = 0;
            this.tabLopHoc.Text = "Lớp Học ";
            this.tabLopHoc.UseVisualStyleBackColor = true;
            // 
            // cboKhoi
            // 
            this.cboKhoi.FormattingEnabled = true;
            this.cboKhoi.Location = new System.Drawing.Point(137, 79);
            this.cboKhoi.Name = "cboKhoi";
            this.cboKhoi.Size = new System.Drawing.Size(121, 28);
            this.cboKhoi.TabIndex = 30;
            // 
            // txtTenLop
            // 
            this.txtTenLop.Location = new System.Drawing.Point(137, 46);
            this.txtTenLop.Name = "txtTenLop";
            this.txtTenLop.Size = new System.Drawing.Size(100, 26);
            this.txtTenLop.TabIndex = 29;
            // 
            // txtMaLop
            // 
            this.txtMaLop.Location = new System.Drawing.Point(137, 13);
            this.txtMaLop.Name = "txtMaLop";
            this.txtMaLop.Size = new System.Drawing.Size(100, 26);
            this.txtMaLop.TabIndex = 28;
            // 
            // dgvLopHoc
            // 
            this.dgvLopHoc.AllowUserToAddRows = false;
            this.dgvLopHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLopHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLopHoc.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvLopHoc.Location = new System.Drawing.Point(3, 152);
            this.dgvLopHoc.MultiSelect = false;
            this.dgvLopHoc.Name = "dgvLopHoc";
            this.dgvLopHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLopHoc.Size = new System.Drawing.Size(681, 195);
            this.dgvLopHoc.TabIndex = 27;
            this.dgvLopHoc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLopHoc_CellClick);
            // 
            // btnLamMoiLop
            // 
            this.btnLamMoiLop.Location = new System.Drawing.Point(366, 122);
            this.btnLamMoiLop.Name = "btnLamMoiLop";
            this.btnLamMoiLop.Size = new System.Drawing.Size(100, 25);
            this.btnLamMoiLop.TabIndex = 26;
            this.btnLamMoiLop.Text = "Làm mới";
            this.btnLamMoiLop.UseVisualStyleBackColor = true;
            this.btnLamMoiLop.Click += new System.EventHandler(this.btnLamMoiLop_Click);
            // 
            // btnXoaLop
            // 
            this.btnXoaLop.Location = new System.Drawing.Point(249, 122);
            this.btnXoaLop.Name = "btnXoaLop";
            this.btnXoaLop.Size = new System.Drawing.Size(100, 25);
            this.btnXoaLop.TabIndex = 25;
            this.btnXoaLop.Text = "Xóa";
            this.btnXoaLop.UseVisualStyleBackColor = true;
            this.btnXoaLop.Click += new System.EventHandler(this.btnXoaLop_Click);
            // 
            // btnSuaLop
            // 
            this.btnSuaLop.Location = new System.Drawing.Point(137, 122);
            this.btnSuaLop.Name = "btnSuaLop";
            this.btnSuaLop.Size = new System.Drawing.Size(100, 25);
            this.btnSuaLop.TabIndex = 24;
            this.btnSuaLop.Text = "Sửa";
            this.btnSuaLop.UseVisualStyleBackColor = true;
            this.btnSuaLop.Click += new System.EventHandler(this.btnSuaLop_Click);
            // 
            // btnThemLop
            // 
            this.btnThemLop.Location = new System.Drawing.Point(31, 122);
            this.btnThemLop.Name = "btnThemLop";
            this.btnThemLop.Size = new System.Drawing.Size(100, 25);
            this.btnThemLop.TabIndex = 23;
            this.btnThemLop.Text = "Thêm";
            this.btnThemLop.UseVisualStyleBackColor = true;
            this.btnThemLop.Click += new System.EventHandler(this.btnThemLop_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Khối";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(40, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tên Lớp";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Mã Lớp";
            // 
            // tabMonHoc
            // 
            this.tabMonHoc.Controls.Add(this.numHeSoMon);
            this.tabMonHoc.Controls.Add(this.txtTenMon);
            this.tabMonHoc.Controls.Add(this.txtMaMon);
            this.tabMonHoc.Controls.Add(this.dgvMonHoc);
            this.tabMonHoc.Controls.Add(this.btnLamMoiMon);
            this.tabMonHoc.Controls.Add(this.btnXoaMon);
            this.tabMonHoc.Controls.Add(this.btnSuaMon);
            this.tabMonHoc.Controls.Add(this.btnThemMon);
            this.tabMonHoc.Controls.Add(this.label4);
            this.tabMonHoc.Controls.Add(this.label5);
            this.tabMonHoc.Controls.Add(this.label6);
            this.tabMonHoc.Location = new System.Drawing.Point(4, 29);
            this.tabMonHoc.Name = "tabMonHoc";
            this.tabMonHoc.Padding = new System.Windows.Forms.Padding(3);
            this.tabMonHoc.Size = new System.Drawing.Size(687, 350);
            this.tabMonHoc.TabIndex = 1;
            this.tabMonHoc.Text = "Môn Học";
            this.tabMonHoc.UseVisualStyleBackColor = true;
            // 
            // tabNamHoc
            // 
            this.tabNamHoc.Controls.Add(this.txtTenNamHoc);
            this.tabNamHoc.Controls.Add(this.txtMaNamHoc);
            this.tabNamHoc.Controls.Add(this.dgvNamHoc);
            this.tabNamHoc.Controls.Add(this.btnLamMoiNamHoc);
            this.tabNamHoc.Controls.Add(this.btnXoaNamHoc);
            this.tabNamHoc.Controls.Add(this.btnSuaNamHoc);
            this.tabNamHoc.Controls.Add(this.btnThemNamHoc);
            this.tabNamHoc.Controls.Add(this.label8);
            this.tabNamHoc.Controls.Add(this.label9);
            this.tabNamHoc.Location = new System.Drawing.Point(4, 29);
            this.tabNamHoc.Name = "tabNamHoc";
            this.tabNamHoc.Padding = new System.Windows.Forms.Padding(3);
            this.tabNamHoc.Size = new System.Drawing.Size(687, 350);
            this.tabNamHoc.TabIndex = 2;
            this.tabNamHoc.Text = "Năm Học";
            this.tabNamHoc.UseVisualStyleBackColor = true;
            // 
            // tabHocKy
            // 
            this.tabHocKy.Controls.Add(this.cboTenHocKy);
            this.tabHocKy.Controls.Add(this.cboNamHoc);
            this.tabHocKy.Controls.Add(this.txtMaHocKy);
            this.tabHocKy.Controls.Add(this.dgvHocKy);
            this.tabHocKy.Controls.Add(this.btnLamMoiHocKy);
            this.tabHocKy.Controls.Add(this.btnXoaHocKy);
            this.tabHocKy.Controls.Add(this.btnSuaHocKy);
            this.tabHocKy.Controls.Add(this.btnThemHocKy);
            this.tabHocKy.Controls.Add(this.label10);
            this.tabHocKy.Controls.Add(this.label11);
            this.tabHocKy.Controls.Add(this.label12);
            this.tabHocKy.Location = new System.Drawing.Point(4, 29);
            this.tabHocKy.Name = "tabHocKy";
            this.tabHocKy.Padding = new System.Windows.Forms.Padding(3);
            this.tabHocKy.Size = new System.Drawing.Size(687, 350);
            this.tabHocKy.TabIndex = 3;
            this.tabHocKy.Text = "Học Kỳ ";
            this.tabHocKy.UseVisualStyleBackColor = true;
            // 
            // tabLoaiDiem
            // 
            this.tabLoaiDiem.Controls.Add(this.txtTenLoaiDiem);
            this.tabLoaiDiem.Controls.Add(this.numHeSoLoaiDiem);
            this.tabLoaiDiem.Controls.Add(this.txtMaLoaiDiem);
            this.tabLoaiDiem.Controls.Add(this.dgvLoaiDiem);
            this.tabLoaiDiem.Controls.Add(this.btnLamMoiLoaiDiem);
            this.tabLoaiDiem.Controls.Add(this.btnXoaLoaiDiem);
            this.tabLoaiDiem.Controls.Add(this.btnSuaLoaiDiem);
            this.tabLoaiDiem.Controls.Add(this.btnThemLoaiDiem);
            this.tabLoaiDiem.Controls.Add(this.label13);
            this.tabLoaiDiem.Controls.Add(this.label14);
            this.tabLoaiDiem.Controls.Add(this.label15);
            this.tabLoaiDiem.Location = new System.Drawing.Point(4, 29);
            this.tabLoaiDiem.Name = "tabLoaiDiem";
            this.tabLoaiDiem.Padding = new System.Windows.Forms.Padding(3);
            this.tabLoaiDiem.Size = new System.Drawing.Size(687, 350);
            this.tabLoaiDiem.TabIndex = 4;
            this.tabLoaiDiem.Text = "Loại Điểm";
            this.tabLoaiDiem.UseVisualStyleBackColor = true;
            // 
            // txtTenMon
            // 
            this.txtTenMon.Location = new System.Drawing.Point(137, 41);
            this.txtTenMon.Name = "txtTenMon";
            this.txtTenMon.Size = new System.Drawing.Size(100, 26);
            this.txtTenMon.TabIndex = 40;
            // 
            // txtMaMon
            // 
            this.txtMaMon.Location = new System.Drawing.Point(137, 8);
            this.txtMaMon.Name = "txtMaMon";
            this.txtMaMon.Size = new System.Drawing.Size(100, 26);
            this.txtMaMon.TabIndex = 39;
            // 
            // dgvMonHoc
            // 
            this.dgvMonHoc.AllowUserToAddRows = false;
            this.dgvMonHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMonHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMonHoc.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvMonHoc.Location = new System.Drawing.Point(3, 148);
            this.dgvMonHoc.MultiSelect = false;
            this.dgvMonHoc.Name = "dgvMonHoc";
            this.dgvMonHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMonHoc.Size = new System.Drawing.Size(681, 199);
            this.dgvMonHoc.TabIndex = 38;
            this.dgvMonHoc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMonHoc_CellClick);
            // 
            // btnLamMoiMon
            // 
            this.btnLamMoiMon.Location = new System.Drawing.Point(366, 117);
            this.btnLamMoiMon.Name = "btnLamMoiMon";
            this.btnLamMoiMon.Size = new System.Drawing.Size(100, 25);
            this.btnLamMoiMon.TabIndex = 37;
            this.btnLamMoiMon.Text = "Làm mới";
            this.btnLamMoiMon.UseVisualStyleBackColor = true;
            this.btnLamMoiMon.Click += new System.EventHandler(this.btnLamMoiMon_Click);
            // 
            // btnXoaMon
            // 
            this.btnXoaMon.Location = new System.Drawing.Point(249, 117);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(100, 25);
            this.btnXoaMon.TabIndex = 36;
            this.btnXoaMon.Text = "Xóa";
            this.btnXoaMon.UseVisualStyleBackColor = true;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            // 
            // btnSuaMon
            // 
            this.btnSuaMon.Location = new System.Drawing.Point(137, 117);
            this.btnSuaMon.Name = "btnSuaMon";
            this.btnSuaMon.Size = new System.Drawing.Size(100, 25);
            this.btnSuaMon.TabIndex = 35;
            this.btnSuaMon.Text = "Sửa";
            this.btnSuaMon.UseVisualStyleBackColor = true;
            this.btnSuaMon.Click += new System.EventHandler(this.btnSuaMon_Click);
            // 
            // btnThemMon
            // 
            this.btnThemMon.Location = new System.Drawing.Point(31, 117);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(100, 25);
            this.btnThemMon.TabIndex = 34;
            this.btnThemMon.Text = "Thêm";
            this.btnThemMon.UseVisualStyleBackColor = true;
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(40, 82);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 20);
            this.label4.TabIndex = 33;
            this.label4.Text = "Hệ số môn";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(40, 45);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 20);
            this.label5.TabIndex = 32;
            this.label5.Text = "Tên Môn";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(40, 8);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 20);
            this.label6.TabIndex = 31;
            this.label6.Text = "Mã Môn";
            // 
            // txtTenNamHoc
            // 
            this.txtTenNamHoc.Location = new System.Drawing.Point(169, 55);
            this.txtTenNamHoc.Name = "txtTenNamHoc";
            this.txtTenNamHoc.Size = new System.Drawing.Size(100, 26);
            this.txtTenNamHoc.TabIndex = 51;
            // 
            // txtMaNamHoc
            // 
            this.txtMaNamHoc.Location = new System.Drawing.Point(169, 18);
            this.txtMaNamHoc.Name = "txtMaNamHoc";
            this.txtMaNamHoc.Size = new System.Drawing.Size(100, 26);
            this.txtMaNamHoc.TabIndex = 50;
            // 
            // dgvNamHoc
            // 
            this.dgvNamHoc.AllowUserToAddRows = false;
            this.dgvNamHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNamHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNamHoc.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvNamHoc.Location = new System.Drawing.Point(3, 146);
            this.dgvNamHoc.MultiSelect = false;
            this.dgvNamHoc.Name = "dgvNamHoc";
            this.dgvNamHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNamHoc.Size = new System.Drawing.Size(681, 201);
            this.dgvNamHoc.TabIndex = 49;
            this.dgvNamHoc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNamHoc_CellClick);
            // 
            // btnLamMoiNamHoc
            // 
            this.btnLamMoiNamHoc.Location = new System.Drawing.Point(366, 115);
            this.btnLamMoiNamHoc.Name = "btnLamMoiNamHoc";
            this.btnLamMoiNamHoc.Size = new System.Drawing.Size(100, 25);
            this.btnLamMoiNamHoc.TabIndex = 48;
            this.btnLamMoiNamHoc.Text = "Làm mới";
            this.btnLamMoiNamHoc.UseVisualStyleBackColor = true;
            this.btnLamMoiNamHoc.Click += new System.EventHandler(this.btnLamMoiNamHoc_Click);
            // 
            // btnXoaNamHoc
            // 
            this.btnXoaNamHoc.Location = new System.Drawing.Point(249, 115);
            this.btnXoaNamHoc.Name = "btnXoaNamHoc";
            this.btnXoaNamHoc.Size = new System.Drawing.Size(100, 25);
            this.btnXoaNamHoc.TabIndex = 47;
            this.btnXoaNamHoc.Text = "Xóa";
            this.btnXoaNamHoc.UseVisualStyleBackColor = true;
            this.btnXoaNamHoc.Click += new System.EventHandler(this.btnXoaNamHoc_Click);
            // 
            // btnSuaNamHoc
            // 
            this.btnSuaNamHoc.Location = new System.Drawing.Point(137, 115);
            this.btnSuaNamHoc.Name = "btnSuaNamHoc";
            this.btnSuaNamHoc.Size = new System.Drawing.Size(100, 25);
            this.btnSuaNamHoc.TabIndex = 46;
            this.btnSuaNamHoc.Text = "Sửa";
            this.btnSuaNamHoc.UseVisualStyleBackColor = true;
            this.btnSuaNamHoc.Click += new System.EventHandler(this.btnSuaNamHoc_Click);
            // 
            // btnThemNamHoc
            // 
            this.btnThemNamHoc.Location = new System.Drawing.Point(31, 115);
            this.btnThemNamHoc.Name = "btnThemNamHoc";
            this.btnThemNamHoc.Size = new System.Drawing.Size(100, 25);
            this.btnThemNamHoc.TabIndex = 45;
            this.btnThemNamHoc.Text = "Thêm";
            this.btnThemNamHoc.UseVisualStyleBackColor = true;
            this.btnThemNamHoc.Click += new System.EventHandler(this.btnThemNamHoc_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(40, 58);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(110, 20);
            this.label8.TabIndex = 43;
            this.label8.Text = "Tên Năm Học ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(40, 21);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 20);
            this.label9.TabIndex = 42;
            this.label9.Text = "Mã Năm Học";
            // 
            // cboNamHoc
            // 
            this.cboNamHoc.FormattingEnabled = true;
            this.cboNamHoc.Location = new System.Drawing.Point(137, 72);
            this.cboNamHoc.Name = "cboNamHoc";
            this.cboNamHoc.Size = new System.Drawing.Size(121, 28);
            this.cboNamHoc.TabIndex = 52;
            // 
            // txtMaHocKy
            // 
            this.txtMaHocKy.Location = new System.Drawing.Point(137, 6);
            this.txtMaHocKy.Name = "txtMaHocKy";
            this.txtMaHocKy.Size = new System.Drawing.Size(100, 26);
            this.txtMaHocKy.TabIndex = 50;
            // 
            // dgvHocKy
            // 
            this.dgvHocKy.AllowUserToAddRows = false;
            this.dgvHocKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHocKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHocKy.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvHocKy.Location = new System.Drawing.Point(3, 146);
            this.dgvHocKy.MultiSelect = false;
            this.dgvHocKy.Name = "dgvHocKy";
            this.dgvHocKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHocKy.Size = new System.Drawing.Size(681, 201);
            this.dgvHocKy.TabIndex = 49;
            this.dgvHocKy.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHocKy_CellClick);
            // 
            // btnLamMoiHocKy
            // 
            this.btnLamMoiHocKy.Location = new System.Drawing.Point(366, 115);
            this.btnLamMoiHocKy.Name = "btnLamMoiHocKy";
            this.btnLamMoiHocKy.Size = new System.Drawing.Size(100, 25);
            this.btnLamMoiHocKy.TabIndex = 48;
            this.btnLamMoiHocKy.Text = "Làm mới";
            this.btnLamMoiHocKy.UseVisualStyleBackColor = true;
            this.btnLamMoiHocKy.Click += new System.EventHandler(this.btnLamMoiHocKy_Click);
            // 
            // btnXoaHocKy
            // 
            this.btnXoaHocKy.Location = new System.Drawing.Point(243, 115);
            this.btnXoaHocKy.Name = "btnXoaHocKy";
            this.btnXoaHocKy.Size = new System.Drawing.Size(100, 25);
            this.btnXoaHocKy.TabIndex = 47;
            this.btnXoaHocKy.Text = "Xóa";
            this.btnXoaHocKy.UseVisualStyleBackColor = true;
            this.btnXoaHocKy.Click += new System.EventHandler(this.btnXoaHocKy_Click);
            // 
            // btnSuaHocKy
            // 
            this.btnSuaHocKy.Location = new System.Drawing.Point(137, 115);
            this.btnSuaHocKy.Name = "btnSuaHocKy";
            this.btnSuaHocKy.Size = new System.Drawing.Size(100, 25);
            this.btnSuaHocKy.TabIndex = 46;
            this.btnSuaHocKy.Text = "Sửa";
            this.btnSuaHocKy.UseVisualStyleBackColor = true;
            this.btnSuaHocKy.Click += new System.EventHandler(this.btnSuaHocKy_Click);
            // 
            // btnThemHocKy
            // 
            this.btnThemHocKy.Location = new System.Drawing.Point(31, 115);
            this.btnThemHocKy.Name = "btnThemHocKy";
            this.btnThemHocKy.Size = new System.Drawing.Size(100, 25);
            this.btnThemHocKy.TabIndex = 45;
            this.btnThemHocKy.Text = "Thêm";
            this.btnThemHocKy.UseVisualStyleBackColor = true;
            this.btnThemHocKy.Click += new System.EventHandler(this.btnThemHocKy_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(40, 80);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(79, 20);
            this.label10.TabIndex = 44;
            this.label10.Text = "Năm Học ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(40, 43);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(94, 20);
            this.label11.TabIndex = 43;
            this.label11.Text = "Tên Học Kỳ ";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(40, 6);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(85, 20);
            this.label12.TabIndex = 42;
            this.label12.Text = "Mã Học Kỳ";
            // 
            // txtMaLoaiDiem
            // 
            this.txtMaLoaiDiem.Location = new System.Drawing.Point(165, 6);
            this.txtMaLoaiDiem.Name = "txtMaLoaiDiem";
            this.txtMaLoaiDiem.Size = new System.Drawing.Size(163, 26);
            this.txtMaLoaiDiem.TabIndex = 50;
            // 
            // dgvLoaiDiem
            // 
            this.dgvLoaiDiem.AllowUserToAddRows = false;
            this.dgvLoaiDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoaiDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoaiDiem.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvLoaiDiem.Location = new System.Drawing.Point(3, 146);
            this.dgvLoaiDiem.MultiSelect = false;
            this.dgvLoaiDiem.Name = "dgvLoaiDiem";
            this.dgvLoaiDiem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoaiDiem.Size = new System.Drawing.Size(681, 201);
            this.dgvLoaiDiem.TabIndex = 49;
            this.dgvLoaiDiem.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoaiDiem_CellClick);
            // 
            // btnLamMoiLoaiDiem
            // 
            this.btnLamMoiLoaiDiem.Location = new System.Drawing.Point(366, 115);
            this.btnLamMoiLoaiDiem.Name = "btnLamMoiLoaiDiem";
            this.btnLamMoiLoaiDiem.Size = new System.Drawing.Size(100, 25);
            this.btnLamMoiLoaiDiem.TabIndex = 48;
            this.btnLamMoiLoaiDiem.Text = "Làm mới";
            this.btnLamMoiLoaiDiem.UseVisualStyleBackColor = true;
            this.btnLamMoiLoaiDiem.Click += new System.EventHandler(this.btnLamMoiLoaiDiem_Click);
            // 
            // btnXoaLoaiDiem
            // 
            this.btnXoaLoaiDiem.Location = new System.Drawing.Point(249, 115);
            this.btnXoaLoaiDiem.Name = "btnXoaLoaiDiem";
            this.btnXoaLoaiDiem.Size = new System.Drawing.Size(100, 25);
            this.btnXoaLoaiDiem.TabIndex = 47;
            this.btnXoaLoaiDiem.Text = "Xóa";
            this.btnXoaLoaiDiem.UseVisualStyleBackColor = true;
            this.btnXoaLoaiDiem.Click += new System.EventHandler(this.btnXoaLoaiDiem_Click);
            // 
            // btnSuaLoaiDiem
            // 
            this.btnSuaLoaiDiem.Location = new System.Drawing.Point(137, 115);
            this.btnSuaLoaiDiem.Name = "btnSuaLoaiDiem";
            this.btnSuaLoaiDiem.Size = new System.Drawing.Size(100, 25);
            this.btnSuaLoaiDiem.TabIndex = 46;
            this.btnSuaLoaiDiem.Text = "Sửa";
            this.btnSuaLoaiDiem.UseVisualStyleBackColor = true;
            this.btnSuaLoaiDiem.Click += new System.EventHandler(this.btnSuaLoaiDiem_Click);
            // 
            // btnThemLoaiDiem
            // 
            this.btnThemLoaiDiem.Location = new System.Drawing.Point(31, 115);
            this.btnThemLoaiDiem.Name = "btnThemLoaiDiem";
            this.btnThemLoaiDiem.Size = new System.Drawing.Size(100, 25);
            this.btnThemLoaiDiem.TabIndex = 45;
            this.btnThemLoaiDiem.Text = "Thêm";
            this.btnThemLoaiDiem.UseVisualStyleBackColor = true;
            this.btnThemLoaiDiem.Click += new System.EventHandler(this.btnThemLoaiDiem_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(40, 80);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(121, 20);
            this.label13.TabIndex = 44;
            this.label13.Text = "Hệ số loại điểm ";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(40, 43);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(111, 20);
            this.label14.TabIndex = 43;
            this.label14.Text = "Tên Loại Điểm";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(40, 6);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(106, 20);
            this.label15.TabIndex = 42;
            this.label15.Text = "Mã Loại Điểm";
            // 
            // numHeSoMon
            // 
            this.numHeSoMon.Location = new System.Drawing.Point(137, 80);
            this.numHeSoMon.Name = "numHeSoMon";
            this.numHeSoMon.Size = new System.Drawing.Size(81, 26);
            this.numHeSoMon.TabIndex = 41;
            // 
            // cboTenHocKy
            // 
            this.cboTenHocKy.FormattingEnabled = true;
            this.cboTenHocKy.Location = new System.Drawing.Point(137, 38);
            this.cboTenHocKy.Name = "cboTenHocKy";
            this.cboTenHocKy.Size = new System.Drawing.Size(121, 28);
            this.cboTenHocKy.TabIndex = 53;
            // 
            // numHeSoLoaiDiem
            // 
            this.numHeSoLoaiDiem.Location = new System.Drawing.Point(165, 80);
            this.numHeSoLoaiDiem.Name = "numHeSoLoaiDiem";
            this.numHeSoLoaiDiem.Size = new System.Drawing.Size(100, 26);
            this.numHeSoLoaiDiem.TabIndex = 51;
            // 
            // txtTenLoaiDiem
            // 
            this.txtTenLoaiDiem.Location = new System.Drawing.Point(165, 43);
            this.txtTenLoaiDiem.Name = "txtTenLoaiDiem";
            this.txtTenLoaiDiem.Size = new System.Drawing.Size(163, 26);
            this.txtTenLoaiDiem.TabIndex = 52;
            // 
            // frmDanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 383);
            this.Controls.Add(this.tabDanhMuc);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmDanhMuc";
            this.Text = "frmDanhMuc";
            this.Load += new System.EventHandler(this.frmDanhMuc_Load);
            this.tabDanhMuc.ResumeLayout(false);
            this.tabLopHoc.ResumeLayout(false);
            this.tabLopHoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHoc)).EndInit();
            this.tabMonHoc.ResumeLayout(false);
            this.tabMonHoc.PerformLayout();
            this.tabNamHoc.ResumeLayout(false);
            this.tabNamHoc.PerformLayout();
            this.tabHocKy.ResumeLayout(false);
            this.tabHocKy.PerformLayout();
            this.tabLoaiDiem.ResumeLayout(false);
            this.tabLoaiDiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonHoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNamHoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocKy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiDiem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHeSoMon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHeSoLoaiDiem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabDanhMuc;
        private System.Windows.Forms.TabPage tabLopHoc;
        private System.Windows.Forms.TabPage tabMonHoc;
        private System.Windows.Forms.TabPage tabNamHoc;
        private System.Windows.Forms.TabPage tabHocKy;
        private System.Windows.Forms.TabPage tabLoaiDiem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboKhoi;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.TextBox txtMaLop;
        private System.Windows.Forms.DataGridView dgvLopHoc;
        private System.Windows.Forms.Button btnLamMoiLop;
        private System.Windows.Forms.Button btnXoaLop;
        private System.Windows.Forms.Button btnSuaLop;
        private System.Windows.Forms.Button btnThemLop;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.TextBox txtMaMon;
        private System.Windows.Forms.DataGridView dgvMonHoc;
        private System.Windows.Forms.Button btnLamMoiMon;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Button btnSuaMon;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTenNamHoc;
        private System.Windows.Forms.TextBox txtMaNamHoc;
        private System.Windows.Forms.DataGridView dgvNamHoc;
        private System.Windows.Forms.Button btnLamMoiNamHoc;
        private System.Windows.Forms.Button btnXoaNamHoc;
        private System.Windows.Forms.Button btnSuaNamHoc;
        private System.Windows.Forms.Button btnThemNamHoc;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cboNamHoc;
        private System.Windows.Forms.TextBox txtMaHocKy;
        private System.Windows.Forms.DataGridView dgvHocKy;
        private System.Windows.Forms.Button btnLamMoiHocKy;
        private System.Windows.Forms.Button btnXoaHocKy;
        private System.Windows.Forms.Button btnSuaHocKy;
        private System.Windows.Forms.Button btnThemHocKy;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtMaLoaiDiem;
        private System.Windows.Forms.DataGridView dgvLoaiDiem;
        private System.Windows.Forms.Button btnLamMoiLoaiDiem;
        private System.Windows.Forms.Button btnXoaLoaiDiem;
        private System.Windows.Forms.Button btnSuaLoaiDiem;
        private System.Windows.Forms.Button btnThemLoaiDiem;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown numHeSoMon;
        private System.Windows.Forms.ComboBox cboTenHocKy;
        private System.Windows.Forms.TextBox txtTenLoaiDiem;
        private System.Windows.Forms.NumericUpDown numHeSoLoaiDiem;
    }
}