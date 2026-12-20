namespace BibliotekaAppWinForms
{
    partial class FormReport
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
            label1 = new Label();
            comboBoxGenre = new ComboBox();
            buttonCreateReport = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 31);
            label1.Name = "label1";
            label1.Size = new Size(143, 25);
            label1.TabIndex = 0;
            label1.Text = "Выберите жанр:";
            // 
            // comboBoxGenre
            // 
            comboBoxGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGenre.FormattingEnabled = true;
            comboBoxGenre.Location = new Point(200, 28);
            comboBoxGenre.Name = "comboBoxGenre";
            comboBoxGenre.Size = new Size(182, 33);
            comboBoxGenre.TabIndex = 1;
            comboBoxGenre.SelectedIndexChanged += comboboxGenre_SelectedIndexChanged;
            // 
            // buttonCreateReport
            // 
            buttonCreateReport.Location = new Point(56, 112);
            buttonCreateReport.Name = "buttonCreateReport";
            buttonCreateReport.Size = new Size(293, 34);
            buttonCreateReport.TabIndex = 2;
            buttonCreateReport.Text = "Сформировать отчёт";
            buttonCreateReport.UseVisualStyleBackColor = true;
            buttonCreateReport.Click += buttonCreateReport_Click;
            // 
            // FormReport
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 188);
            Controls.Add(buttonCreateReport);
            Controls.Add(comboBoxGenre);
            Controls.Add(label1);
            Name = "FormReport";
            Text = "Отчёт по книгам";
            Load += FormReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxGenre;
        private Button buttonCreateReport;
    }
}