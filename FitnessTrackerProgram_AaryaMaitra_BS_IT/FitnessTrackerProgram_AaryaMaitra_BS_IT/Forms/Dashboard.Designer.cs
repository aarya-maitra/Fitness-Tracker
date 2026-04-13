namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Forms
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.panelDashboard = new System.Windows.Forms.Panel();
            this.lstActivities = new System.Windows.Forms.ListBox();
            this.lblProgessToday = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAddActivity = new System.Windows.Forms.Button();
            this.numMetric1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.lblMetric3 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblMetric2 = new System.Windows.Forms.Label();
            this.numMetric3 = new System.Windows.Forms.NumericUpDown();
            this.numMetric2 = new System.Windows.Forms.NumericUpDown();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblMetric1 = new System.Windows.Forms.Label();
            this.welcome = new System.Windows.Forms.Label();
            this.title = new System.Windows.Forms.Label();
            this.panelDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMetric1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMetric3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMetric2)).BeginInit();
            this.SuspendLayout();
            // 
            // panelDashboard
            // 
            this.panelDashboard.BackColor = System.Drawing.Color.Transparent;
            this.panelDashboard.Controls.Add(this.lstActivities);
            this.panelDashboard.Controls.Add(this.lblProgessToday);
            this.panelDashboard.Controls.Add(this.lblStatus);
            this.panelDashboard.Controls.Add(this.btnLogout);
            this.panelDashboard.Controls.Add(this.btnAddActivity);
            this.panelDashboard.Controls.Add(this.numMetric1);
            this.panelDashboard.Controls.Add(this.label1);
            this.panelDashboard.Controls.Add(this.lblMetric3);
            this.panelDashboard.Controls.Add(this.label3);
            this.panelDashboard.Controls.Add(this.lblMetric2);
            this.panelDashboard.Controls.Add(this.numMetric3);
            this.panelDashboard.Controls.Add(this.numMetric2);
            this.panelDashboard.Controls.Add(this.comboBox1);
            this.panelDashboard.Controls.Add(this.lblMetric1);
            this.panelDashboard.Controls.Add(this.welcome);
            this.panelDashboard.Controls.Add(this.title);
            this.panelDashboard.Location = new System.Drawing.Point(12, 12);
            this.panelDashboard.Name = "panelDashboard";
            this.panelDashboard.Size = new System.Drawing.Size(1110, 676);
            this.panelDashboard.TabIndex = 0;
            // 
            // lstActivities
            // 
            this.lstActivities.FormattingEnabled = true;
            this.lstActivities.ItemHeight = 20;
            this.lstActivities.Location = new System.Drawing.Point(45, 554);
            this.lstActivities.Name = "lstActivities";
            this.lstActivities.Size = new System.Drawing.Size(235, 84);
            this.lstActivities.TabIndex = 16;
            this.lstActivities.SelectedIndexChanged += new System.EventHandler(this.lstActivities_SelectedIndexChanged);
            // 
            // lblProgessToday
            // 
            this.lblProgessToday.AutoSize = true;
            this.lblProgessToday.Font = new System.Drawing.Font("Segoe Print", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgessToday.Location = new System.Drawing.Point(397, 478);
            this.lblProgessToday.Name = "lblProgessToday";
            this.lblProgessToday.Size = new System.Drawing.Size(105, 50);
            this.lblProgessToday.TabIndex = 15;
            this.lblProgessToday.Text = "label2";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe Print", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(99, 413);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(111, 50);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.Text = "Status";
            // 
            // btnLogout
            // 
            this.btnLogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogout.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(782, 606);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(159, 67);
            this.btnLogout.TabIndex = 13;
            this.btnLogout.Text = "LogOut";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnAddActivity
            // 
            this.btnAddActivity.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddActivity.Location = new System.Drawing.Point(710, 182);
            this.btnAddActivity.Name = "btnAddActivity";
            this.btnAddActivity.Size = new System.Drawing.Size(197, 91);
            this.btnAddActivity.TabIndex = 11;
            this.btnAddActivity.Text = "Add Activity";
            this.btnAddActivity.UseVisualStyleBackColor = true;
            this.btnAddActivity.Click += new System.EventHandler(this.btnAddActivity_Click);
            // 
            // numMetric1
            // 
            this.numMetric1.Location = new System.Drawing.Point(536, 285);
            this.numMetric1.Name = "numMetric1";
            this.numMetric1.Size = new System.Drawing.Size(120, 26);
            this.numMetric1.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe Print", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(260, 170);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 43);
            this.label1.TabIndex = 9;
            this.label1.Text = "Select Activity";
            // 
            // lblMetric3
            // 
            this.lblMetric3.AutoSize = true;
            this.lblMetric3.Font = new System.Drawing.Font("Segoe Print", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetric3.Location = new System.Drawing.Point(103, 358);
            this.lblMetric3.Name = "lblMetric3";
            this.lblMetric3.Size = new System.Drawing.Size(214, 43);
            this.lblMetric3.TabIndex = 8;
            this.lblMetric3.Text = "Distance (km) : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(423, 295);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 20);
            this.label3.TabIndex = 7;
            // 
            // lblMetric2
            // 
            this.lblMetric2.AutoSize = true;
            this.lblMetric2.Font = new System.Drawing.Font("Segoe Print", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetric2.Location = new System.Drawing.Point(107, 315);
            this.lblMetric2.Name = "lblMetric2";
            this.lblMetric2.Size = new System.Drawing.Size(214, 43);
            this.lblMetric2.TabIndex = 6;
            this.lblMetric2.Text = "Distance (km) : ";
            // 
            // numMetric3
            // 
            this.numMetric3.Location = new System.Drawing.Point(537, 375);
            this.numMetric3.Name = "numMetric3";
            this.numMetric3.Size = new System.Drawing.Size(120, 26);
            this.numMetric3.TabIndex = 5;
            // 
            // numMetric2
            // 
            this.numMetric2.Location = new System.Drawing.Point(537, 333);
            this.numMetric2.Name = "numMetric2";
            this.numMetric2.Size = new System.Drawing.Size(120, 26);
            this.numMetric2.TabIndex = 4;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(536, 182);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 28);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // lblMetric1
            // 
            this.lblMetric1.AutoSize = true;
            this.lblMetric1.Font = new System.Drawing.Font("Segoe Print", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetric1.Location = new System.Drawing.Point(111, 268);
            this.lblMetric1.Name = "lblMetric1";
            this.lblMetric1.Size = new System.Drawing.Size(240, 43);
            this.lblMetric1.TabIndex = 2;
            this.lblMetric1.Text = "Duration (mins) : ";
            // 
            // welcome
            // 
            this.welcome.AutoSize = true;
            this.welcome.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcome.Location = new System.Drawing.Point(69, 113);
            this.welcome.Name = "welcome";
            this.welcome.Size = new System.Drawing.Size(90, 42);
            this.welcome.TabIndex = 1;
            this.welcome.Text = "label1";
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Segoe Print", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.Location = new System.Drawing.Point(7, 16);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(929, 79);
            this.title.TabIndex = 0;
            this.title.Text = "YOUR FITNESS TRACKER DASHBOARD";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1383, 700);
            this.Controls.Add(this.panelDashboard);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.panelDashboard.ResumeLayout(false);
            this.panelDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMetric1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMetric3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMetric2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDashboard;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label welcome;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblMetric1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblMetric2;
        private System.Windows.Forms.NumericUpDown numMetric3;
        private System.Windows.Forms.NumericUpDown numMetric2;
        private System.Windows.Forms.NumericUpDown numMetric1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMetric3;
        private System.Windows.Forms.Button btnAddActivity;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblProgessToday;
        private System.Windows.Forms.ListBox lstActivities;
    }
}