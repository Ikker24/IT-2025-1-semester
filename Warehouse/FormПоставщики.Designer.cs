namespace Warehouse
{
    partial class FormПоставщики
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
            panelTop = new Panel();
            textBox1 = new TextBox();
            buttonDelete = new Button();
            panelBottom = new Panel();
            dataGridView1 = new DataGridView();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = SystemColors.ControlLight;
            panelTop.Controls.Add(textBox1);
            panelTop.Controls.Add(buttonDelete);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(800, 56);
            panelTop.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 18);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Введите название для поиска";
            textBox1.Size = new Size(281, 27);
            textBox1.TabIndex = 5;
            textBox1.TextChanged += TextBoxSearch_TextChanged;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(299, 16);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(90, 30);
            buttonDelete.TabIndex = 4;
            buttonDelete.Text = "Удалить";
            buttonDelete.Click += ButtonDelete_Click;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(dataGridView1);
            panelBottom.Dock = DockStyle.Fill;
            panelBottom.Location = new Point(0, 56);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(800, 394);
            panelBottom.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(776, 426);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellEndEdit += DataGridView1_CellEndEdit;
            // 
            // FormПоставщики
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Name = "FormПоставщики";
            Text = "Поставщики";
            Load += FormТовары_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button buttonDelete;
        private Panel panelTop;
        private Panel panelBottom;
        private TextBox textBox1;
    }
}
