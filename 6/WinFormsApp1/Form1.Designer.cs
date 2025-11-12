namespace WinFormsApp1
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
            A_matrix_dgv = new DataGridView();
            C_matrix_dgv = new DataGridView();
            X_vector_dgv = new DataGridView();
            B_vector_dgv = new DataGridView();
            BСreateGrid = new Button();
            BClear = new Button();
            BClose = new Button();
            numericUpDown1 = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cbMethod = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)A_matrix_dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)C_matrix_dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)X_vector_dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)B_vector_dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // A_matrix_dgv
            // 
            A_matrix_dgv.BackgroundColor = Color.MediumSpringGreen;
            A_matrix_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            A_matrix_dgv.ColumnHeadersVisible = false;
            A_matrix_dgv.Location = new Point(12, 97);
            A_matrix_dgv.Name = "A_matrix_dgv";
            A_matrix_dgv.RowHeadersVisible = false;
            A_matrix_dgv.Size = new Size(416, 159);
            A_matrix_dgv.TabIndex = 0;
            // 
            // C_matrix_dgv
            // 
            C_matrix_dgv.BackgroundColor = Color.MediumSpringGreen;
            C_matrix_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            C_matrix_dgv.ColumnHeadersVisible = false;
            C_matrix_dgv.Location = new Point(12, 307);
            C_matrix_dgv.Name = "C_matrix_dgv";
            C_matrix_dgv.RowHeadersVisible = false;
            C_matrix_dgv.Size = new Size(416, 165);
            C_matrix_dgv.TabIndex = 1;
            // 
            // X_vector_dgv
            // 
            X_vector_dgv.BackgroundColor = Color.DarkMagenta;
            X_vector_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            X_vector_dgv.ColumnHeadersVisible = false;
            X_vector_dgv.Location = new Point(655, 127);
            X_vector_dgv.Name = "X_vector_dgv";
            X_vector_dgv.ReadOnly = true;
            X_vector_dgv.RowHeadersVisible = false;
            X_vector_dgv.Size = new Size(112, 162);
            X_vector_dgv.TabIndex = 2;
            // 
            // B_vector_dgv
            // 
            B_vector_dgv.BackgroundColor = Color.DarkMagenta;
            B_vector_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            B_vector_dgv.ColumnHeadersVisible = false;
            B_vector_dgv.Location = new Point(454, 127);
            B_vector_dgv.Name = "B_vector_dgv";
            B_vector_dgv.RowHeadersVisible = false;
            B_vector_dgv.Size = new Size(112, 162);
            B_vector_dgv.TabIndex = 3;
            // 
            // BСreateGrid
            // 
            BСreateGrid.Font = new Font("Segoe UI Black", 9F);
            BСreateGrid.Location = new Point(454, 323);
            BСreateGrid.Name = "BСreateGrid";
            BСreateGrid.Size = new Size(103, 55);
            BСreateGrid.TabIndex = 4;
            BСreateGrid.Text = "Розв'язати";
            BСreateGrid.UseVisualStyleBackColor = true;
            BСreateGrid.Click += BCreateGrid_Click;
            // 
            // BClear
            // 
            BClear.Font = new Font("Segoe UI Black", 9F);
            BClear.Location = new Point(655, 323);
            BClear.Name = "BClear";
            BClear.Size = new Size(104, 55);
            BClear.TabIndex = 5;
            BClear.Text = "Очистити";
            BClear.UseVisualStyleBackColor = true;
            BClear.Click += BClear_Click;
            // 
            // BClose
            // 
            BClose.Font = new Font("Segoe UI Black", 9F);
            BClose.Location = new Point(549, 401);
            BClose.Name = "BClose";
            BClose.Size = new Size(112, 60);
            BClose.TabIndex = 6;
            BClose.Text = "Вихід";
            BClose.UseVisualStyleBackColor = true;
            BClose.Click += BClose_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(323, 23);
            numericUpDown1.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 7;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 9F);
            label1.Location = new Point(77, 67);
            label1.Name = "label1";
            label1.Size = new Size(193, 15);
            label1.TabIndex = 8;
            label1.Text = "матриця А коефіцієнтів СЛАР";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold);
            label2.Location = new Point(77, 274);
            label2.Name = "label2";
            label2.Size = new Size(243, 15);
            label2.TabIndex = 9;
            label2.Text = "Матриця С коефіцієнтів L/U розкладу";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(472, 76);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 10;
            label3.Text = "Вектор В";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(684, 76);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 11;
            label4.Text = "Вектор Х";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 9F);
            label5.Location = new Point(147, 25);
            label5.Name = "label5";
            label5.Size = new Size(169, 15);
            label5.TabIndex = 12;
            label5.Text = "Оберіть розмір матриці А";
            // 
            // cbMethod
            // 
            cbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMethod.FormattingEnabled = true;
            cbMethod.Items.AddRange(new object[] { "Метод L/U перетворення", "Метод Гаусса" });
            cbMethod.Location = new Point(12, 506);
            cbMethod.Name = "cbMethod";
            cbMethod.Size = new Size(121, 23);
            cbMethod.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 569);
            Controls.Add(cbMethod);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numericUpDown1);
            Controls.Add(BClose);
            Controls.Add(BClear);
            Controls.Add(BСreateGrid);
            Controls.Add(B_vector_dgv);
            Controls.Add(X_vector_dgv);
            Controls.Add(C_matrix_dgv);
            Controls.Add(A_matrix_dgv);
            Name = "Form1";
            Text = "ХІО Метод L/U перетворення для розв'язання СЛАР";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)A_matrix_dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)C_matrix_dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)X_vector_dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)B_vector_dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView A_matrix_dgv;
        private DataGridView C_matrix_dgv;
        private DataGridView X_vector_dgv;
        private DataGridView B_vector_dgv;
        private Button BСreateGrid;
        private Button BClear;
        private Button BClose;
        private NumericUpDown numericUpDown1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cbMethod;
    }
}
