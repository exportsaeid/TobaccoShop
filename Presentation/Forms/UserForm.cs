using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TobaccoShop.Models;
using TobaccoShop.Services;

namespace TobaccoShop
{
    public partial class UserForm : Form
    {
        private int? _selectedId;
        private Button btnToggle = null!;
        private Button btnReset = null!;
        private Button btnDeleteUser = null!;
        private Button btnClear = null!;

        public UserForm()
        {
            InitializeComponent();
            GridStyle.FixHeaders(dgv);
            this.ShowInTaskbar = false;
            this.ShowIcon = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            AddExtraButtons();
            LoadData();
            dgv.CellClick += (s, e) => { if (e.RowIndex >= 0) LoadSelected(); };
            dgv.SelectionChanged += (s, e) => LoadSelected();
            this.Text = "مدیریت کاربران";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
        }

        private void AddExtraButtons()
        {
            btnToggle = MakeButton("فعال/غیرفعال", 180, Color.DarkOrange);
            btnReset = MakeButton("ریست رمز", 310, Color.SteelBlue);
            btnDeleteUser = MakeButton("حذف", 420, Color.Firebrick);
            btnClear = MakeButton("پاک کردن فرم", 510, Color.Gray);

            btnToggle.Click += BtnToggle_Click;
            btnReset.Click += BtnReset_Click;
            btnDeleteUser.Click += BtnDeleteUser_Click;
            btnClear.Click += (s, e) => Clear();

            Controls.AddRange(new Control[] { btnToggle, btnReset, btnDeleteUser, btnClear });
        }

        private Button MakeButton(string text, int x, Color back)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, 350),
                Size = new Size(100, 35),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private void LoadData()
        {
            dgv.Rows.Clear();
            foreach (var u in Shop.Instance.GetUsers(false).OrderBy(x => x.Username))
            {
                dgv.Rows.Add(u.Id, u.Username, u.FullName,
                    u.Role == "Admin" ? "مدیر" : "صندوق‌دار",
                    u.IsActive ? "فعال" : "غیرفعال");
            }
            Clear();
        }

        private void Clear()
        {
            _selectedId = null;
            txtUser.Clear();
            txtPass.Clear();
            txtName.Clear();
            if (cmbRole.Items.Count > 1) cmbRole.SelectedIndex = 1;
            txtUser.Enabled = true;
            btnAdd.Text = "افزودن کاربر";
        }

        private void LoadSelected()
        {
            if (dgv.SelectedRows.Count == 0) return;
            var cell = dgv.SelectedRows[0].Cells[0].Value;
            if (cell == null) return;

            _selectedId = Convert.ToInt32(cell);
            var u = Shop.Instance.GetUsers(false).FirstOrDefault(x => x.Id == _selectedId);
            if (u == null) return;

            txtUser.Text = u.Username;
            txtName.Text = u.FullName;
            cmbRole.SelectedItem = u.Role;
            txtPass.Clear();
            txtUser.Enabled = false;
            btnAdd.Text = "ذخیره تغییرات";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string fullName = txtName.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString() ?? "Cashier";
            string password = txtPass.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("نام کاربری و نام کامل الزامی است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedId == null)
            {
                // Create
                if (password.Length < 4)
                {
                    MessageBox.Show("رمز عبور حداقل ۴ کاراکتر باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (Shop.Instance.GetUsers(false).Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("این نام کاربری قبلاً وجود دارد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Shop.Instance.AddUser(new TobaccoShop.Models.User
                {
                    Username = username,
                    Password = password,
                    FullName = fullName,
                    Role = role,
                    IsActive = true
                });
                MessageBox.Show("کاربر اضافه شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Update
                var user = Shop.Instance.GetUsers(false).First(x => x.Id == _selectedId.Value);
                user.FullName = fullName;
                user.Role = role;
                if (!string.IsNullOrWhiteSpace(password))
                {
                    if (password.Length < 4)
                    {
                        MessageBox.Show("رمز جدید حداقل ۴ کاراکتر باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    user.Password = password;
                }
                Shop.Instance.UpdateUser(user);
                MessageBox.Show("تغییرات ذخیره شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            LoadData();
        }

        private void BtnToggle_Click(object? sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("یک کاربر انتخاب کنید.");
                return;
            }

            var user = Shop.Instance.GetUsers(false).First(x => x.Id == _selectedId.Value);
            if (user.Role == "Admin" && user.IsActive &&
                Shop.Instance.GetUsers(false).Count(x => x.Role == "Admin" && x.IsActive) <= 1)
            {
                MessageBox.Show("حداقل یک مدیر فعال باید باقی بماند.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            user.IsActive = !user.IsActive;
            Shop.Instance.UpdateUser(user);
            LoadData();
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("یک کاربر انتخاب کنید.");
                return;
            }

            string? newPass = ShowPasswordDialog();
            if (string.IsNullOrWhiteSpace(newPass)) return;
            if (newPass.Length < 4)
            {
                MessageBox.Show("رمز باید حداقل ۴ کاراکتر باشد.");
                return;
            }

            Shop.Instance.ChangePassword(_selectedId.Value, newPass);
            MessageBox.Show("رمز عبور تغییر کرد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDeleteUser_Click(object? sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("یک کاربر انتخاب کنید.");
                return;
            }

            var user = Shop.Instance.GetUsers(false).First(x => x.Id == _selectedId.Value);
            if (user.Role == "Admin" && Shop.Instance.GetUsers(false).Count(x => x.Role == "Admin") <= 1)
            {
                MessageBox.Show("نمی‌توان آخرین مدیر را حذف کرد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                    $"آیا از حذف (غیرفعال کردن) کاربر «{user.Username}» مطمئن هستید؟\n\nاین کاربر دیگر نمی‌تواند وارد شود.",
                    "تأیید حذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            user.IsActive = false;
            Shop.Instance.UpdateUser(user);
            LoadData();
        }

        private string? ShowPasswordDialog()
        {
            using var f = new Form
            {
                Text = "رمز جدید",
                Size = new Size(320, 140),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                ShowIcon = false,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            };

            var txt = new TextBox { Location = new Point(20, 20), Width = 260, PasswordChar = '●' };
            var ok = new Button { Text = "تأیید", Location = new Point(120, 60), DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "انصراف", Location = new Point(200, 60), DialogResult = DialogResult.Cancel };

            f.Controls.AddRange(new Control[] { txt, ok, cancel });
            f.AcceptButton = ok;
            f.CancelButton = cancel;

            return f.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }
    }
}
