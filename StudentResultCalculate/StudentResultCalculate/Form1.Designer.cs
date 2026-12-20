namespace StudentResultCalculate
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
            this.belName = new System.Windows.Forms.Label();
            this.textStudentName = new System.Windows.Forms.TextBox();
            this.labelProgram = new System.Windows.Forms.Label();
            this.labelDatabase = new System.Windows.Forms.Label();
            this.labelNetworking = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textProgramming = new System.Windows.Forms.TextBox();
            this.textDatabase = new System.Windows.Forms.TextBox();
            this.textNetworking = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblGrades = new System.Windows.Forms.Label();
            this.lblResultStatus = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // belName
            // 
            this.belName.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.belName.Location = new System.Drawing.Point(83, 71);
            this.belName.Name = "belName";
            this.belName.Size = new System.Drawing.Size(230, 45);
            this.belName.TabIndex = 0;
            this.belName.Text = "student Name:";
            // 
            // textStudentName
            // 
            this.textStudentName.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textStudentName.Location = new System.Drawing.Point(442, 71);
            this.textStudentName.Multiline = true;
            this.textStudentName.Name = "textStudentName";
            this.textStudentName.Size = new System.Drawing.Size(354, 42);
            this.textStudentName.TabIndex = 1;
            // 
            // labelProgram
            // 
            this.labelProgram.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProgram.Location = new System.Drawing.Point(83, 141);
            this.labelProgram.Name = "labelProgram";
            this.labelProgram.Size = new System.Drawing.Size(321, 42);
            this.labelProgram.TabIndex = 2;
            this.labelProgram.Text = "Programming marks:";
            // 
            // labelDatabase
            // 
            this.labelDatabase.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDatabase.Location = new System.Drawing.Point(83, 208);
            this.labelDatabase.Name = "labelDatabase";
            this.labelDatabase.Size = new System.Drawing.Size(181, 42);
            this.labelDatabase.TabIndex = 3;
            this.labelDatabase.Text = "Database Marks:";
            // 
            // labelNetworking
            // 
            this.labelNetworking.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNetworking.Location = new System.Drawing.Point(83, 263);
            this.labelNetworking.Name = "labelNetworking";
            this.labelNetworking.Size = new System.Drawing.Size(181, 42);
            this.labelNetworking.TabIndex = 4;
            this.labelNetworking.Text = "Networking marks:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Quicksand", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(158, 35);
            this.label5.TabIndex = 5;
            this.label5.Text = "Total Marks:";
            // 
            // textProgramming
            // 
            this.textProgramming.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textProgramming.Location = new System.Drawing.Point(442, 150);
            this.textProgramming.Multiline = true;
            this.textProgramming.Name = "textProgramming";
            this.textProgramming.Size = new System.Drawing.Size(354, 42);
            this.textProgramming.TabIndex = 6;
            // 
            // textDatabase
            // 
            this.textDatabase.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textDatabase.Location = new System.Drawing.Point(442, 208);
            this.textDatabase.Multiline = true;
            this.textDatabase.Name = "textDatabase";
            this.textDatabase.Size = new System.Drawing.Size(354, 42);
            this.textDatabase.TabIndex = 7;
            // 
            // textNetworking
            // 
            this.textNetworking.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textNetworking.Location = new System.Drawing.Point(442, 263);
            this.textNetworking.Multiline = true;
            this.textNetworking.Name = "textNetworking";
            this.textNetworking.Size = new System.Drawing.Size(354, 42);
            this.textNetworking.TabIndex = 8;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.lblResultStatus);
            this.panel1.Controls.Add(this.lblGrades);
            this.panel1.Controls.Add(this.lblAverage);
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(133, 443);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(729, 238);
            this.panel1.TabIndex = 9;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Quicksand", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 35);
            this.label1.TabIndex = 8;
            this.label1.Text = "Result Status:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Quicksand", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(25, 130);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(105, 35);
            this.label7.TabIndex = 7;
            this.label7.Text = "Grades:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Quicksand", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(21, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(117, 35);
            this.label6.TabIndex = 6;
            this.label6.Text = "Average:";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnCalculate.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(303, 333);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(347, 87);
            this.btnCalculate.TabIndex = 10;
            this.btnCalculate.Text = "Calculate Result";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.White;
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(313, 17);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(308, 42);
            this.lblTotal.TabIndex = 9;
            // 
            // lblAverage
            // 
            this.lblAverage.BackColor = System.Drawing.Color.White;
            this.lblAverage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAverage.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverage.Location = new System.Drawing.Point(313, 70);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(308, 42);
            this.lblAverage.TabIndex = 10;
            // 
            // lblGrades
            // 
            this.lblGrades.BackColor = System.Drawing.Color.White;
            this.lblGrades.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrades.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrades.Location = new System.Drawing.Point(313, 129);
            this.lblGrades.Name = "lblGrades";
            this.lblGrades.Size = new System.Drawing.Size(308, 42);
            this.lblGrades.TabIndex = 11;
            // 
            // lblResultStatus
            // 
            this.lblResultStatus.BackColor = System.Drawing.Color.White;
            this.lblResultStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResultStatus.Font = new System.Drawing.Font("Quicksand", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultStatus.Location = new System.Drawing.Point(313, 183);
            this.lblResultStatus.Name = "lblResultStatus";
            this.lblResultStatus.Size = new System.Drawing.Size(308, 42);
            this.lblResultStatus.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 712);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.textNetworking);
            this.Controls.Add(this.textDatabase);
            this.Controls.Add(this.textProgramming);
            this.Controls.Add(this.labelNetworking);
            this.Controls.Add(this.labelDatabase);
            this.Controls.Add(this.labelProgram);
            this.Controls.Add(this.textStudentName);
            this.Controls.Add(this.belName);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label belName;
        private System.Windows.Forms.TextBox textStudentName;
        private System.Windows.Forms.Label labelProgram;
        private System.Windows.Forms.Label labelDatabase;
        private System.Windows.Forms.Label labelNetworking;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textProgramming;
        private System.Windows.Forms.TextBox textDatabase;
        private System.Windows.Forms.TextBox textNetworking;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblResultStatus;
        private System.Windows.Forms.Label lblGrades;
        private System.Windows.Forms.Label lblAverage;
    }
}

