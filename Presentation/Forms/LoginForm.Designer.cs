namespace TobaccoShop
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            picAvatar = new System.Windows.Forms.PictureBox();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblUser = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPass = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            lblConfirm = new System.Windows.Forms.Label();
            txtConfirm = new System.Windows.Forms.TextBox();
            lblFullName = new System.Windows.Forms.Label();
            txtFullName = new System.Windows.Forms.TextBox();
            btnLogin = new System.Windows.Forms.Button();
            btnSetup = new System.Windows.Forms.Button();
            lblForgot = new System.Windows.Forms.Label();
            lblRegister = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            SuspendLayout();
            // 
            // picAvatar
            // 
            picAvatar.BackColor = System.Drawing.Color.FromArgb(28, 18, 45);
            picAvatar.Location = new System.Drawing.Point(142, 14);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new System.Drawing.Size(120, 120);
            picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(30, 145);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(340, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "خوش آمدید";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(180, 170, 200);
            lblSubtitle.Location = new System.Drawing.Point(30, 183);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(340, 38);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "با وارد کردن اطلاعات زیر وارد شوید";
            lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            lblUser.ForeColor = System.Drawing.Color.FromArgb(200, 190, 220);
            lblUser.Location = new System.Drawing.Point(50, 240);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(97, 17);
            lblUser.TabIndex = 3;
            lblUser.Text = "👤 نام کاربری";
            // 
            // txtUsername
            // 
            txtUsername.Location = new System.Drawing.Point(50, 260);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(300, 23);
            txtUsername.TabIndex = 4;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            lblPass.ForeColor = System.Drawing.Color.FromArgb(200, 190, 220);
            lblPass.Location = new System.Drawing.Point(50, 305);
            lblPass.Name = "lblPass";
            lblPass.Size = new System.Drawing.Size(83, 17);
            lblPass.TabIndex = 5;
            lblPass.Text = "🔒 رمز عبور";
            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(50, 325);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new System.Drawing.Size(300, 23);
            txtPassword.TabIndex = 6;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            lblConfirm.ForeColor = System.Drawing.Color.FromArgb(200, 190, 220);
            lblConfirm.Location = new System.Drawing.Point(280, 371);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new System.Drawing.Size(63, 17);
            lblConfirm.TabIndex = 7;
            lblConfirm.Text = "تکرار رمز";
            lblConfirm.Visible = false;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new System.Drawing.Point(50, 391);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '●';
            txtConfirm.Size = new System.Drawing.Size(300, 23);
            txtConfirm.TabIndex = 8;
            txtConfirm.Visible = false;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            lblFullName.ForeColor = System.Drawing.Color.FromArgb(200, 190, 220);
            lblFullName.Location = new System.Drawing.Point(280, 436);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new System.Drawing.Size(63, 17);
            lblFullName.TabIndex = 9;
            lblFullName.Text = "نام کامل";
            lblFullName.Visible = false;
            // 
            // txtFullName
            // 
            txtFullName.Location = new System.Drawing.Point(50, 457);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new System.Drawing.Size(300, 23);
            txtFullName.TabIndex = 10;
            txtFullName.Visible = false;
            // 
            // btnLogin
            // 
            btnLogin.Location = new System.Drawing.Point(50, 380);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(300, 45);
            btnLogin.TabIndex = 11;
            btnLogin.Text = "ورود";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;
            // 
            // btnSetup
            // 
            btnSetup.Location = new System.Drawing.Point(50, 502);
            btnSetup.Name = "btnSetup";
            btnSetup.Size = new System.Drawing.Size(300, 45);
            btnSetup.TabIndex = 12;
            btnSetup.Text = "ایجاد حساب مدیر و ورود";
            btnSetup.UseVisualStyleBackColor = false;
            btnSetup.Visible = false;
            btnSetup.Click += BtnSetup_Click;
            // 
            // lblForgot
            // 
            lblForgot.Cursor = System.Windows.Forms.Cursors.Hand;
            lblForgot.Font = new System.Drawing.Font("Tahoma", 9F);
            lblForgot.ForeColor = System.Drawing.Color.FromArgb(160, 140, 200);
            lblForgot.Location = new System.Drawing.Point(50, 436);
            lblForgot.Name = "lblForgot";
            lblForgot.Size = new System.Drawing.Size(300, 23);
            lblForgot.TabIndex = 13;
            lblForgot.Text = "فراموشی کلمه عبور";
            lblForgot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblForgot.Click += LblForgot_Click;
            // 
            // lblRegister
            // 
            lblRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            lblRegister.Font = new System.Drawing.Font("Tahoma", 9F);
            lblRegister.ForeColor = System.Drawing.Color.FromArgb(160, 140, 200);
            lblRegister.Location = new System.Drawing.Point(50, 474);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new System.Drawing.Size(300, 38);
            lblRegister.TabIndex = 14;
            lblRegister.Text = "ثبت‌نام نکرده‌اید؟\r\nثبت نام";
            lblRegister.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblRegister.Click += LblRegister_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(404, 511);
            Controls.Add(lblRegister);
            Controls.Add(lblForgot);
            Controls.Add(btnSetup);
            Controls.Add(btnLogin);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(txtPassword);
            Controls.Add(lblPass);
            Controls.Add(txtUsername);
            Controls.Add(lblUser);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(picAvatar);
            Name = "LoginForm";
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnSetup;
        private System.Windows.Forms.Label lblForgot;
        private System.Windows.Forms.Label lblRegister;
    }
}