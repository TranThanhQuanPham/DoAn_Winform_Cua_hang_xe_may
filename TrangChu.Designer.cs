namespace DOAN_CNNET
{
    partial class TrangChu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrangChu));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnThongTin = new System.Windows.Forms.PictureBox();
            this.btndsKH = new System.Windows.Forms.Button();
            this.btndsNV = new System.Windows.Forms.Button();
            this.lblChucVu = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btn_PhunTung1 = new System.Windows.Forms.Button();
            this.btn_dsXe = new System.Windows.Forms.Button();
            this.btn_dsNCC = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_TimKiem = new System.Windows.Forms.TextBox();
            this.btn_TimKiem = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.chitiethoadonTableAdapter1 = new DOAN_CNNET.QUANLYXETableAdapters.CHITIETHOADONTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnThongTin)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SkyBlue;
            this.panel1.Controls.Add(this.btnThongTin);
            this.panel1.Controls.Add(this.btndsKH);
            this.panel1.Controls.Add(this.btndsNV);
            this.panel1.Controls.Add(this.lblChucVu);
            this.panel1.Controls.Add(this.lblHoTen);
            this.panel1.Controls.Add(this.btnDangXuat);
            this.panel1.Controls.Add(this.btn_PhunTung1);
            this.panel1.Controls.Add(this.btn_dsXe);
            this.panel1.Controls.Add(this.btn_dsNCC);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(367, 767);
            this.panel1.TabIndex = 2;
            // 
            // btnThongTin
            // 
            this.btnThongTin.Image = ((System.Drawing.Image)(resources.GetObject("btnThongTin.Image")));
            this.btnThongTin.Location = new System.Drawing.Point(3, 544);
            this.btnThongTin.Name = "btnThongTin";
            this.btnThongTin.Size = new System.Drawing.Size(126, 83);
            this.btnThongTin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnThongTin.TabIndex = 13;
            this.btnThongTin.TabStop = false;
            // 
            // btndsKH
            // 
            this.btndsKH.BackColor = System.Drawing.Color.Transparent;
            this.btndsKH.Image = ((System.Drawing.Image)(resources.GetObject("btndsKH.Image")));
            this.btndsKH.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btndsKH.Location = new System.Drawing.Point(19, 248);
            this.btndsKH.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btndsKH.Name = "btndsKH";
            this.btndsKH.Size = new System.Drawing.Size(328, 66);
            this.btndsKH.TabIndex = 12;
            this.btndsKH.Text = "Danh sách khách hàng";
            this.btndsKH.UseVisualStyleBackColor = false;
            // 
            // btndsNV
            // 
            this.btndsNV.BackColor = System.Drawing.Color.Transparent;
            this.btndsNV.Image = ((System.Drawing.Image)(resources.GetObject("btndsNV.Image")));
            this.btndsNV.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btndsNV.Location = new System.Drawing.Point(19, 324);
            this.btndsNV.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btndsNV.Name = "btndsNV";
            this.btndsNV.Size = new System.Drawing.Size(328, 66);
            this.btndsNV.TabIndex = 11;
            this.btndsNV.Text = "Danh sách nhân viên";
            this.btndsNV.UseVisualStyleBackColor = false;
            // 
            // lblChucVu
            // 
            this.lblChucVu.AutoSize = true;
            this.lblChucVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChucVu.Location = new System.Drawing.Point(129, 590);
            this.lblChucVu.Name = "lblChucVu";
            this.lblChucVu.Size = new System.Drawing.Size(0, 31);
            this.lblChucVu.TabIndex = 10;
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoTen.Location = new System.Drawing.Point(129, 549);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(0, 31);
            this.lblHoTen.TabIndex = 9;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.RosyBrown;
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDangXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.Image = ((System.Drawing.Image)(resources.GetObject("btnDangXuat.Image")));
            this.btnDangXuat.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDangXuat.Location = new System.Drawing.Point(0, 675);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(367, 92);
            this.btnDangXuat.TabIndex = 8;
            this.btnDangXuat.Text = "     ĐĂNG XUẤT";
            this.btnDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.UseVisualStyleBackColor = false;
            // 
            // btn_PhunTung1
            // 
            this.btn_PhunTung1.BackColor = System.Drawing.Color.Transparent;
            this.btn_PhunTung1.Image = ((System.Drawing.Image)(resources.GetObject("btn_PhunTung1.Image")));
            this.btn_PhunTung1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_PhunTung1.Location = new System.Drawing.Point(18, 172);
            this.btn_PhunTung1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_PhunTung1.Name = "btn_PhunTung1";
            this.btn_PhunTung1.Size = new System.Drawing.Size(328, 66);
            this.btn_PhunTung1.TabIndex = 2;
            this.btn_PhunTung1.Text = "Phụ tùng";
            this.btn_PhunTung1.UseVisualStyleBackColor = false;
            // 
            // btn_dsXe
            // 
            this.btn_dsXe.BackColor = System.Drawing.Color.Transparent;
            this.btn_dsXe.Image = ((System.Drawing.Image)(resources.GetObject("btn_dsXe.Image")));
            this.btn_dsXe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_dsXe.Location = new System.Drawing.Point(19, 96);
            this.btn_dsXe.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_dsXe.Name = "btn_dsXe";
            this.btn_dsXe.Size = new System.Drawing.Size(328, 66);
            this.btn_dsXe.TabIndex = 1;
            this.btn_dsXe.Text = "Danh sách xe";
            this.btn_dsXe.UseVisualStyleBackColor = false;
            // 
            // btn_dsNCC
            // 
            this.btn_dsNCC.BackColor = System.Drawing.Color.Transparent;
            this.btn_dsNCC.Image = ((System.Drawing.Image)(resources.GetObject("btn_dsNCC.Image")));
            this.btn_dsNCC.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_dsNCC.Location = new System.Drawing.Point(18, 20);
            this.btn_dsNCC.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_dsNCC.Name = "btn_dsNCC";
            this.btn_dsNCC.Size = new System.Drawing.Size(328, 66);
            this.btn_dsNCC.TabIndex = 0;
            this.btn_dsNCC.Text = "Danh sách nhà cung cấp ";
            this.btn_dsNCC.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txt_TimKiem, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_TimKiem, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(367, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 47F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 634F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1079, 767);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 50);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tìm kiếm ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_TimKiem
            // 
            this.txt_TimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_TimKiem.Location = new System.Drawing.Point(169, 5);
            this.txt_TimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_TimKiem.Name = "txt_TimKiem";
            this.txt_TimKiem.Size = new System.Drawing.Size(449, 30);
            this.txt_TimKiem.TabIndex = 1;
            // 
            // btn_TimKiem
            // 
            this.btn_TimKiem.Image = ((System.Drawing.Image)(resources.GetObject("btn_TimKiem.Image")));
            this.btn_TimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TimKiem.Location = new System.Drawing.Point(626, 5);
            this.btn_TimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_TimKiem.Name = "btn_TimKiem";
            this.btn_TimKiem.Size = new System.Drawing.Size(147, 36);
            this.btn_TimKiem.TabIndex = 2;
            this.btn_TimKiem.Text = "Tìm Kiếm ";
            this.btn_TimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_TimKiem.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel1.SetColumnSpan(this.dataGridView1, 3);
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(4, 55);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.tableLayoutPanel1.SetRowSpan(this.dataGridView1, 2);
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1071, 707);
            this.dataGridView1.TabIndex = 3;
            // 
            // chitiethoadonTableAdapter1
            // 
            this.chitiethoadonTableAdapter1.ClearBeforeFill = true;
            // 
            // TrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1446, 767);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "TrangChu";
            this.Text = "QUẢN LÝ SHOP BÁN XE GẮN MÁY ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TrangChu_FormClosing);
            this.Load += new System.EventHandler(this.TrangChu_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnThongTin)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btn_PhunTung1;
        private System.Windows.Forms.Button btn_dsXe;
        private System.Windows.Forms.Button btn_dsNCC;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_TimKiem;
        private System.Windows.Forms.Button btn_TimKiem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblChucVu;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Button btndsKH;
        private System.Windows.Forms.Button btndsNV;
        private System.Windows.Forms.PictureBox btnThongTin;
        private QUANLYXETableAdapters.CHITIETHOADONTableAdapter chitiethoadonTableAdapter1;
    }
}

 