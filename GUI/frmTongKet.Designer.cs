namespace GUI
{
    partial class frmTongKet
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
            this.tabTongKet = new System.Windows.Forms.TabControl();
            this.tabTongKetMon = new System.Windows.Forms.TabPage();
            this.dgvTongKetMon = new System.Windows.Forms.DataGridView();
            this.btnLuuTongKetMon = new System.Windows.Forms.Button();
            this.btnTinhTongKetMon = new System.Windows.Forms.Button();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.cboHocKyMon = new System.Windows.Forms.ComboBox();
            this.cboLopMon = new System.Windows.Forms.ComboBox();
            this.cboNamHocMon = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabTongKetHocKy = new System.Windows.Forms.TabPage();
            this.dgvTongKetHK = new System.Windows.Forms.DataGridView();
            this.btnLuuTongKetHK = new System.Windows.Forms.Button();
            this.btnTinhTongKetHK = new System.Windows.Forms.Button();
            this.cboHocKyHK = new System.Windows.Forms.ComboBox();
            this.cboLopHK = new System.Windows.Forms.ComboBox();
            this.cboNamHocHK = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tabTongKet.SuspendLayout();
            this.tabTongKetMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongKetMon)).BeginInit();
            this.tabTongKetHocKy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongKetHK)).BeginInit();
            this.SuspendLayout();
            // 
            // tabTongKet
            // 
            this.tabTongKet.Controls.Add(this.tabTongKetMon);
            this.tabTongKet.Controls.Add(this.tabTongKetHocKy);
            this.tabTongKet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabTongKet.Location = new System.Drawing.Point(0, 0);
            this.tabTongKet.Name = "tabTongKet";
            this.tabTongKet.SelectedIndex = 0;
            this.tabTongKet.Size = new System.Drawing.Size(695, 383);
            this.tabTongKet.TabIndex = 0;
            // 
            // tabTongKetMon
            // 
            this.tabTongKetMon.Controls.Add(this.dgvTongKetMon);
            this.tabTongKetMon.Controls.Add(this.btnLuuTongKetMon);
            this.tabTongKetMon.Controls.Add(this.btnTinhTongKetMon);
            this.tabTongKetMon.Controls.Add(this.cboMonHoc);
            this.tabTongKetMon.Controls.Add(this.cboHocKyMon);
            this.tabTongKetMon.Controls.Add(this.cboLopMon);
            this.tabTongKetMon.Controls.Add(this.cboNamHocMon);
            this.tabTongKetMon.Controls.Add(this.label3);
            this.tabTongKetMon.Controls.Add(this.label4);
            this.tabTongKetMon.Controls.Add(this.label2);
            this.tabTongKetMon.Controls.Add(this.label1);
            this.tabTongKetMon.Location = new System.Drawing.Point(4, 29);
            this.tabTongKetMon.Name = "tabTongKetMon";
            this.tabTongKetMon.Padding = new System.Windows.Forms.Padding(3);
            this.tabTongKetMon.Size = new System.Drawing.Size(687, 350);
            this.tabTongKetMon.TabIndex = 0;
            this.tabTongKetMon.Text = "Tổng Kết Môn";
            this.tabTongKetMon.UseVisualStyleBackColor = true;
            // 
            // dgvTongKetMon
            // 
            this.dgvTongKetMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTongKetMon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvTongKetMon.Location = new System.Drawing.Point(3, 148);
            this.dgvTongKetMon.Name = "dgvTongKetMon";
            this.dgvTongKetMon.Size = new System.Drawing.Size(681, 199);
            this.dgvTongKetMon.TabIndex = 10;
            // 
            // btnLuuTongKetMon
            // 
            this.btnLuuTongKetMon.Location = new System.Drawing.Point(370, 114);
            this.btnLuuTongKetMon.Name = "btnLuuTongKetMon";
            this.btnLuuTongKetMon.Size = new System.Drawing.Size(200, 28);
            this.btnLuuTongKetMon.TabIndex = 9;
            this.btnLuuTongKetMon.Text = "Lưu tổng kết môn ";
            this.btnLuuTongKetMon.UseVisualStyleBackColor = true;
            this.btnLuuTongKetMon.Click += new System.EventHandler(this.btnLuuTongKetMon_Click);
            // 
            // btnTinhTongKetMon
            // 
            this.btnTinhTongKetMon.Location = new System.Drawing.Point(102, 114);
            this.btnTinhTongKetMon.Name = "btnTinhTongKetMon";
            this.btnTinhTongKetMon.Size = new System.Drawing.Size(200, 28);
            this.btnTinhTongKetMon.TabIndex = 8;
            this.btnTinhTongKetMon.Text = "Tính tổng kết môn";
            this.btnTinhTongKetMon.UseVisualStyleBackColor = true;
            this.btnTinhTongKetMon.Click += new System.EventHandler(this.btnTinhTongKetMon_Click);
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.FormattingEnabled = true;
            this.cboMonHoc.Location = new System.Drawing.Point(408, 64);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(121, 28);
            this.cboMonHoc.TabIndex = 7;
            // 
            // cboHocKyMon
            // 
            this.cboHocKyMon.FormattingEnabled = true;
            this.cboHocKyMon.Location = new System.Drawing.Point(408, 22);
            this.cboHocKyMon.Name = "cboHocKyMon";
            this.cboHocKyMon.Size = new System.Drawing.Size(121, 28);
            this.cboHocKyMon.TabIndex = 6;
            // 
            // cboLopMon
            // 
            this.cboLopMon.FormattingEnabled = true;
            this.cboLopMon.Location = new System.Drawing.Point(173, 67);
            this.cboLopMon.Name = "cboLopMon";
            this.cboLopMon.Size = new System.Drawing.Size(121, 28);
            this.cboLopMon.TabIndex = 5;
            this.cboLopMon.SelectedIndexChanged += new System.EventHandler(this.btnTinhTongKetMon_Click);
            // 
            // cboNamHocMon
            // 
            this.cboNamHocMon.FormattingEnabled = true;
            this.cboNamHocMon.Location = new System.Drawing.Point(173, 25);
            this.cboNamHocMon.Name = "cboNamHocMon";
            this.cboNamHocMon.Size = new System.Drawing.Size(121, 28);
            this.cboNamHocMon.TabIndex = 4;
            this.cboNamHocMon.SelectedIndexChanged += new System.EventHandler(this.cboNamHocMon_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(325, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Môn";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(325, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Học kỳ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(72, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Lớp";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Năm học";
            // 
            // tabTongKetHocKy
            // 
            this.tabTongKetHocKy.Controls.Add(this.dgvTongKetHK);
            this.tabTongKetHocKy.Controls.Add(this.btnLuuTongKetHK);
            this.tabTongKetHocKy.Controls.Add(this.btnTinhTongKetHK);
            this.tabTongKetHocKy.Controls.Add(this.cboHocKyHK);
            this.tabTongKetHocKy.Controls.Add(this.cboLopHK);
            this.tabTongKetHocKy.Controls.Add(this.cboNamHocHK);
            this.tabTongKetHocKy.Controls.Add(this.label6);
            this.tabTongKetHocKy.Controls.Add(this.label7);
            this.tabTongKetHocKy.Controls.Add(this.label8);
            this.tabTongKetHocKy.Location = new System.Drawing.Point(4, 29);
            this.tabTongKetHocKy.Name = "tabTongKetHocKy";
            this.tabTongKetHocKy.Padding = new System.Windows.Forms.Padding(3);
            this.tabTongKetHocKy.Size = new System.Drawing.Size(687, 350);
            this.tabTongKetHocKy.TabIndex = 1;
            this.tabTongKetHocKy.Text = "Tổng Kết Học Kỳ ";
            this.tabTongKetHocKy.UseVisualStyleBackColor = true;
            // 
            // dgvTongKetHK
            // 
            this.dgvTongKetHK.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTongKetHK.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvTongKetHK.Location = new System.Drawing.Point(3, 148);
            this.dgvTongKetHK.Name = "dgvTongKetHK";
            this.dgvTongKetHK.Size = new System.Drawing.Size(681, 199);
            this.dgvTongKetHK.TabIndex = 21;
            // 
            // btnLuuTongKetHK
            // 
            this.btnLuuTongKetHK.Location = new System.Drawing.Point(370, 105);
            this.btnLuuTongKetHK.Name = "btnLuuTongKetHK";
            this.btnLuuTongKetHK.Size = new System.Drawing.Size(200, 28);
            this.btnLuuTongKetHK.TabIndex = 20;
            this.btnLuuTongKetHK.Text = "Lưu tổng kết học kỳ";
            this.btnLuuTongKetHK.UseVisualStyleBackColor = true;
            this.btnLuuTongKetHK.Click += new System.EventHandler(this.btnLuuTongKetHK_Click);
            // 
            // btnTinhTongKetHK
            // 
            this.btnTinhTongKetHK.Location = new System.Drawing.Point(102, 105);
            this.btnTinhTongKetHK.Name = "btnTinhTongKetHK";
            this.btnTinhTongKetHK.Size = new System.Drawing.Size(200, 28);
            this.btnTinhTongKetHK.TabIndex = 19;
            this.btnTinhTongKetHK.Text = "Tính tổng kết học kỳ";
            this.btnTinhTongKetHK.UseVisualStyleBackColor = true;
            this.btnTinhTongKetHK.Click += new System.EventHandler(this.btnTinhTongKetHK_Click);
            // 
            // cboHocKyHK
            // 
            this.cboHocKyHK.FormattingEnabled = true;
            this.cboHocKyHK.Location = new System.Drawing.Point(408, 13);
            this.cboHocKyHK.Name = "cboHocKyHK";
            this.cboHocKyHK.Size = new System.Drawing.Size(121, 28);
            this.cboHocKyHK.TabIndex = 17;
            // 
            // cboLopHK
            // 
            this.cboLopHK.FormattingEnabled = true;
            this.cboLopHK.Location = new System.Drawing.Point(173, 58);
            this.cboLopHK.Name = "cboLopHK";
            this.cboLopHK.Size = new System.Drawing.Size(121, 28);
            this.cboLopHK.TabIndex = 16;
            // 
            // cboNamHocHK
            // 
            this.cboNamHocHK.FormattingEnabled = true;
            this.cboNamHocHK.Location = new System.Drawing.Point(173, 16);
            this.cboNamHocHK.Name = "cboNamHocHK";
            this.cboNamHocHK.Size = new System.Drawing.Size(121, 28);
            this.cboNamHocHK.TabIndex = 15;
            this.cboNamHocHK.SelectedIndexChanged += new System.EventHandler(this.cboNamHocHK_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(325, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 20);
            this.label6.TabIndex = 13;
            this.label6.Text = "Học kỳ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(72, 59);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Lớp";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(72, 19);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 20);
            this.label8.TabIndex = 11;
            this.label8.Text = "Năm học";
            // 
            // frmTongKet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 383);
            this.Controls.Add(this.tabTongKet);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmTongKet";
            this.Text = "frmTongKet";
            this.Load += new System.EventHandler(this.frmTongKet_Load);
            this.tabTongKet.ResumeLayout(false);
            this.tabTongKetMon.ResumeLayout(false);
            this.tabTongKetMon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongKetMon)).EndInit();
            this.tabTongKetHocKy.ResumeLayout(false);
            this.tabTongKetHocKy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongKetHK)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabTongKet;
        private System.Windows.Forms.TabPage tabTongKetMon;
        private System.Windows.Forms.TabPage tabTongKetHocKy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTongKetMon;
        private System.Windows.Forms.Button btnLuuTongKetMon;
        private System.Windows.Forms.Button btnTinhTongKetMon;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.ComboBox cboHocKyMon;
        private System.Windows.Forms.ComboBox cboLopMon;
        private System.Windows.Forms.ComboBox cboNamHocMon;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvTongKetHK;
        private System.Windows.Forms.Button btnLuuTongKetHK;
        private System.Windows.Forms.Button btnTinhTongKetHK;
        private System.Windows.Forms.ComboBox cboHocKyHK;
        private System.Windows.Forms.ComboBox cboLopHK;
        private System.Windows.Forms.ComboBox cboNamHocHK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}