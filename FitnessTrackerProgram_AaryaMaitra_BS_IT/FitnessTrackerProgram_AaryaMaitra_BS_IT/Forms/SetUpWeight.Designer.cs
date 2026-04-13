namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Forms
{
    partial class SetUpWeight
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SetUpWeight));
            this.label1 = new System.Windows.Forms.Label();
            this.SetUpWeightPanel = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.numCalorieGoal = new System.Windows.Forms.NumericUpDown();
            this.CG = new System.Windows.Forms.Label();
            this.Weight = new System.Windows.Forms.Label();
            this.numWeight = new System.Windows.Forms.NumericUpDown();
            this.SetUpWeightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCalorieGoal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe Print", 22F);
            this.label1.Location = new System.Drawing.Point(14, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(740, 77);
            this.label1.TabIndex = 0;
            this.label1.Text = "Weight and Calorie Goal Set up";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // SetUpWeightPanel
            // 
            this.SetUpWeightPanel.BackColor = System.Drawing.Color.Transparent;
            this.SetUpWeightPanel.Controls.Add(this.btnSave);
            this.SetUpWeightPanel.Controls.Add(this.label1);
            this.SetUpWeightPanel.Controls.Add(this.numCalorieGoal);
            this.SetUpWeightPanel.Controls.Add(this.CG);
            this.SetUpWeightPanel.Controls.Add(this.Weight);
            this.SetUpWeightPanel.Controls.Add(this.numWeight);
            this.SetUpWeightPanel.Location = new System.Drawing.Point(50, 232);
            this.SetUpWeightPanel.Name = "SetUpWeightPanel";
            this.SetUpWeightPanel.Size = new System.Drawing.Size(765, 426);
            this.SetUpWeightPanel.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe Print", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(292, 251);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(116, 64);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save Prefrences";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // numCalorieGoal
            // 
            this.numCalorieGoal.Location = new System.Drawing.Point(403, 185);
            this.numCalorieGoal.Name = "numCalorieGoal";
            this.numCalorieGoal.Size = new System.Drawing.Size(138, 26);
            this.numCalorieGoal.TabIndex = 4;
            // 
            // CG
            // 
            this.CG.AutoSize = true;
            this.CG.Font = new System.Drawing.Font("Segoe Print", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CG.Location = new System.Drawing.Point(49, 167);
            this.CG.Name = "CG";
            this.CG.Size = new System.Drawing.Size(335, 50);
            this.CG.TabIndex = 3;
            this.CG.Text = "Add your Calorie Goal";
            // 
            // Weight
            // 
            this.Weight.AutoSize = true;
            this.Weight.Font = new System.Drawing.Font("Segoe Print", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Weight.Location = new System.Drawing.Point(122, 117);
            this.Weight.Name = "Weight";
            this.Weight.Size = new System.Drawing.Size(262, 50);
            this.Weight.TabIndex = 2;
            this.Weight.Text = "Add your Weight";
            // 
            // numWeight
            // 
            this.numWeight.Location = new System.Drawing.Point(403, 135);
            this.numWeight.Name = "numWeight";
            this.numWeight.Size = new System.Drawing.Size(138, 26);
            this.numWeight.TabIndex = 1;
            // 
            // SetUpWeight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1434, 740);
            this.Controls.Add(this.SetUpWeightPanel);
            this.Name = "SetUpWeight";
            this.Text = "SetUpWeight";
            this.Load += new System.EventHandler(this.SetUpWeight_Load);
            this.SetUpWeightPanel.ResumeLayout(false);
            this.SetUpWeightPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCalorieGoal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel SetUpWeightPanel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.NumericUpDown numCalorieGoal;
        private System.Windows.Forms.Label CG;
        private System.Windows.Forms.Label Weight;
        private System.Windows.Forms.NumericUpDown numWeight;
    }
}