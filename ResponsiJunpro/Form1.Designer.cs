namespace ResponsiJunpro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            cbstatus = new ComboBox();
            label6 = new Label();
            cbproyek = new ComboBox();
            label5 = new Label();
            tbnamadev = new TextBox();
            label4 = new Label();
            lbl_KaryawanTerpilih = new Label();
            label9 = new Label();
            tbfitur = new TextBox();
            label8 = new Label();
            label7 = new Label();
            groupBox2 = new GroupBox();
            label11 = new Label();
            label10 = new Label();
            tbbug = new TextBox();
            btninsert = new Button();
            btnupdate = new Button();
            btndelete = new Button();
            dgv = new DataGridView();
            groupBox3 = new GroupBox();
            label14 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gigi", 26.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(27, 19);
            label1.Name = "label1";
            label1.Size = new Size(138, 48);
            label1.TabIndex = 0;
            label1.Text = "LogoFy";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(316, 21);
            label2.Name = "label2";
            label2.Size = new Size(97, 25);
            label2.TabIndex = 1;
            label2.Text = "HRD APP";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(218, 46);
            label3.Name = "label3";
            label3.Size = new Size(282, 21);
            label3.TabIndex = 2;
            label3.Text = "Developer Team Performance Tracker";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbstatus);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(cbproyek);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(tbnamadev);
            groupBox1.Controls.Add(label4);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox1.Location = new Point(27, 100);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(563, 140);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA DEVELOPER";
            // 
            // cbstatus
            // 
            cbstatus.FormattingEnabled = true;
            cbstatus.Location = new Point(152, 95);
            cbstatus.Name = "cbstatus";
            cbstatus.Size = new Size(192, 29);
            cbstatus.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 98);
            label6.Name = "label6";
            label6.Size = new Size(136, 21);
            label6.TabIndex = 8;
            label6.Text = "Status Kontrak    :";
            // 
            // cbproyek
            // 
            cbproyek.FormattingEnabled = true;
            cbproyek.Location = new Point(152, 60);
            cbproyek.Name = "cbproyek";
            cbproyek.Size = new Size(192, 29);
            cbproyek.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 63);
            label5.Name = "label5";
            label5.Size = new Size(138, 21);
            label5.TabIndex = 6;
            label5.Text = "Pilih Proyek          :";
            // 
            // tbnamadev
            // 
            tbnamadev.Location = new Point(152, 22);
            tbnamadev.Name = "tbnamadev";
            tbnamadev.Size = new Size(192, 29);
            tbnamadev.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 25);
            label4.Name = "label4";
            label4.Size = new Size(140, 21);
            label4.TabIndex = 0;
            label4.Text = "Nama Developer :";
            // 
            // lbl_KaryawanTerpilih
            // 
            lbl_KaryawanTerpilih.AutoSize = true;
            lbl_KaryawanTerpilih.Location = new Point(1045, 433);
            lbl_KaryawanTerpilih.Margin = new Padding(5, 0, 5, 0);
            lbl_KaryawanTerpilih.Name = "lbl_KaryawanTerpilih";
            lbl_KaryawanTerpilih.Size = new Size(20, 15);
            lbl_KaryawanTerpilih.TabIndex = 2;
            lbl_KaryawanTerpilih.Text = "\" \"";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 25);
            label9.Name = "label9";
            label9.Size = new Size(137, 21);
            label9.TabIndex = 0;
            label9.Text = "Fitur Selesai         :";
            // 
            // tbfitur
            // 
            tbfitur.Location = new Point(152, 22);
            tbfitur.Name = "tbfitur";
            tbfitur.Size = new Size(90, 29);
            tbfitur.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 63);
            label8.Name = "label8";
            label8.Size = new Size(137, 21);
            label8.TabIndex = 6;
            label8.Text = "Jumlah  Bug         :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 98);
            label7.Name = "label7";
            label7.Size = new Size(0, 21);
            label7.TabIndex = 8;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(tbbug);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(tbfitur);
            groupBox2.Controls.Add(label9);
            groupBox2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox2.Location = new Point(27, 246);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(563, 106);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA KINERJA";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(264, 60);
            label11.Name = "label11";
            label11.Size = new Size(223, 21);
            label11.TabIndex = 11;
            label11.Text = "(Jumlah bug yang ditemukan)";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(264, 25);
            label10.Name = "label10";
            label10.Size = new Size(222, 21);
            label10.TabIndex = 10;
            label10.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // tbbug
            // 
            tbbug.Location = new Point(152, 57);
            tbbug.Name = "tbbug";
            tbbug.Size = new Size(90, 29);
            tbbug.TabIndex = 9;
            // 
            // btninsert
            // 
            btninsert.Location = new Point(27, 368);
            btninsert.Name = "btninsert";
            btninsert.Size = new Size(99, 32);
            btninsert.TabIndex = 10;
            btninsert.Text = "INSERT";
            btninsert.UseVisualStyleBackColor = true;
            btninsert.Click += btn_Insert_Click;
            // 
            // btnupdate
            // 
            btnupdate.Location = new Point(258, 368);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(99, 32);
            btnupdate.TabIndex = 11;
            btnupdate.Text = "UPDATE";
            btnupdate.UseVisualStyleBackColor = true;
            btnupdate.Click += btn_Edit_Click;
            // 
            // btndelete
            // 
            btndelete.Location = new Point(491, 368);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(99, 32);
            btndelete.TabIndex = 12;
            btndelete.Text = "DELETE";
            btndelete.UseVisualStyleBackColor = true;
            btndelete.Click += btn_Delete_Click;
            // 
            // dgv
            // 
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(0, 28);
            dgv.Name = "dgv";
            dgv.RowTemplate.Height = 25;
            dgv.Size = new Size(563, 150);
            dgv.TabIndex = 13;
            dgv.CellContentClick += dgv_CellContentClick;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label14);
            groupBox3.Controls.Add(dgv);
            groupBox3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox3.Location = new Point(27, 418);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(563, 180);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "DATA KINERJA";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 98);
            label14.Name = "label14";
            label14.Size = new Size(0, 21);
            label14.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(635, 604);
            Controls.Add(groupBox3);
            Controls.Add(btndelete);
            Controls.Add(btnupdate);
            Controls.Add(btninsert);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lbl_KaryawanTerpilih);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private Label label4;
        private Label label5;
        private TextBox tbnamadev;
        private ComboBox cbproyek;
        private ComboBox cbstatus;
        private Label label6;
        private Label label9;
        private TextBox tbfitur;
        private Label label8;
        private Label lbl_KaryawanTerpilih;
        private Label label7;
        private GroupBox groupBox2;
        private Label label11;
        private Label label10;
        private TextBox tbbug;
        private Button btninsert;
        private Button btnupdate;
        private Button btndelete;
        private DataGridView dgv;
        private GroupBox groupBox3;
        private Label label14;
    }
}