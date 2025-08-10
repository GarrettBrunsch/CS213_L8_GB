// Garrett Brunsch
// Lab #8

namespace LatinTranslator
{
    partial class frmTranslator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTranslator));
            this.btnSinister = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMedium = new System.Windows.Forms.Button();
            this.btnDexter = new System.Windows.Forms.Button();
            this.lblSinisterTranslation = new System.Windows.Forms.Label();
            this.lblDexterTranslation = new System.Windows.Forms.Label();
            this.lblMediumTranslation = new System.Windows.Forms.Label();
            this.lblLatin = new System.Windows.Forms.Label();
            this.lblEnglish = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSinister
            // 
            this.btnSinister.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.btnSinister.Location = new System.Drawing.Point(100, 75);
            this.btnSinister.Name = "btnSinister";
            this.btnSinister.Size = new System.Drawing.Size(120, 50);
            this.btnSinister.TabIndex = 0;
            this.btnSinister.Text = "sinister";
            this.btnSinister.UseVisualStyleBackColor = true;
            this.btnSinister.Click += new System.EventHandler(this.btnSinister_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.Snow;
            this.btnClose.Location = new System.Drawing.Point(350, 273);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 50);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnMedium
            // 
            this.btnMedium.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.btnMedium.Location = new System.Drawing.Point(100, 195);
            this.btnMedium.Name = "btnMedium";
            this.btnMedium.Size = new System.Drawing.Size(120, 50);
            this.btnMedium.TabIndex = 5;
            this.btnMedium.Text = "medium";
            this.btnMedium.UseVisualStyleBackColor = true;
            this.btnMedium.Click += new System.EventHandler(this.btnMedium_Click);
            // 
            // btnDexter
            // 
            this.btnDexter.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.btnDexter.Location = new System.Drawing.Point(100, 135);
            this.btnDexter.Name = "btnDexter";
            this.btnDexter.Size = new System.Drawing.Size(120, 50);
            this.btnDexter.TabIndex = 6;
            this.btnDexter.Text = "dexter";
            this.btnDexter.UseVisualStyleBackColor = true;
            this.btnDexter.Click += new System.EventHandler(this.btnDexter_Click);
            // 
            // lblSinisterTranslation
            // 
            this.lblSinisterTranslation.BackColor = System.Drawing.Color.White;
            this.lblSinisterTranslation.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSinisterTranslation.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblSinisterTranslation.Location = new System.Drawing.Point(350, 75);
            this.lblSinisterTranslation.Name = "lblSinisterTranslation";
            this.lblSinisterTranslation.Size = new System.Drawing.Size(120, 50);
            this.lblSinisterTranslation.TabIndex = 7;
            this.lblSinisterTranslation.Text = "left";
            this.lblSinisterTranslation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSinisterTranslation.Visible = false;
            this.lblSinisterTranslation.Click += new System.EventHandler(this.lblSinisterTranslation_Click);
            // 
            // lblDexterTranslation
            // 
            this.lblDexterTranslation.BackColor = System.Drawing.Color.White;
            this.lblDexterTranslation.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDexterTranslation.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblDexterTranslation.Location = new System.Drawing.Point(350, 135);
            this.lblDexterTranslation.Name = "lblDexterTranslation";
            this.lblDexterTranslation.Size = new System.Drawing.Size(120, 50);
            this.lblDexterTranslation.TabIndex = 8;
            this.lblDexterTranslation.Text = "right";
            this.lblDexterTranslation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDexterTranslation.Visible = false;
            // 
            // lblMediumTranslation
            // 
            this.lblMediumTranslation.BackColor = System.Drawing.Color.White;
            this.lblMediumTranslation.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMediumTranslation.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblMediumTranslation.Location = new System.Drawing.Point(350, 195);
            this.lblMediumTranslation.Name = "lblMediumTranslation";
            this.lblMediumTranslation.Size = new System.Drawing.Size(120, 50);
            this.lblMediumTranslation.TabIndex = 9;
            this.lblMediumTranslation.Text = "center";
            this.lblMediumTranslation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMediumTranslation.Visible = false;
            this.lblMediumTranslation.Click += new System.EventHandler(this.lblMediumTranslation_Click);
            // 
            // lblLatin
            // 
            this.lblLatin.AutoSize = true;
            this.lblLatin.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Underline);
            this.lblLatin.ForeColor = System.Drawing.Color.Gold;
            this.lblLatin.Location = new System.Drawing.Point(120, 25);
            this.lblLatin.Name = "lblLatin";
            this.lblLatin.Size = new System.Drawing.Size(80, 36);
            this.lblLatin.TabIndex = 10;
            this.lblLatin.Text = "Latin";
            // 
            // lblEnglish
            // 
            this.lblEnglish.AutoSize = true;
            this.lblEnglish.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.lblEnglish.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Underline);
            this.lblEnglish.ForeColor = System.Drawing.Color.Gold;
            this.lblEnglish.Location = new System.Drawing.Point(355, 25);
            this.lblEnglish.Name = "lblEnglish";
            this.lblEnglish.Size = new System.Drawing.Size(115, 36);
            this.lblEnglish.TabIndex = 11;
            this.lblEnglish.Text = "English";
            this.lblEnglish.Click += new System.EventHandler(this.lblEnglish_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(255, 75);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(65, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(255, 135);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(65, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 13;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(255, 195);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(65, 50);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 14;
            this.pictureBox3.TabStop = false;
            // 
            // frmTranslator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.ClientSize = new System.Drawing.Size(584, 345);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblEnglish);
            this.Controls.Add(this.lblLatin);
            this.Controls.Add(this.lblMediumTranslation);
            this.Controls.Add(this.lblDexterTranslation);
            this.Controls.Add(this.lblSinisterTranslation);
            this.Controls.Add(this.btnDexter);
            this.Controls.Add(this.btnMedium);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSinister);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmTranslator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Latin Translator Created by Garrett Brunsch";
            this.Load += new System.EventHandler(this.frmTranslator_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSinister;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMedium;
        private System.Windows.Forms.Button btnDexter;
        private System.Windows.Forms.Label lblSinisterTranslation;
        private System.Windows.Forms.Label lblDexterTranslation;
        private System.Windows.Forms.Label lblMediumTranslation;
        private System.Windows.Forms.Label lblLatin;
        private System.Windows.Forms.Label lblEnglish;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}

