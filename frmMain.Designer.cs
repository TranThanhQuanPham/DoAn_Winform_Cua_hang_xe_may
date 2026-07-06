namespace DOAN_CNNET
{
    partial class mainFrom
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainFrom));
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.btnTrangChu = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_laphoadon = new System.Windows.Forms.ToolStripMenuItem();
            this.kháchHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_dskhachhang = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_lichsumuahang = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_lapphieusuachua = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_hosonhanvien = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_phutung = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_xe = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_dsnhancungcap = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_DoanhThu = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.chitiethoadonTableAdapter1 = new DOAN_CNNET.QUANLYXETableAdapters.CHITIETHOADONTableAdapter();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.BackColor = System.Drawing.Color.LightBlue;
            this.menuStrip2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnTrangChu,
            this.btn_laphoadon,
            this.kháchHàngToolStripMenuItem,
            this.btn_lapphieusuachua,
            this.btn_hosonhanvien,
            this.btn_phutung,
            this.btn_xe,
            this.btn_dsnhancungcap,
            this.btn_DoanhThu});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Padding = new System.Windows.Forms.Padding(12, 3, 0, 3);
            this.menuStrip2.Size = new System.Drawing.Size(1528, 35);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.Image = ((System.Drawing.Image)(resources.GetObject("btnTrangChu.Image")));
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Size = new System.Drawing.Size(129, 29);
            this.btnTrangChu.Text = "Trang chủ";
            // 
            // btn_laphoadon
            // 
            this.btn_laphoadon.Image = ((System.Drawing.Image)(resources.GetObject("btn_laphoadon.Image")));
            this.btn_laphoadon.Name = "btn_laphoadon";
            this.btn_laphoadon.Size = new System.Drawing.Size(156, 29);
            this.btn_laphoadon.Text = "Lập hóa đơn ";
            // 
            // kháchHàngToolStripMenuItem
            // 
            this.kháchHàngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btn_dskhachhang,
            this.btn_lichsumuahang});
            this.kháchHàngToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("kháchHàngToolStripMenuItem.Image")));
            this.kháchHàngToolStripMenuItem.Name = "kháchHàngToolStripMenuItem";
            this.kháchHàngToolStripMenuItem.Size = new System.Drawing.Size(146, 29);
            this.kháchHàngToolStripMenuItem.Text = "Khách hàng";
            // 
            // btn_dskhachhang
            // 
            this.btn_dskhachhang.Image = ((System.Drawing.Image)(resources.GetObject("btn_dskhachhang.Image")));
            this.btn_dskhachhang.Name = "btn_dskhachhang";
            this.btn_dskhachhang.Size = new System.Drawing.Size(294, 30);
            this.btn_dskhachhang.Text = "Danh sách khách hàng ";
            // 
            // btn_lichsumuahang
            // 
            this.btn_lichsumuahang.Image = ((System.Drawing.Image)(resources.GetObject("btn_lichsumuahang.Image")));
            this.btn_lichsumuahang.Name = "btn_lichsumuahang";
            this.btn_lichsumuahang.Size = new System.Drawing.Size(294, 30);
            this.btn_lichsumuahang.Text = "Lịch sử mua hàng ";
            // 
            // btn_lapphieusuachua
            // 
            this.btn_lapphieusuachua.Image = ((System.Drawing.Image)(resources.GetObject("btn_lapphieusuachua.Image")));
            this.btn_lapphieusuachua.Name = "btn_lapphieusuachua";
            this.btn_lapphieusuachua.Size = new System.Drawing.Size(114, 29);
            this.btn_lapphieusuachua.Text = "Dịch vụ ";
            // 
            // btn_hosonhanvien
            // 
            this.btn_hosonhanvien.Image = ((System.Drawing.Image)(resources.GetObject("btn_hosonhanvien.Image")));
            this.btn_hosonhanvien.Name = "btn_hosonhanvien";
            this.btn_hosonhanvien.Size = new System.Drawing.Size(204, 29);
            this.btn_hosonhanvien.Text = "Quản lý nhân viên ";
            // 
            // btn_phutung
            // 
            this.btn_phutung.Image = ((System.Drawing.Image)(resources.GetObject("btn_phutung.Image")));
            this.btn_phutung.Name = "btn_phutung";
            this.btn_phutung.Size = new System.Drawing.Size(193, 29);
            this.btn_phutung.Text = "Quản lý phụ tùng";
            // 
            // btn_xe
            // 
            this.btn_xe.Image = ((System.Drawing.Image)(resources.GetObject("btn_xe.Image")));
            this.btn_xe.Name = "btn_xe";
            this.btn_xe.Size = new System.Drawing.Size(135, 29);
            this.btn_xe.Text = "Quản lý xe";
            this.btn_xe.Click += new System.EventHandler(this.toolStripMenuItem22_Click);
            // 
            // btn_dsnhancungcap
            // 
            this.btn_dsnhancungcap.Image = ((System.Drawing.Image)(resources.GetObject("btn_dsnhancungcap.Image")));
            this.btn_dsnhancungcap.Name = "btn_dsnhancungcap";
            this.btn_dsnhancungcap.Size = new System.Drawing.Size(168, 29);
            this.btn_dsnhancungcap.Text = "Nhà cung cấp ";
            // 
            // btn_DoanhThu
            // 
            this.btn_DoanhThu.Image = ((System.Drawing.Image)(resources.GetObject("btn_DoanhThu.Image")));
            this.btn_DoanhThu.Name = "btn_DoanhThu";
            this.btn_DoanhThu.Size = new System.Drawing.Size(196, 29);
            this.btn_DoanhThu.Text = "Báo cáo tài chính ";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 35);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1528, 732);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // chitiethoadonTableAdapter1
            // 
            this.chitiethoadonTableAdapter1.ClearBeforeFill = true;
            // 
            // mainFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1528, 767);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.menuStrip2);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "mainFrom";
            this.Text = "QUẢN LÝ SHOP BÁN XE GẮN MÁY ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrom_FormClosing);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem btn_laphoadon;
        private System.Windows.Forms.ToolStripMenuItem kháchHàngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem btn_dskhachhang;
        private System.Windows.Forms.ToolStripMenuItem btn_lichsumuahang;
        private System.Windows.Forms.ToolStripMenuItem btn_lapphieusuachua;
        private System.Windows.Forms.ToolStripMenuItem btn_hosonhanvien;
        private System.Windows.Forms.ToolStripMenuItem btn_xe;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem28;
        private System.Windows.Forms.ToolStripMenuItem btn_dsnhancungcap;
        private System.Windows.Forms.ToolStripMenuItem btn_DoanhThu;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private QUANLYXETableAdapters.CHITIETHOADONTableAdapter chitiethoadonTableAdapter1;
        private System.Windows.Forms.ToolStripMenuItem btnTrangChu;
        private System.Windows.Forms.ToolStripMenuItem btn_phutung;
    }
}

