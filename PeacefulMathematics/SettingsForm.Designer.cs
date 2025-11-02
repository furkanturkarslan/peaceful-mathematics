namespace MatematikOyunu
{
    partial class SettingsForm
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
            this.btnUygula = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkBlm = new System.Windows.Forms.CheckBox();
            this.chkCrp = new System.Windows.Forms.CheckBox();
            this.chkCkr = new System.Windows.Forms.CheckBox();
            this.chkTpl = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnUygula
            // 
            this.btnUygula.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(209)))));
            this.btnUygula.FlatAppearance.BorderSize = 2;
            this.btnUygula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUygula.Font = new System.Drawing.Font("Cooper Black", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUygula.ForeColor = System.Drawing.Color.SaddleBrown;
            this.btnUygula.Location = new System.Drawing.Point(270, 106);
            this.btnUygula.Name = "btnUygula";
            this.btnUygula.Size = new System.Drawing.Size(82, 37);
            this.btnUygula.TabIndex = 2;
            this.btnUygula.Text = "Kaydet";
            this.btnUygula.UseVisualStyleBackColor = false;
            this.btnUygula.Click += new System.EventHandler(this.btnApplyChanges_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(209)))));
            this.btnKapat.FlatAppearance.BorderSize = 2;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Cooper Black", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKapat.ForeColor = System.Drawing.Color.SaddleBrown;
            this.btnKapat.Location = new System.Drawing.Point(12, 108);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(82, 37);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "Geri Dön ";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(209)))));
            this.groupBox1.Controls.Add(this.chkBlm);
            this.groupBox1.Controls.Add(this.chkCrp);
            this.groupBox1.Controls.Add(this.chkCkr);
            this.groupBox1.Controls.Add(this.chkTpl);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Cooper Black", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(339, 90);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hangi Islemler Olsun?";
            // 
            // chkBlm
            // 
            this.chkBlm.AutoSize = true;
            this.chkBlm.Location = new System.Drawing.Point(198, 61);
            this.chkBlm.Name = "chkBlm";
            this.chkBlm.Size = new System.Drawing.Size(84, 24);
            this.chkBlm.TabIndex = 3;
            this.chkBlm.Text = "Bölme";
            this.chkBlm.UseVisualStyleBackColor = true;
            // 
            // chkCrp
            // 
            this.chkCrp.AutoSize = true;
            this.chkCrp.Location = new System.Drawing.Point(198, 31);
            this.chkCrp.Name = "chkCrp";
            this.chkCrp.Size = new System.Drawing.Size(99, 24);
            this.chkCrp.TabIndex = 2;
            this.chkCrp.Text = "Çarpma";
            this.chkCrp.UseVisualStyleBackColor = true;
            // 
            // chkCkr
            // 
            this.chkCkr.AutoSize = true;
            this.chkCkr.Location = new System.Drawing.Point(18, 57);
            this.chkCkr.Name = "chkCkr";
            this.chkCkr.Size = new System.Drawing.Size(114, 24);
            this.chkCkr.TabIndex = 1;
            this.chkCkr.Text = "Çıkartma";
            this.chkCkr.UseVisualStyleBackColor = true;
            // 
            // chkTpl
            // 
            this.chkTpl.AutoSize = true;
            this.chkTpl.Location = new System.Drawing.Point(18, 31);
            this.chkTpl.Name = "chkTpl";
            this.chkTpl.Size = new System.Drawing.Size(106, 24);
            this.chkTpl.TabIndex = 0;
            this.chkTpl.Text = "Toplama";
            this.chkTpl.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SaddleBrown;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(364, 153);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnUygula);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AyarlarForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnUygula;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkBlm;
        private System.Windows.Forms.CheckBox chkCrp;
        private System.Windows.Forms.CheckBox chkCkr;
        private System.Windows.Forms.CheckBox chkTpl;
    }
}