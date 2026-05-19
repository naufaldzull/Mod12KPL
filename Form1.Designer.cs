namespace Mod12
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



        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtBilangan = new TextBox();
            txtPangkat = new TextBox();
            btnHitung = new Button();
            lblHasil = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtBilangan
            // 
            txtBilangan.Location = new Point(207, 62);
            txtBilangan.Margin = new Padding(4, 5, 4, 5);
            txtBilangan.Name = "txtBilangan";
            txtBilangan.Size = new Size(132, 27);
            txtBilangan.TabIndex = 0;
            // 
            // txtPangkat
            // 
            txtPangkat.Location = new Point(207, 123);
            txtPangkat.Margin = new Padding(4, 5, 4, 5);
            txtPangkat.Name = "txtPangkat";
            txtPangkat.Size = new Size(132, 27);
            txtPangkat.TabIndex = 1;
            // 
            // btnHitung
            // 
            btnHitung.Location = new Point(207, 185);
            btnHitung.Margin = new Padding(4, 5, 4, 5);
            btnHitung.Name = "btnHitung";
            btnHitung.Size = new Size(133, 35);
            btnHitung.TabIndex = 2;
            btnHitung.Text = "Hitung";
            btnHitung.UseVisualStyleBackColor = true;
            btnHitung.Click += btnHitung_Click;
            // 
            // lblHasil
            // 
            lblHasil.AutoSize = true;
            lblHasil.Location = new Point(207, 246);
            lblHasil.Margin = new Padding(4, 0, 4, 0);
            lblHasil.Name = "lblHasil";
            lblHasil.Size = new Size(49, 20);
            lblHasil.TabIndex = 3;
            lblHasil.Text = "Hasil: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 66);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(133, 20);
            label1.TabIndex = 4;
            label1.Text = "Bilangan Basis (a): ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 128);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(164, 20);
            label2.TabIndex = 5;
            label2.Text = "Bilangan Eksponen (b): ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(445, 325);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblHasil);
            Controls.Add(btnHitung);
            Controls.Add(txtPangkat);
            Controls.Add(txtBilangan);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Aplikasi Pangkat";
            Load += Form1_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }



        private System.Windows.Forms.TextBox txtBilangan;
        private System.Windows.Forms.TextBox txtPangkat;
        private System.Windows.Forms.Button btnHitung;
        private System.Windows.Forms.Label lblHasil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
