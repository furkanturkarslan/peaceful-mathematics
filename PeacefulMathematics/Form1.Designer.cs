namespace MatematikOyunu
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblSkor = new System.Windows.Forms.Label();
            this.timerSeviye = new System.Windows.Forms.Timer(this.components);
            this.btnSkorlar = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnPas = new System.Windows.Forms.Button();
            this.lblSoru = new System.Windows.Forms.Label();
            this.lblZaman = new System.Windows.Forms.Label();
            this.btnAyarlar = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.lblBlok = new System.Windows.Forms.Label();
            this.lblSoruSayac = new System.Windows.Forms.Label();
            this.pbYildiz1 = new System.Windows.Forms.PictureBox();
            this.pbYildiz2 = new System.Windows.Forms.PictureBox();
            this.pbYildiz3 = new System.Windows.Forms.PictureBox();
            this.txtCevap = new MatematikOyunu.SaydamMetinKutusu();
            ((System.ComponentModel.ISupportInitialize)(this.pbYildiz1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbYildiz2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbYildiz3)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSeviye
            // 
            this.lblSeviye.AutoSize = true;
            this.lblSeviye.BackColor = System.Drawing.Color.Transparent;
            this.lblSeviye.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSeviye.Font = new System.Drawing.Font("Cooper Black", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeviye.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblSeviye.Location = new System.Drawing.Point(392, 116);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(172, 38);
            this.lblSeviye.TabIndex = 5;
            this.lblSeviye.Text = "Seviye : 1";
            // 
            // lblSkor
            // 
            this.lblSkor.AutoSize = true;
            this.lblSkor.BackColor = System.Drawing.Color.Transparent;
            this.lblSkor.Font = new System.Drawing.Font("Evogria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSkor.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblSkor.Location = new System.Drawing.Point(394, 155);
            this.lblSkor.Name = "lblSkor";
            this.lblSkor.Size = new System.Drawing.Size(198, 25);
            this.lblSkor.TabIndex = 6;
            this.lblSkor.Text = "Dogru: 0 / Yanlis: 0";
            // 
            // timerSeviye
            // 
            this.timerSeviye.Interval = 1000;
            this.timerSeviye.Tick += new System.EventHandler(this.timerSeviye_Tick);
            // 
            // btnSkorlar
            // 
            this.btnSkorlar.BackColor = System.Drawing.Color.Transparent;
            this.btnSkorlar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSkorlar.BackgroundImage")));
            this.btnSkorlar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSkorlar.FlatAppearance.BorderSize = 0;
            this.btnSkorlar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSkorlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSkorlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSkorlar.Font = new System.Drawing.Font("Adigiana Toybox", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSkorlar.Location = new System.Drawing.Point(1191, 12);
            this.btnSkorlar.Name = "btnSkorlar";
            this.btnSkorlar.Size = new System.Drawing.Size(46, 50);
            this.btnSkorlar.TabIndex = 9;
            this.btnSkorlar.UseVisualStyleBackColor = false;
            this.btnSkorlar.Click += new System.EventHandler(this.btnSkorlar_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.Transparent;
            this.btnKapat.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnKapat.BackgroundImage")));
            this.btnKapat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnKapat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Location = new System.Drawing.Point(1191, 132);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(46, 40);
            this.btnKapat.TabIndex = 10;
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // btnPas
            // 
            this.btnPas.BackColor = System.Drawing.Color.Transparent;
            this.btnPas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPas.FlatAppearance.BorderSize = 3;
            this.btnPas.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnPas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnPas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPas.Font = new System.Drawing.Font("Bowlby One SC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPas.ForeColor = System.Drawing.Color.DarkRed;
            this.btnPas.Location = new System.Drawing.Point(670, 319);
            this.btnPas.Name = "btnPas";
            this.btnPas.Size = new System.Drawing.Size(108, 40);
            this.btnPas.TabIndex = 3;
            this.btnPas.Text = "PAS ->";
            this.btnPas.UseVisualStyleBackColor = false;
            this.btnPas.Click += new System.EventHandler(this.btnPas_Click);
            // 
            // lblSoru
            // 
            this.lblSoru.AutoSize = true;
            this.lblSoru.BackColor = System.Drawing.Color.Transparent;
            this.lblSoru.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSoru.Font = new System.Drawing.Font("Bowlby One SC", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoru.ForeColor = System.Drawing.Color.Maroon;
            this.lblSoru.Image = ((System.Drawing.Image)(resources.GetObject("lblSoru.Image")));
            this.lblSoru.Location = new System.Drawing.Point(494, 226);
            this.lblSoru.Name = "lblSoru";
            this.lblSoru.Size = new System.Drawing.Size(154, 67);
            this.lblSoru.TabIndex = 0;
            this.lblSoru.Text = "Soru";
            // 
            // lblZaman
            // 
            this.lblZaman.AutoSize = true;
            this.lblZaman.BackColor = System.Drawing.Color.SaddleBrown;
            this.lblZaman.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblZaman.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblZaman.Location = new System.Drawing.Point(552, 382);
            this.lblZaman.Name = "lblZaman";
            this.lblZaman.Size = new System.Drawing.Size(0, 32);
            this.lblZaman.TabIndex = 8;
            // 
            // btnAyarlar
            // 
            this.btnAyarlar.BackColor = System.Drawing.Color.Transparent;
            this.btnAyarlar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAyarlar.BackgroundImage")));
            this.btnAyarlar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAyarlar.FlatAppearance.BorderSize = 0;
            this.btnAyarlar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAyarlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAyarlar.ForeColor = System.Drawing.Color.Transparent;
            this.btnAyarlar.Location = new System.Drawing.Point(1191, 68);
            this.btnAyarlar.Name = "btnAyarlar";
            this.btnAyarlar.Size = new System.Drawing.Size(46, 49);
            this.btnAyarlar.TabIndex = 11;
            this.btnAyarlar.UseVisualStyleBackColor = false;
            this.btnAyarlar.Click += new System.EventHandler(this.btnAyarlar_Click);
            // 
            // lblBlok
            // 
            this.lblBlok.AutoSize = true;
            this.lblBlok.BackColor = System.Drawing.Color.Transparent;
            this.lblBlok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblBlok.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBlok.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblBlok.Location = new System.Drawing.Point(728, 116);
            this.lblBlok.Name = "lblBlok";
            this.lblBlok.Size = new System.Drawing.Size(127, 23);
            this.lblBlok.TabIndex = 13;
            this.lblBlok.Text = "Asama : 1/4";
            // 
            // lblSoruSayac
            // 
            this.lblSoruSayac.AutoSize = true;
            this.lblSoruSayac.BackColor = System.Drawing.Color.Transparent;
            this.lblSoruSayac.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSoruSayac.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoruSayac.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblSoruSayac.Image = ((System.Drawing.Image)(resources.GetObject("lblSoruSayac.Image")));
            this.lblSoruSayac.Location = new System.Drawing.Point(738, 139);
            this.lblSoruSayac.Name = "lblSoruSayac";
            this.lblSoruSayac.Size = new System.Drawing.Size(104, 23);
            this.lblSoruSayac.TabIndex = 0;
            this.lblSoruSayac.Text = "Soru: 1/5";
            // 
            // pbYildiz1
            // 
            this.pbYildiz1.BackColor = System.Drawing.Color.Transparent;
            this.pbYildiz1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbYildiz1.Location = new System.Drawing.Point(451, 2);
            this.pbYildiz1.Name = "pbYildiz1";
            this.pbYildiz1.Size = new System.Drawing.Size(92, 89);
            this.pbYildiz1.TabIndex = 14;
            this.pbYildiz1.TabStop = false;
            // 
            // pbYildiz2
            // 
            this.pbYildiz2.BackColor = System.Drawing.Color.Transparent;
            this.pbYildiz2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbYildiz2.Location = new System.Drawing.Point(568, -6);
            this.pbYildiz2.Name = "pbYildiz2";
            this.pbYildiz2.Size = new System.Drawing.Size(97, 97);
            this.pbYildiz2.TabIndex = 14;
            this.pbYildiz2.TabStop = false;
            // 
            // pbYildiz3
            // 
            this.pbYildiz3.BackColor = System.Drawing.Color.Transparent;
            this.pbYildiz3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbYildiz3.Location = new System.Drawing.Point(684, 2);
            this.pbYildiz3.Name = "pbYildiz3";
            this.pbYildiz3.Size = new System.Drawing.Size(94, 89);
            this.pbYildiz3.TabIndex = 14;
            this.pbYildiz3.TabStop = false;
            // 
            // txtCevap
            // 
            this.txtCevap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(243)))), ((int)(((byte)(225)))));
            this.txtCevap.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCevap.Font = new System.Drawing.Font("Adigiana Toybox", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtCevap.Location = new System.Drawing.Point(487, 320);
            this.txtCevap.Name = "txtCevap";
            this.txtCevap.Size = new System.Drawing.Size(164, 39);
            this.txtCevap.TabIndex = 12;
            this.txtCevap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCevap_KeyDown);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.pbYildiz3);
            this.Controls.Add(this.pbYildiz2);
            this.Controls.Add(this.pbYildiz1);
            this.Controls.Add(this.lblBlok);
            this.Controls.Add(this.txtCevap);
            this.Controls.Add(this.btnAyarlar);
            this.Controls.Add(this.lblZaman);
            this.Controls.Add(this.btnPas);
            this.Controls.Add(this.lblSoruSayac);
            this.Controls.Add(this.lblSoru);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnSkorlar);
            this.Controls.Add(this.lblSkor);
            this.Controls.Add(this.lblSeviye);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Question";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbYildiz1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbYildiz2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbYildiz3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblSkor;
        private System.Windows.Forms.Timer timerSeviye;
        private System.Windows.Forms.Button btnSkorlar;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Button btnPas;
        private System.Windows.Forms.Label lblSoru;
        private System.Windows.Forms.Label lblZaman;
        private System.Windows.Forms.Button btnAyarlar;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private SaydamMetinKutusu txtCevap;
        private System.Windows.Forms.Label lblBlok;
        private System.Windows.Forms.Label lblSoruSayac;
        private System.Windows.Forms.PictureBox pbYildiz1;
        private System.Windows.Forms.PictureBox pbYildiz2;
        private System.Windows.Forms.PictureBox pbYildiz3;
    }
}

