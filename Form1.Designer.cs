namespace WorkoutLogGUI
{
    partial class FrmWorkoutlog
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtActivity = new TextBox();
            nudMinutes = new NumericUpDown();
            btnAdd = new Button();
            lstWorkouts = new ListBox();
            lblCount = new Label();
            lblTotal = new Label();
            lblResult = new Label();
            txtGoal = new TextBox();
            btnCheck = new Button();
            btnExit = new Button();
            label1 = new Label();
            label4 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudMinutes).BeginInit();
            SuspendLayout();
            // 
            // txtActivity
            // 
            txtActivity.Location = new Point(250, 105);
            txtActivity.Name = "txtActivity";
            txtActivity.PlaceholderText = "pl. futás";
            txtActivity.Size = new Size(322, 27);
            txtActivity.TabIndex = 0;
            // 
            // nudMinutes
            // 
            nudMinutes.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudMinutes.Location = new Point(250, 181);
            nudMinutes.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudMinutes.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudMinutes.Name = "nudMinutes";
            nudMinutes.Size = new Size(150, 27);
            nudMinutes.TabIndex = 1;
            nudMinutes.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(478, 181);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Hozzáadás";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lstWorkouts
            // 
            lstWorkouts.FormattingEnabled = true;
            lstWorkouts.Location = new Point(81, 261);
            lstWorkouts.Name = "lstWorkouts";
            lstWorkouts.Size = new Size(491, 184);
            lstWorkouts.TabIndex = 3;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.BackColor = SystemColors.GradientActiveCaption;
            lblCount.Location = new Point(81, 486);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(123, 20);
            lblCount.TabIndex = 4;
            lblCount.Text = "Edzések száma: 0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = SystemColors.GradientActiveCaption;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(448, 486);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(124, 20);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Összesen: 0 perc";
            // 
            // lblResult
            // 
            lblResult.BackColor = SystemColors.GradientActiveCaption;
            lblResult.Location = new Point(81, 682);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(500, 20);
            lblResult.TabIndex = 6;
            lblResult.Text = "Még nincs ellenőrizve.";
            // 
            // txtGoal
            // 
            txtGoal.Location = new Point(250, 580);
            txtGoal.Name = "txtGoal";
            txtGoal.Size = new Size(125, 27);
            txtGoal.TabIndex = 7;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(478, 580);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(94, 29);
            btnCheck.TabIndex = 8;
            btnCheck.Text = "Ellenőrzés";
            btnCheck.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(478, 760);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 9;
            btnExit.Text = "Kilépés";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 112);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 10;
            label1.Text = "Mozgásforma:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(81, 190);
            label4.Name = "label4";
            label4.Size = new Size(121, 20);
            label4.TabIndex = 11;
            label4.Text = "Időtartam (perc):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(81, 589);
            label2.Name = "label2";
            label2.Size = new Size(106, 20);
            label2.TabIndex = 12;
            label2.Text = "Heti cél (perc):";
            // 
            // FrmWorkoutlog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(752, 857);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(btnExit);
            Controls.Add(btnCheck);
            Controls.Add(txtGoal);
            Controls.Add(lblResult);
            Controls.Add(lblTotal);
            Controls.Add(lblCount);
            Controls.Add(lstWorkouts);
            Controls.Add(btnAdd);
            Controls.Add(nudMinutes);
            Controls.Add(txtActivity);
            Name = "FrmWorkoutlog";
            Text = "FrmWorkoutlog";
            ((System.ComponentModel.ISupportInitialize)nudMinutes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtActivity;
        private NumericUpDown nudMinutes;
        private Button btnAdd;
        private ListBox lstWorkouts;
        private Button button1;
        private ListBox listBox1;
        private Label lblCount;
        private Label lblTotal;
        private Label lblResult;
        private TextBox txtGoal;
        private Label label2;
        private Label label3;
        private TextBox textBox2;
        private Button btnCheck;
        private Button btnExit;
        private Label label1;
        private Label label4;
    }
}
