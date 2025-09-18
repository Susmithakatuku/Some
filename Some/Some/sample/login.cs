using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions; // ✅ For email validation
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Some.sample
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void login_Load(object sender, EventArgs e)
        {
            // Form Load (if needed)
        }

        private void LoginHeadTxt_Click(object sender, EventArgs e)
        {
            // Optional: Do something when "Login" label is clicked
        }

        private void EmailTxt_Click(object sender, EventArgs e)
        {
            // Optional: Do something when "Email" label is clicked
        }

        private void EmailTxtBox_TextChanged(object sender, EventArgs e)
        {
            // Optional: Add live validation or hints
        }

        private void LoginClickBtn_Click(object sender, EventArgs e)
        {
            string email = EmailTxtBox.Text.Trim();

            // 1. Check empty
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter your email.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validate email format
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. If valid
            MessageBox.Show("Login successful!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
