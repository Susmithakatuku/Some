namespace Some.sample
{
    partial class login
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
            this.LoginHeadTxt = new System.Windows.Forms.Label();
            this.EmailTxt = new System.Windows.Forms.Label();
            this.EmailTxtBox = new System.Windows.Forms.TextBox();
            this.LoginClickBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LoginHeadTxt
            // 
            this.LoginHeadTxt.AutoSize = true;
            this.LoginHeadTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginHeadTxt.Location = new System.Drawing.Point(367, 36);
            this.LoginHeadTxt.Name = "LoginHeadTxt";
            this.LoginHeadTxt.Size = new System.Drawing.Size(75, 29);
            this.LoginHeadTxt.TabIndex = 0;
            this.LoginHeadTxt.Text = "Login";
            this.LoginHeadTxt.Click += new System.EventHandler(this.LoginHeadTxt_Click);
            // 
            // EmailTxt
            // 
            this.EmailTxt.AutoSize = true;
            this.EmailTxt.Location = new System.Drawing.Point(191, 135);
            this.EmailTxt.Name = "EmailTxt";
            this.EmailTxt.Size = new System.Drawing.Size(41, 16);
            this.EmailTxt.TabIndex = 1;
            this.EmailTxt.Text = "Email";
            this.EmailTxt.Click += new System.EventHandler(this.EmailTxt_Click);
            // 
            // EmailTxtBox
            // 
            this.EmailTxtBox.Location = new System.Drawing.Point(419, 132);
            this.EmailTxtBox.Name = "EmailTxtBox";
            this.EmailTxtBox.Size = new System.Drawing.Size(209, 22);
            this.EmailTxtBox.TabIndex = 2;
            this.EmailTxtBox.TextChanged += new System.EventHandler(this.EmailTxtBox_TextChanged);
            // 
            // LoginClickBtn
            // 
            this.LoginClickBtn.Location = new System.Drawing.Point(367, 285);
            this.LoginClickBtn.Name = "LoginClickBtn";
            this.LoginClickBtn.Size = new System.Drawing.Size(130, 52);
            this.LoginClickBtn.TabIndex = 3;
            this.LoginClickBtn.Text = "Click";
            this.LoginClickBtn.UseVisualStyleBackColor = true;
            this.LoginClickBtn.Click += new System.EventHandler(this.LoginClickBtn_Click);
            // 
            // login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LoginClickBtn);
            this.Controls.Add(this.EmailTxtBox);
            this.Controls.Add(this.EmailTxt);
            this.Controls.Add(this.LoginHeadTxt);
            this.Name = "login";
            this.Text = "login";
            this.Load += new System.EventHandler(this.login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LoginHeadTxt;
        private System.Windows.Forms.Label EmailTxt;
        private System.Windows.Forms.TextBox EmailTxtBox;
        private System.Windows.Forms.Button LoginClickBtn;
    }
}