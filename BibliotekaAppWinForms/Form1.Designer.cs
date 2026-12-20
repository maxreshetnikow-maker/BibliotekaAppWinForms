namespace BibliotekaAppWinForms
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
            components = new System.ComponentModel.Container();
            buttonSave = new Button();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            сформироватьОтчётToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            книгиToolStripMenuItem = new ToolStripMenuItem();
            аналитикаToolStripMenuItem = new ToolStripMenuItem();
            анализДанныхToolStripMenuItem = new ToolStripMenuItem();
            buttonAdd = new Button();
            dataGridViewVisitors = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            lastNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            midNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            adressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            phoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            visitorsBindingSource = new BindingSource(components);
            buttonDelete = new Button();
            groupBox1 = new GroupBox();
            buttonSearch = new Button();
            textBoxSearch = new TextBox();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVisitors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)visitorsBindingSource).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(1401, 852);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(198, 34);
            buttonSave.TabIndex = 0;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, справкаToolStripMenuItem, справочникиToolStripMenuItem, аналитикаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1611, 33);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { выходToolStripMenuItem, сформироватьОтчётToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(69, 29);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(288, 34);
            выходToolStripMenuItem.Text = "выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click_1;
            // 
            // сформироватьОтчётToolStripMenuItem
            // 
            сформироватьОтчётToolStripMenuItem.Name = "сформироватьОтчётToolStripMenuItem";
            сформироватьОтчётToolStripMenuItem.Size = new Size(288, 34);
            сформироватьОтчётToolStripMenuItem.Text = "Сформировать отчёт";
            сформироватьОтчётToolStripMenuItem.Click += сформироватьОтчётToolStripMenuItem_Click;
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(97, 29);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(227, 34);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { книгиToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(139, 29);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // книгиToolStripMenuItem
            // 
            книгиToolStripMenuItem.Name = "книгиToolStripMenuItem";
            книгиToolStripMenuItem.Size = new Size(161, 34);
            книгиToolStripMenuItem.Text = "Книги";
            книгиToolStripMenuItem.Click += книгиToolStripMenuItem_Click;
            // 
            // аналитикаToolStripMenuItem
            // 
            аналитикаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { анализДанныхToolStripMenuItem });
            аналитикаToolStripMenuItem.Name = "аналитикаToolStripMenuItem";
            аналитикаToolStripMenuItem.Size = new Size(113, 29);
            аналитикаToolStripMenuItem.Text = "Аналитика";
            // 
            // анализДанныхToolStripMenuItem
            // 
            анализДанныхToolStripMenuItem.Name = "анализДанныхToolStripMenuItem";
            анализДанныхToolStripMenuItem.Size = new Size(237, 34);
            анализДанныхToolStripMenuItem.Text = "Анализ данных";
            анализДанныхToolStripMenuItem.Click += анализДанныхToolStripMenuItem_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(12, 852);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(249, 34);
            buttonAdd.TabIndex = 7;
            buttonAdd.Text = "Добавить посетителя";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += button1_Click;
            // 
            // dataGridViewVisitors
            // 
            dataGridViewVisitors.AllowUserToAddRows = false;
            dataGridViewVisitors.AutoGenerateColumns = false;
            dataGridViewVisitors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewVisitors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVisitors.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, lastNameDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, midNameDataGridViewTextBoxColumn, adressDataGridViewTextBoxColumn, phoneDataGridViewTextBoxColumn });
            dataGridViewVisitors.DataSource = visitorsBindingSource;
            dataGridViewVisitors.Location = new Point(87, 88);
            dataGridViewVisitors.Name = "dataGridViewVisitors";
            dataGridViewVisitors.RowHeadersWidth = 62;
            dataGridViewVisitors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewVisitors.Size = new Size(1001, 432);
            dataGridViewVisitors.TabIndex = 8;
            dataGridViewVisitors.CellContentClick += dataGridViewVisitors_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "id";
            idDataGridViewTextBoxColumn.HeaderText = "id";
            idDataGridViewTextBoxColumn.MinimumWidth = 8;
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            lastNameDataGridViewTextBoxColumn.HeaderText = "LastName";
            lastNameDataGridViewTextBoxColumn.MinimumWidth = 8;
            lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn.HeaderText = "FirstName";
            firstNameDataGridViewTextBoxColumn.MinimumWidth = 8;
            firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            // 
            // midNameDataGridViewTextBoxColumn
            // 
            midNameDataGridViewTextBoxColumn.DataPropertyName = "MidName";
            midNameDataGridViewTextBoxColumn.HeaderText = "MidName";
            midNameDataGridViewTextBoxColumn.MinimumWidth = 8;
            midNameDataGridViewTextBoxColumn.Name = "midNameDataGridViewTextBoxColumn";
            // 
            // adressDataGridViewTextBoxColumn
            // 
            adressDataGridViewTextBoxColumn.DataPropertyName = "Adress";
            adressDataGridViewTextBoxColumn.HeaderText = "Adress";
            adressDataGridViewTextBoxColumn.MinimumWidth = 8;
            adressDataGridViewTextBoxColumn.Name = "adressDataGridViewTextBoxColumn";
            // 
            // phoneDataGridViewTextBoxColumn
            // 
            phoneDataGridViewTextBoxColumn.DataPropertyName = "Phone";
            phoneDataGridViewTextBoxColumn.HeaderText = "Phone";
            phoneDataGridViewTextBoxColumn.MinimumWidth = 8;
            phoneDataGridViewTextBoxColumn.Name = "phoneDataGridViewTextBoxColumn";
            // 
            // visitorsBindingSource
            // 
            visitorsBindingSource.DataSource = typeof(data.visitors);
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(390, 852);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(260, 34);
            buttonDelete.TabIndex = 9;
            buttonDelete.Text = "Удалить посетителя";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonSearch);
            groupBox1.Controls.Add(textBoxSearch);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(1119, 94);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(446, 432);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Поиск";
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(328, 392);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(112, 34);
            buttonSearch.TabIndex = 2;
            buttonSearch.Text = "Найти";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(231, 59);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(150, 31);
            textBoxSearch.TabIndex = 1;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 59);
            label1.Name = "label1";
            label1.Size = new Size(85, 25);
            label1.TabIndex = 0;
            label1.Text = "Фамилия";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1611, 898);
            Controls.Add(groupBox1);
            Controls.Add(buttonDelete);
            Controls.Add(dataGridViewVisitors);
            Controls.Add(buttonAdd);
            Controls.Add(buttonSave);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Программа Библиотека";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load_1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVisitors).EndInit();
            ((System.ComponentModel.ISupportInitialize)visitorsBindingSource).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSave;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private Button buttonAdd;
        private DataGridView dataGridViewVisitors;
        private Button buttonDelete;
        private GroupBox groupBox1;
        private Button buttonSearch;
        private TextBox textBoxSearch;
        private Label label1;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn midNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn adressDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn phoneDataGridViewTextBoxColumn;
        private BindingSource visitorsBindingSource;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem книгиToolStripMenuItem;
        private ToolStripMenuItem аналитикаToolStripMenuItem;
        private ToolStripMenuItem анализДанныхToolStripMenuItem;
        private ToolStripMenuItem сформироватьОтчётToolStripMenuItem;
    }
}
