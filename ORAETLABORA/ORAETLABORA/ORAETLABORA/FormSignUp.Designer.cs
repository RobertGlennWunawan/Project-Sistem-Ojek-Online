namespace ORAETLABORA
{
    partial class FormSignUp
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
            this.buttonTutup = new System.Windows.Forms.Button();
            this.labelNopol = new System.Windows.Forms.Label();
            this.textBoxNokendaraan = new System.Windows.Forms.TextBox();
            this.checkBoxDriver = new System.Windows.Forms.CheckBox();
            this.textBoxKonfPass = new System.Windows.Forms.TextBox();
            this.labelKonfPass = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBoxAlamat = new System.Windows.Forms.TextBox();
            this.labelAlamat = new System.Windows.Forms.Label();
            this.textBoxNotlp = new System.Windows.Forms.TextBox();
            this.labelNoTelp = new System.Windows.Forms.Label();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.labelEmail = new System.Windows.Forms.Label();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.labelPass = new System.Windows.Forms.Label();
            this.labelFotoDiri = new System.Windows.Forms.Label();
            this.textBoxNama = new System.Windows.Forms.TextBox();
            this.labelNama = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.buttonRegister = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonTutup
            // 
            this.buttonTutup.BackColor = System.Drawing.Color.Lime;
            this.buttonTutup.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTutup.Location = new System.Drawing.Point(89, 589);
            this.buttonTutup.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonTutup.Name = "buttonTutup";
            this.buttonTutup.Size = new System.Drawing.Size(140, 52);
            this.buttonTutup.TabIndex = 29;
            this.buttonTutup.Text = "CANCEL";
            this.buttonTutup.UseVisualStyleBackColor = false;
            this.buttonTutup.Click += new System.EventHandler(this.buttonTutup_Click);
            // 
            // labelNopol
            // 
            this.labelNopol.AutoSize = true;
            this.labelNopol.BackColor = System.Drawing.Color.GreenYellow;
            this.labelNopol.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNopol.ForeColor = System.Drawing.Color.Navy;
            this.labelNopol.Location = new System.Drawing.Point(5, 21);
            this.labelNopol.Name = "labelNopol";
            this.labelNopol.Size = new System.Drawing.Size(177, 22);
            this.labelNopol.TabIndex = 37;
            this.labelNopol.Text = "nomor kendaraan :";
            // 
            // textBoxNokendaraan
            // 
            this.textBoxNokendaraan.Location = new System.Drawing.Point(203, 21);
            this.textBoxNokendaraan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNokendaraan.Name = "textBoxNokendaraan";
            this.textBoxNokendaraan.Size = new System.Drawing.Size(316, 22);
            this.textBoxNokendaraan.TabIndex = 34;
            // 
            // checkBoxDriver
            // 
            this.checkBoxDriver.AutoSize = true;
            this.checkBoxDriver.Location = new System.Drawing.Point(30, 17);
            this.checkBoxDriver.Name = "checkBoxDriver";
            this.checkBoxDriver.Size = new System.Drawing.Size(65, 20);
            this.checkBoxDriver.TabIndex = 40;
            this.checkBoxDriver.Text = "Driver";
            this.checkBoxDriver.UseVisualStyleBackColor = true;
            this.checkBoxDriver.CheckedChanged += new System.EventHandler(this.checkBoxDriver_CheckedChanged);
            // 
            // textBoxKonfPass
            // 
            this.textBoxKonfPass.Location = new System.Drawing.Point(263, 136);
            this.textBoxKonfPass.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxKonfPass.Name = "textBoxKonfPass";
            this.textBoxKonfPass.Size = new System.Drawing.Size(331, 22);
            this.textBoxKonfPass.TabIndex = 39;
            // 
            // labelKonfPass
            // 
            this.labelKonfPass.AutoSize = true;
            this.labelKonfPass.BackColor = System.Drawing.Color.GreenYellow;
            this.labelKonfPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelKonfPass.ForeColor = System.Drawing.Color.Navy;
            this.labelKonfPass.Location = new System.Drawing.Point(34, 134);
            this.labelKonfPass.Name = "labelKonfPass";
            this.labelKonfPass.Size = new System.Drawing.Size(209, 22);
            this.labelKonfPass.TabIndex = 38;
            this.labelKonfPass.Text = "Konfirmasi Password :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.labelNopol);
            this.groupBox1.Controls.Add(this.textBoxNokendaraan);
            this.groupBox1.Location = new System.Drawing.Point(30, 324);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(543, 61);
            this.groupBox1.TabIndex = 36;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Driver";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.GreenYellow;
            this.panel1.Controls.Add(this.checkBoxDriver);
            this.panel1.Controls.Add(this.textBoxKonfPass);
            this.panel1.Controls.Add(this.labelKonfPass);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.textBoxAlamat);
            this.panel1.Controls.Add(this.labelAlamat);
            this.panel1.Controls.Add(this.textBoxNotlp);
            this.panel1.Controls.Add(this.labelNoTelp);
            this.panel1.Controls.Add(this.textBoxEmail);
            this.panel1.Controls.Add(this.labelEmail);
            this.panel1.Controls.Add(this.textBoxPassword);
            this.panel1.Controls.Add(this.labelPass);
            this.panel1.Controls.Add(this.labelFotoDiri);
            this.panel1.Controls.Add(this.textBoxNama);
            this.panel1.Controls.Add(this.labelNama);
            this.panel1.Location = new System.Drawing.Point(89, 108);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(629, 439);
            this.panel1.TabIndex = 26;
            // 
            // textBoxAlamat
            // 
            this.textBoxAlamat.Location = new System.Drawing.Point(200, 242);
            this.textBoxAlamat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxAlamat.Name = "textBoxAlamat";
            this.textBoxAlamat.Size = new System.Drawing.Size(394, 22);
            this.textBoxAlamat.TabIndex = 33;
            // 
            // labelAlamat
            // 
            this.labelAlamat.AutoSize = true;
            this.labelAlamat.BackColor = System.Drawing.Color.GreenYellow;
            this.labelAlamat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAlamat.ForeColor = System.Drawing.Color.Navy;
            this.labelAlamat.Location = new System.Drawing.Point(32, 241);
            this.labelAlamat.Name = "labelAlamat";
            this.labelAlamat.Size = new System.Drawing.Size(83, 22);
            this.labelAlamat.TabIndex = 32;
            this.labelAlamat.Text = "Alamat :";
            // 
            // textBoxNotlp
            // 
            this.textBoxNotlp.Location = new System.Drawing.Point(201, 209);
            this.textBoxNotlp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNotlp.Name = "textBoxNotlp";
            this.textBoxNotlp.Size = new System.Drawing.Size(393, 22);
            this.textBoxNotlp.TabIndex = 27;
            // 
            // labelNoTelp
            // 
            this.labelNoTelp.AutoSize = true;
            this.labelNoTelp.BackColor = System.Drawing.Color.GreenYellow;
            this.labelNoTelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNoTelp.ForeColor = System.Drawing.Color.Navy;
            this.labelNoTelp.Location = new System.Drawing.Point(33, 207);
            this.labelNoTelp.Name = "labelNoTelp";
            this.labelNoTelp.Size = new System.Drawing.Size(66, 22);
            this.labelNoTelp.TabIndex = 26;
            this.labelNoTelp.Text = "no.tlp:";
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Location = new System.Drawing.Point(201, 174);
            this.textBoxEmail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(393, 22);
            this.textBoxEmail.TabIndex = 16;
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.BackColor = System.Drawing.Color.GreenYellow;
            this.labelEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmail.ForeColor = System.Drawing.Color.Navy;
            this.labelEmail.Location = new System.Drawing.Point(33, 174);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(71, 22);
            this.labelEmail.TabIndex = 15;
            this.labelEmail.Text = "Email :";
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Location = new System.Drawing.Point(201, 98);
            this.textBoxPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(393, 22);
            this.textBoxPassword.TabIndex = 11;
            // 
            // labelPass
            // 
            this.labelPass.AutoSize = true;
            this.labelPass.BackColor = System.Drawing.Color.GreenYellow;
            this.labelPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPass.ForeColor = System.Drawing.Color.Navy;
            this.labelPass.Location = new System.Drawing.Point(34, 98);
            this.labelPass.Name = "labelPass";
            this.labelPass.Size = new System.Drawing.Size(109, 22);
            this.labelPass.TabIndex = 9;
            this.labelPass.Text = "Password :";
            // 
            // labelFotoDiri
            // 
            this.labelFotoDiri.AutoSize = true;
            this.labelFotoDiri.BackColor = System.Drawing.Color.GreenYellow;
            this.labelFotoDiri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFotoDiri.ForeColor = System.Drawing.Color.Navy;
            this.labelFotoDiri.Location = new System.Drawing.Point(541, 26);
            this.labelFotoDiri.Name = "labelFotoDiri";
            this.labelFotoDiri.Size = new System.Drawing.Size(0, 22);
            this.labelFotoDiri.TabIndex = 8;
            // 
            // textBoxNama
            // 
            this.textBoxNama.Location = new System.Drawing.Point(201, 61);
            this.textBoxNama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNama.Name = "textBoxNama";
            this.textBoxNama.Size = new System.Drawing.Size(393, 22);
            this.textBoxNama.TabIndex = 7;
            // 
            // labelNama
            // 
            this.labelNama.AutoSize = true;
            this.labelNama.BackColor = System.Drawing.Color.GreenYellow;
            this.labelNama.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNama.ForeColor = System.Drawing.Color.Navy;
            this.labelNama.Location = new System.Drawing.Point(34, 63);
            this.labelNama.Name = "labelNama";
            this.labelNama.Size = new System.Drawing.Size(73, 22);
            this.labelNama.TabIndex = 6;
            this.labelNama.Text = "Nama :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Indigo;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(29, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(176, 36);
            this.label3.TabIndex = 7;
            this.label3.Text = "REGISTER";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.GreenYellow;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Location = new System.Drawing.Point(271, 43);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(267, 44);
            this.panel2.TabIndex = 27;
            // 
            // buttonRegister
            // 
            this.buttonRegister.BackColor = System.Drawing.Color.Lime;
            this.buttonRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRegister.Location = new System.Drawing.Point(536, 589);
            this.buttonRegister.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonRegister.Name = "buttonRegister";
            this.buttonRegister.Size = new System.Drawing.Size(147, 54);
            this.buttonRegister.TabIndex = 28;
            this.buttonRegister.Text = "REGISTER";
            this.buttonRegister.UseVisualStyleBackColor = false;
            this.buttonRegister.Click += new System.EventHandler(this.buttonRegister_Click);
            // 
            // FormSignUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Blue;
            this.ClientSize = new System.Drawing.Size(750, 686);
            this.Controls.Add(this.buttonTutup);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.buttonRegister);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormSignUp";
            this.Text = "FormSignUp";
            this.Load += new System.EventHandler(this.FormSignUp_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonTutup;
        private System.Windows.Forms.Label labelNopol;
        private System.Windows.Forms.TextBox textBoxNokendaraan;
        private System.Windows.Forms.CheckBox checkBoxDriver;
        private System.Windows.Forms.TextBox textBoxKonfPass;
        private System.Windows.Forms.Label labelKonfPass;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBoxAlamat;
        private System.Windows.Forms.Label labelAlamat;
        private System.Windows.Forms.TextBox textBoxNotlp;
        private System.Windows.Forms.Label labelNoTelp;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label labelPass;
        private System.Windows.Forms.Label labelFotoDiri;
        private System.Windows.Forms.TextBox textBoxNama;
        private System.Windows.Forms.Label labelNama;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button buttonRegister;
    }
}