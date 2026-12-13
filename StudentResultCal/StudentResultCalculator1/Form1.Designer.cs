namespace StudentResultCalculator1
{
    partial class Form1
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
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblAverageTitle = new System.Windows.Forms.Label();
            this.lblGradeTitle = new System.Windows.Forms.Label();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.lblGrade = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtNetworking = new System.Windows.Forms.TextBox();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.txtProgramming = new System.Windows.Forms.TextBox();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblNetworking = new System.Windows.Forms.Label();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.lblProgramming = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.pnlResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Location = new System.Drawing.Point(35, 12);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(95, 20);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "Total Marks:";
            // 
            // lblAverageTitle
            // 
            this.lblAverageTitle.AutoSize = true;
            this.lblAverageTitle.Location = new System.Drawing.Point(35, 36);
            this.lblAverageTitle.Name = "lblAverageTitle";
            this.lblAverageTitle.Size = new System.Drawing.Size(72, 20);
            this.lblAverageTitle.TabIndex = 1;
            this.lblAverageTitle.Text = "Average:";
            // 
            // lblGradeTitle
            // 
            this.lblGradeTitle.AutoSize = true;
            this.lblGradeTitle.Location = new System.Drawing.Point(35, 60);
            this.lblGradeTitle.Name = "lblGradeTitle";
            this.lblGradeTitle.Size = new System.Drawing.Size(58, 20);
            this.lblGradeTitle.TabIndex = 2;
            this.lblGradeTitle.Text = "Grade:";
            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Location = new System.Drawing.Point(35, 84);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(110, 20);
            this.lblStatusTitle.TabIndex = 3;
            this.lblStatusTitle.Text = "Result Status:";
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.White;
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Location = new System.Drawing.Point(300, 8);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(260, 20);
            this.lblTotal.TabIndex = 4;
            // 
            // lblAverage
            // 
            this.lblAverage.BackColor = System.Drawing.Color.White;
            this.lblAverage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAverage.Location = new System.Drawing.Point(300, 32);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(260, 20);
            this.lblAverage.TabIndex = 5;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.White;
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Location = new System.Drawing.Point(300, 80);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(260, 20);
            this.lblStatus.TabIndex = 7;
            // 
            // pnlResults
            // 
            this.pnlResults.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(244)))), ((int)(((byte)(234)))));
            this.pnlResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResults.Controls.Add(this.lblTotalTitle);
            this.pnlResults.Controls.Add(this.lblAverageTitle);
            this.pnlResults.Controls.Add(this.lblGradeTitle);
            this.pnlResults.Controls.Add(this.lblStatusTitle);
            this.pnlResults.Controls.Add(this.lblTotal);
            this.pnlResults.Controls.Add(this.lblAverage);
            this.pnlResults.Controls.Add(this.lblGrade);
            this.pnlResults.Controls.Add(this.lblStatus);
            this.pnlResults.Location = new System.Drawing.Point(67, 434);
            this.pnlResults.Name = "pnlResults";
            this.pnlResults.Size = new System.Drawing.Size(840, 110);
            this.pnlResults.TabIndex = 11;
            // 
            // lblGrade
            // 
            this.lblGrade.BackColor = System.Drawing.Color.White;
            this.lblGrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrade.Location = new System.Drawing.Point(300, 56);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(260, 20);
            this.lblGrade.TabIndex = 6;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(248)))));
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.Location = new System.Drawing.Point(449, 349);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(300, 58);
            this.btnCalculate.TabIndex = 12;
            this.btnCalculate.Text = "Calculate Result";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtNetworking
            // 
            this.txtNetworking.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.txtNetworking.Location = new System.Drawing.Point(369, 296);
            this.txtNetworking.Name = "txtNetworking";
            this.txtNetworking.Size = new System.Drawing.Size(520, 32);
            this.txtNetworking.TabIndex = 13;
            // 
            // txtDatabase
            // 
            this.txtDatabase.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.txtDatabase.Location = new System.Drawing.Point(369, 224);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(520, 32);
            this.txtDatabase.TabIndex = 14;
            // 
            // txtProgramming
            // 
            this.txtProgramming.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.txtProgramming.Location = new System.Drawing.Point(369, 152);
            this.txtProgramming.Name = "txtProgramming";
            this.txtProgramming.Size = new System.Drawing.Size(520, 32);
            this.txtProgramming.TabIndex = 15;
            // 
            // txtStudentName
            // 
            this.txtStudentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.txtStudentName.Location = new System.Drawing.Point(369, 80);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(520, 32);
            this.txtStudentName.TabIndex = 16;
            // 
            // lblNetworking
            // 
            this.lblNetworking.AutoSize = true;
            this.lblNetworking.Location = new System.Drawing.Point(89, 307);
            this.lblNetworking.Name = "lblNetworking";
            this.lblNetworking.Size = new System.Drawing.Size(139, 20);
            this.lblNetworking.TabIndex = 17;
            this.lblNetworking.Text = "Networking Marks:";
            // 
            // lblDatabase
            // 
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(89, 235);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(130, 20);
            this.lblDatabase.TabIndex = 18;
            this.lblDatabase.Text = "Database Marks:";
            // 
            // lblProgramming
            // 
            this.lblProgramming.AutoSize = true;
            this.lblProgramming.Location = new System.Drawing.Point(89, 163);
            this.lblProgramming.Name = "lblProgramming";
            this.lblProgramming.Size = new System.Drawing.Size(154, 20);
            this.lblProgramming.TabIndex = 19;
            this.lblProgramming.Text = "Programming Marks:";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Location = new System.Drawing.Point(89, 91);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(116, 20);
            this.lblStudentName.TabIndex = 20;
            this.lblStudentName.Text = "Student Name:";
            // 
            // lblHeading
            // 
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(55)))), ((int)(((byte)(80)))));
            this.lblHeading.Location = new System.Drawing.Point(264, 1);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(510, 38);
            this.lblHeading.TabIndex = 21;
            this.lblHeading.Text = "STUDENT RESULT CALCULATOR";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 591);
            this.Controls.Add(this.pnlResults);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtNetworking);
            this.Controls.Add(this.txtDatabase);
            this.Controls.Add(this.txtProgramming);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.lblNetworking);
            this.Controls.Add(this.lblDatabase);
            this.Controls.Add(this.lblProgramming);
            this.Controls.Add(this.lblStudentName);
            this.Controls.Add(this.lblHeading);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnlResults.ResumeLayout(false);
            this.pnlResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblAverageTitle;
        private System.Windows.Forms.Label lblGradeTitle;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.TextBox txtNetworking;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.TextBox txtProgramming;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Label lblNetworking;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.Label lblProgramming;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblHeading;
    }
}

