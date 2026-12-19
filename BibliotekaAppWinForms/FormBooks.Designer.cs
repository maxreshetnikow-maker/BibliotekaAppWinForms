namespace BibliotekaAppWinForms
{
    partial class FormBooks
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
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            GenrebindingSource2 = new BindingSource(components);
            BooksbindingSource = new BindingSource(components);
            SaveButton = new Button();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            GenreColumn = new DataGridViewComboBoxColumn();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            authorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            yearDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            genreIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            genresDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)GenrebindingSource2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BooksbindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, GenreColumn, nameDataGridViewTextBoxColumn, authorDataGridViewTextBoxColumn, yearDataGridViewTextBoxColumn, genreIDDataGridViewTextBoxColumn, genresDataGridViewTextBoxColumn });
            dataGridView1.DataSource = BooksbindingSource;
            dataGridView1.Location = new Point(37, 44);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(751, 243);
            dataGridView1.TabIndex = 0;
            // 
            // GenrebindingSource2
            // 
            GenrebindingSource2.DataSource = typeof(data.genre);
            // 
            // BooksbindingSource
            // 
            BooksbindingSource.DataSource = typeof(data.books);
            // 
            // SaveButton
            // 
            SaveButton.Location = new Point(53, 407);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(112, 34);
            SaveButton.TabIndex = 1;
            SaveButton.Text = "Сохранить";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += button1_Click;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.MinimumWidth = 8;
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.Width = 150;
            // 
            // GenreColumn
            // 
            GenreColumn.DataPropertyName = "GenreID";
            GenreColumn.DataSource = GenrebindingSource2;
            GenreColumn.DisplayMember = "genrez";
            GenreColumn.HeaderText = "Жанр";
            GenreColumn.MinimumWidth = 8;
            GenreColumn.Name = "GenreColumn";
            GenreColumn.ValueMember = "id";
            GenreColumn.Width = 150;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "name";
            nameDataGridViewTextBoxColumn.HeaderText = "name";
            nameDataGridViewTextBoxColumn.MinimumWidth = 8;
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.Width = 150;
            // 
            // authorDataGridViewTextBoxColumn
            // 
            authorDataGridViewTextBoxColumn.DataPropertyName = "author";
            authorDataGridViewTextBoxColumn.HeaderText = "author";
            authorDataGridViewTextBoxColumn.MinimumWidth = 8;
            authorDataGridViewTextBoxColumn.Name = "authorDataGridViewTextBoxColumn";
            authorDataGridViewTextBoxColumn.Width = 150;
            // 
            // yearDataGridViewTextBoxColumn
            // 
            yearDataGridViewTextBoxColumn.DataPropertyName = "year";
            yearDataGridViewTextBoxColumn.HeaderText = "year";
            yearDataGridViewTextBoxColumn.MinimumWidth = 8;
            yearDataGridViewTextBoxColumn.Name = "yearDataGridViewTextBoxColumn";
            yearDataGridViewTextBoxColumn.Width = 150;
            // 
            // genreIDDataGridViewTextBoxColumn
            // 
            genreIDDataGridViewTextBoxColumn.DataPropertyName = "GenreID";
            genreIDDataGridViewTextBoxColumn.HeaderText = "GenreID";
            genreIDDataGridViewTextBoxColumn.MinimumWidth = 8;
            genreIDDataGridViewTextBoxColumn.Name = "genreIDDataGridViewTextBoxColumn";
            genreIDDataGridViewTextBoxColumn.Visible = false;
            genreIDDataGridViewTextBoxColumn.Width = 150;
            // 
            // genresDataGridViewTextBoxColumn
            // 
            genresDataGridViewTextBoxColumn.DataPropertyName = "genres";
            genresDataGridViewTextBoxColumn.HeaderText = "genres";
            genresDataGridViewTextBoxColumn.MinimumWidth = 8;
            genresDataGridViewTextBoxColumn.Name = "genresDataGridViewTextBoxColumn";
            genresDataGridViewTextBoxColumn.Visible = false;
            genresDataGridViewTextBoxColumn.Width = 150;
            // 
            // FormBooks
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(SaveButton);
            Controls.Add(dataGridView1);
            Name = "FormBooks";
            Text = "FormBooks";
            Load += FormBooks_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)GenrebindingSource2).EndInit();
            ((System.ComponentModel.ISupportInitialize)BooksbindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button SaveButton;
        private BindingSource BooksbindingSource;
        private BindingSource GenrebindingSource2;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn GenreColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn authorDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn yearDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn genreIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn genresDataGridViewTextBoxColumn;
    }
}