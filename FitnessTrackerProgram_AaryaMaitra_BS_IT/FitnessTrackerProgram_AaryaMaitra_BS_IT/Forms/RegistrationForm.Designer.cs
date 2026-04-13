namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Forms
{
    partial class RegistrationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationForm));
            this.RUsername = new System.Windows.Forms.Label();
            this.RPassword = new System.Windows.Forms.Label();
            this.txtUsernameR = new System.Windows.Forms.TextBox();
            this.txtPasswordR = new System.Windows.Forms.TextBox();
            this.panelRF = new System.Windows.Forms.Panel();
            this.lblStatusRF = new System.Windows.Forms.Label();
            this.ConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnRegisterRF = new System.Windows.Forms.Button();
            this.ConfirmPasswordR = new System.Windows.Forms.Label();
            this.panelRF.SuspendLayout();
            this.SuspendLayout();
            // 
            // RUsername
            // 
            this.RUsername.AutoSize = true;
            this.RUsername.Font = new System.Drawing.Font("Segoe Print", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RUsername.Location = new System.Drawing.Point(126, 85);
            this.RUsername.Name = "RUsername";
            this.RUsername.Size = new System.Drawing.Size(163, 50);
            this.RUsername.TabIndex = 0;
            this.RUsername.Text = "Username";
            // 
            // RPassword
            // 
            this.RPassword.AutoSize = true;
            this.RPassword.Font = new System.Drawing.Font("Segoe Print", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RPassword.Location = new System.Drawing.Point(127, 144);
            this.RPassword.Name = "RPassword";
            this.RPassword.Size = new System.Drawing.Size(155, 50);
            this.RPassword.TabIndex = 1;
            this.RPassword.Text = "Password";
            this.RPassword.Click += new System.EventHandler(this.RPassword_Click);
            // 
            // txtUsernameR
            // 
            this.txtUsernameR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsernameR.Location = new System.Drawing.Point(350, 97);
            this.txtUsernameR.Name = "txtUsernameR";
            this.txtUsernameR.Size = new System.Drawing.Size(149, 35);
            this.txtUsernameR.TabIndex = 2;
            // 
            // txtPasswordR
            // 
            this.txtPasswordR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPasswordR.Location = new System.Drawing.Point(346, 165);
            this.txtPasswordR.Name = "txtPasswordR";
            this.txtPasswordR.Size = new System.Drawing.Size(152, 35);
            this.txtPasswordR.TabIndex = 3;
            this.txtPasswordR.UseSystemPasswordChar = true;
            // 
            // panelRF
            // 
            this.panelRF.BackColor = System.Drawing.Color.Transparent;
            this.panelRF.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panelRF.Controls.Add(this.lblStatusRF);
            this.panelRF.Controls.Add(this.ConfirmPassword);
            this.panelRF.Controls.Add(this.btnRegisterRF);
            this.panelRF.Controls.Add(this.ConfirmPasswordR);
            this.panelRF.Controls.Add(this.txtUsernameR);
            this.panelRF.Controls.Add(this.RPassword);
            this.panelRF.Controls.Add(this.txtPasswordR);
            this.panelRF.Controls.Add(this.RUsername);
            this.panelRF.Location = new System.Drawing.Point(223, 128);
            this.panelRF.Name = "panelRF";
            this.panelRF.Size = new System.Drawing.Size(700, 558);
            this.panelRF.TabIndex = 4;
            // 
            // lblStatusRF
            // 
            this.lblStatusRF.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusRF.Location = new System.Drawing.Point(63, 383);
            this.lblStatusRF.Name = "lblStatusRF";
            this.lblStatusRF.Size = new System.Drawing.Size(489, 119);
            this.lblStatusRF.TabIndex = 7;
            this.lblStatusRF.Text = "Status";
            this.lblStatusRF.Click += new System.EventHandler(this.lblStatusRF_Click);
            // 
            // ConfirmPassword
            // 
            this.ConfirmPassword.Font = new System.Drawing.Font("Segoe Print", 12F);
            this.ConfirmPassword.Location = new System.Drawing.Point(348, 223);
            this.ConfirmPassword.Name = "ConfirmPassword";
            this.ConfirmPassword.Size = new System.Drawing.Size(153, 50);
            this.ConfirmPassword.TabIndex = 5;
            this.ConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnRegisterRF
            // 
            this.btnRegisterRF.Font = new System.Drawing.Font("Segoe Print", 14F);
            this.btnRegisterRF.Location = new System.Drawing.Point(183, 306);
            this.btnRegisterRF.Name = "btnRegisterRF";
            this.btnRegisterRF.Size = new System.Drawing.Size(240, 57);
            this.btnRegisterRF.TabIndex = 6;
            this.btnRegisterRF.Text = "Register Now!";
            this.btnRegisterRF.UseVisualStyleBackColor = true;
            this.btnRegisterRF.Click += new System.EventHandler(this.RegisterRF_Click);
            // 
            // ConfirmPasswordR
            // 
            this.ConfirmPasswordR.AutoSize = true;
            this.ConfirmPasswordR.Font = new System.Drawing.Font("Segoe Print", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConfirmPasswordR.Location = new System.Drawing.Point(6, 201);
            this.ConfirmPasswordR.Name = "ConfirmPasswordR";
            this.ConfirmPasswordR.Size = new System.Drawing.Size(281, 50);
            this.ConfirmPasswordR.TabIndex = 4;
            this.ConfirmPasswordR.Text = "Confirm Password";
            // 
            // RegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1052, 698);
            this.Controls.Add(this.panelRF);
            this.Name = "RegistrationForm";
            this.Text = "RegistrationForm";
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
            this.panelRF.ResumeLayout(false);
            this.panelRF.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label RUsername;
        private System.Windows.Forms.Label RPassword;
        private System.Windows.Forms.TextBox txtUsernameR;
        private System.Windows.Forms.TextBox txtPasswordR;
        private System.Windows.Forms.Panel panelRF;
        private System.Windows.Forms.Button btnRegisterRF;
        private System.Windows.Forms.TextBox ConfirmPassword;
        private System.Windows.Forms.Label ConfirmPasswordR;
        private System.Windows.Forms.Label lblStatusRF;
    }
}