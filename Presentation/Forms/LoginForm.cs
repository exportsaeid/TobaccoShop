using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using TobaccoShop.Services;

namespace TobaccoShop
{
    public partial class LoginForm : Form
    {
        private readonly bool isFirstRun;
        private Image? _avatarImage;

        public LoginForm()
        {
            isFirstRun = !Shop.Instance.HasAnyUser();

            Text = "فروشگاه دخانیات کوبا";
            Size = new Size(420, isFirstRun ? 500 : 450);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Tahoma", 10);
            BackColor = Color.FromArgb(28, 18, 45);
            KeyPreview = true;

            // افکت محو شدن
            Opacity = 0;
            var fadeTimer = new Timer { Interval = 20 };
            fadeTimer.Tick += (s, e) =>
            {
                if (Opacity < 1) Opacity += 0.06;
                else fadeTimer.Stop();
            };
            fadeTimer.Start();

            InitializeComponent();

            // بارگذاری لوگو
            LoadLogo();

            ApplyFirstRunMode();
            StyleControls();

            // آواتار: پس‌زمینه شفاف، بدون Image، رسم دستی
            picAvatar.BackColor = Color.Transparent;
            picAvatar.Image = null;
            picAvatar.Paint += PicAvatar_Paint;

            Paint += LoginForm_Paint;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    BtnLoginOrSetup_Click(null, null);
            };
        }

        // ================== لوگو و آواتار دایره‌ای ==================

        private void LoadLogo()
        {
            try
            {
                string logoPath = Path.Combine(Application.StartupPath, "logo.png");

                if (File.Exists(logoPath))
                {
                    using var fs = new FileStream(logoPath, FileMode.Open, FileAccess.Read);
                    _avatarImage = Image.FromStream(fs);
                    picAvatar.Invalidate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در لود لوگو:\n" + ex.Message);
            }
        }

        private void PicAvatar_Paint(object sender, PaintEventArgs e)
        {
            if (_avatarImage == null) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int size = Math.Min(picAvatar.Width, picAvatar.Height);
            var rect = new Rectangle(0, 0, size, size);

            using var path = new GraphicsPath();
            path.AddEllipse(rect);

            // کلیپ به دایره — بیرون دایره هیچ‌چیز رسم نمی‌شه
            g.SetClip(path);

            var img = _avatarImage;
            float scale = Math.Min((float)size / img.Width, (float)size / img.Height);
            int w = (int)(img.Width * scale);
            int h = (int)(img.Height * scale);
            g.DrawImage(img, new Rectangle((size - w) / 2, (size - h) / 2, w, h));

            g.ResetClip();

            // حاشیه بنفش دور دایره
            using var pen = new Pen(Color.FromArgb(180, 120, 180), 3);
            g.DrawEllipse(pen, 1, 1, size - 3, size - 3);
        }

        // ================== استایل کنترل‌ها ==================

        private void StyleControls()
        {
            btnLogin.BackColor = Color.FromArgb(180, 120, 180);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 140, 200);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(150, 90, 150);
            btnLogin.Font = new Font("Tahoma", 12, FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;

            btnSetup.BackColor = Color.FromArgb(100, 160, 100);
            btnSetup.ForeColor = Color.White;
            btnSetup.FlatStyle = FlatStyle.Flat;
            btnSetup.FlatAppearance.BorderSize = 0;
            btnSetup.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 180, 120);
            btnSetup.Font = new Font("Tahoma", 12, FontStyle.Bold);
            btnSetup.Cursor = Cursors.Hand;

            foreach (Control c in Controls)
            {
                if (c is TextBox txt)
                {
                    txt.BackColor = Color.FromArgb(45, 35, 65);
                    txt.ForeColor = Color.White;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.Font = new Font("Tahoma", 11);
                    txt.Enter += (s, e) => txt.SelectAll();
                }
            }

            lblTitle.ForeColor = Color.White;
            lblSubtitle.ForeColor = Color.FromArgb(180, 170, 200);
            lblUser.ForeColor = Color.FromArgb(200, 190, 220);
            lblPass.ForeColor = Color.FromArgb(200, 190, 220);
            lblConfirm.ForeColor = Color.FromArgb(200, 190, 220);
            lblFullName.ForeColor = Color.FromArgb(200, 190, 220);
            lblForgot.ForeColor = Color.FromArgb(160, 140, 200);
            lblRegister.ForeColor = Color.FromArgb(160, 140, 200);
        }

        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            using var brush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(28, 18, 45),
                Color.FromArgb(40, 25, 60),
                LinearGradientMode.Vertical);

            e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        // ================== حالت اول اجرا / ورود ==================

        private void ApplyFirstRunMode()
        {
            if (isFirstRun)
            {
                Text = "تنظیم حساب مدیر - فروشگاه دخانیات کوبا";
                Height = 780;
                lblTitle.Text = "تنظیم حساب مدیر";
                lblSubtitle.Text = "اولین اجرای برنامه\nلطفاً حساب مدیر را ایجاد کنید";
                lblConfirm.Visible = true;
                txtConfirm.Visible = true;
                lblFullName.Visible = true;
                txtFullName.Visible = true;
                btnLogin.Visible = false;
                btnSetup.Visible = true;
                lblForgot.Visible = false;
                lblRegister.Visible = false;
            }
            else
            {
                Text = "ورود - فروشگاه دخانیات کوبا";
                Height = 680;
                lblTitle.Text = "خوش آمدید";
                lblSubtitle.Text = "با وارد کردن اطلاعات زیر وارد شوید";
                lblConfirm.Visible = false;
                txtConfirm.Visible = false;
                lblFullName.Visible = false;
                txtFullName.Visible = false;
                btnLogin.Visible = true;
                btnSetup.Visible = false;
                lblForgot.Visible = false;
                lblRegister.Visible = false;
            }

            txtUsername.Focus();
        }

        private void BtnLoginOrSetup_Click(object sender, EventArgs e)
        {
            if (isFirstRun)
                btnSetup.PerformClick();
            else
                btnLogin.PerformClick();
        }

        private void BtnSetup_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;
            string confirm = txtConfirm.Text;
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("تمام فیلدها الزامی هستند.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pass.Length < 4)
            {
                MessageBox.Show("رمز عبور باید حداقل ۴ کاراکتر باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pass != confirm)
            {
                MessageBox.Show("رمز عبور و تکرار آن یکسان نیستند.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Shop.Instance.CreateFirstAdmin(user, pass, fullName);

            if (Shop.Instance.Login(user, pass))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("نام کاربری و رمز عبور را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Shop.Instance.Login(user, pass))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                var errorTimer = new Timer { Interval = 30 };
                int shakeCount = 0;
                int originalLeft = Left;

                errorTimer.Tick += (s, ev) =>
                {
                    if (shakeCount < 10)
                    {
                        Left = originalLeft + (shakeCount % 2 == 0 ? -10 : 10);
                        shakeCount++;
                    }
                    else
                    {
                        Left = originalLeft;
                        errorTimer.Stop();
                        MessageBox.Show("نام کاربری یا رمز عبور اشتباه است.", "خطای ورود", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                };
                errorTimer.Start();
            }
        }

        

        
    }
}