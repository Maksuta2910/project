namespace Lab16_ComplexNumbers
{
    partial class Form1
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
            label1 = new Label();
            numM = new NumericUpDown();
            label2 = new Label();
            numN = new NumericUpDown();
            dgvArrayA = new DataGridView();
            colRe = new DataGridViewTextBoxColumn();
            colIm = new DataGridViewTextBoxColumn();
            btnCalculate = new Button();
            dgvMatrixB = new DataGridView();
            lblFullReport = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)numM).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvArrayA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMatrixB).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 23);
            label1.Name = "label1";
            label1.Size = new Size(144, 20);
            label1.TabIndex = 0;
            label1.Text = "Кількість чисел (M):";
            // 
            // numM
            // 
            numM.Location = new Point(191, 16);
            numM.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numM.Name = "numM";
            numM.Size = new Size(150, 27);
            numM.TabIndex = 1;
            numM.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 58);
            label2.Name = "label2";
            label2.Size = new Size(146, 20);
            label2.TabIndex = 2;
            label2.Text = "Кількість рядків (N):";
            // 
            // numN
            // 
            numN.Location = new Point(191, 58);
            numN.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numN.Name = "numN";
            numN.Size = new Size(150, 27);
            numN.TabIndex = 3;
            numN.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dgvArrayA
            // 
            dgvArrayA.AllowUserToAddRows = false;
            dgvArrayA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArrayA.Columns.AddRange(new DataGridViewColumn[] { colRe, colIm });
            dgvArrayA.Location = new Point(12, 130);
            dgvArrayA.Name = "dgvArrayA";
            dgvArrayA.RowHeadersWidth = 51;
            dgvArrayA.Size = new Size(362, 292);
            dgvArrayA.TabIndex = 4;
            // 
            // colRe
            // 
            colRe.HeaderText = "Re";
            colRe.MinimumWidth = 6;
            colRe.Name = "colRe";
            colRe.Width = 125;
            // 
            // colIm
            // 
            colIm.HeaderText = "Im";
            colIm.MinimumWidth = 6;
            colIm.Name = "colIm";
            colIm.Width = 125;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(452, 30);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(300, 29);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Розрахувати\r\n\r\n";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // dgvMatrixB
            // 
            dgvMatrixB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMatrixB.Location = new Point(418, 130);
            dgvMatrixB.Name = "dgvMatrixB";
            dgvMatrixB.RowHeadersWidth = 51;
            dgvMatrixB.Size = new Size(402, 292);
            dgvMatrixB.TabIndex = 6;
            // 
            // lblFullReport
            // 
            lblFullReport.AutoSize = true;
            lblFullReport.Location = new Point(12, 438);
            lblFullReport.Name = "lblFullReport";
            lblFullReport.Size = new Size(0, 20);
            lblFullReport.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(408, 83);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 8;
            label3.Text = "label3";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 719);
            Controls.Add(label3);
            Controls.Add(lblFullReport);
            Controls.Add(dgvMatrixB);
            Controls.Add(btnCalculate);
            Controls.Add(dgvArrayA);
            Controls.Add(numN);
            Controls.Add(label2);
            Controls.Add(numM);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numM).EndInit();
            ((System.ComponentModel.ISupportInitialize)numN).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvArrayA).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMatrixB).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numM;
        private Label label2;
        private NumericUpDown numN;
        private DataGridView dgvArrayA;
        private DataGridViewTextBoxColumn colRe;
        private DataGridViewTextBoxColumn colIm;
        private Button btnCalculate;
        private DataGridView dgvMatrixB;
        private Label lblFullReport;
        private Label label3;
    }
}
