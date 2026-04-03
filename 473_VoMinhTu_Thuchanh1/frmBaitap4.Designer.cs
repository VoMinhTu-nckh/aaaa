namespace _473_VoMinhTu_Thuchanh1
{
    partial class frmBaitap4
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtThamSoA = new System.Windows.Forms.TextBox();
            this.txtThamSoB = new System.Windows.Forms.TextBox();
            this.btnTinhNghiem = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNghiem = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(163, 119);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tham số a";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(163, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tham số b";
            // 
            // txtThamSoA
            // 
            this.txtThamSoA.Location = new System.Drawing.Point(226, 116);
            this.txtThamSoA.Name = "txtThamSoA";
            this.txtThamSoA.Size = new System.Drawing.Size(182, 20);
            this.txtThamSoA.TabIndex = 2;
            // 
            // txtThamSoB
            // 
            this.txtThamSoB.Location = new System.Drawing.Point(226, 162);
            this.txtThamSoB.Name = "txtThamSoB";
            this.txtThamSoB.Size = new System.Drawing.Size(182, 20);
            this.txtThamSoB.TabIndex = 3;
            // 
            // btnTinhNghiem
            // 
            this.btnTinhNghiem.Location = new System.Drawing.Point(166, 199);
            this.btnTinhNghiem.Name = "btnTinhNghiem";
            this.btnTinhNghiem.Size = new System.Drawing.Size(242, 23);
            this.btnTinhNghiem.TabIndex = 4;
            this.btnTinhNghiem.Text = "Tính nghiệm";
            this.btnTinhNghiem.UseVisualStyleBackColor = true;
            this.btnTinhNghiem.Click += new System.EventHandler(this.btnTinhNghiem_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(163, 245);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Ngiệm";
            // 
            // txtNghiem
            // 
            this.txtNghiem.Location = new System.Drawing.Point(226, 238);
            this.txtNghiem.Name = "txtNghiem";
            this.txtNghiem.Size = new System.Drawing.Size(182, 20);
            this.txtNghiem.TabIndex = 6;
            // 
            // frmBaitap4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtNghiem);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnTinhNghiem);
            this.Controls.Add(this.txtThamSoB);
            this.Controls.Add(this.txtThamSoA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmBaitap4";
            this.Text = "frmBaitap4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtThamSoA;
        private System.Windows.Forms.TextBox txtThamSoB;
        private System.Windows.Forms.Button btnTinhNghiem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNghiem;
    }
}