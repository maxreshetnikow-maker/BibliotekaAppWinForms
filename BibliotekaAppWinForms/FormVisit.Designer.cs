namespace BibliotekaAppWinForms
{
    partial class FormVisit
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBoxLastName = new TextBox();
            textBoxFirstName = new TextBox();
            textBoxMidName = new TextBox();
            textBoxAdress = new TextBox();
            textBoxPhone = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 44);
            label1.Name = "label1";
            label1.Size = new Size(85, 25);
            label1.TabIndex = 0;
            label1.Text = "Фамилия";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 98);
            label2.Name = "label2";
            label2.Size = new Size(47, 25);
            label2.TabIndex = 1;
            label2.Text = "Имя";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 154);
            label3.Name = "label3";
            label3.Size = new Size(88, 25);
            label3.TabIndex = 2;
            label3.Text = "Отчество";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 212);
            label4.Name = "label4";
            label4.Size = new Size(62, 25);
            label4.TabIndex = 3;
            label4.Text = "Адрес";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(53, 266);
            label5.Name = "label5";
            label5.Size = new Size(81, 25);
            label5.TabIndex = 4;
            label5.Text = "Телефон";
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(195, 44);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(238, 31);
            textBoxLastName.TabIndex = 5;
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(195, 95);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(238, 31);
            textBoxFirstName.TabIndex = 6;
            // 
            // textBoxMidName
            // 
            textBoxMidName.Location = new Point(195, 154);
            textBoxMidName.Name = "textBoxMidName";
            textBoxMidName.Size = new Size(238, 31);
            textBoxMidName.TabIndex = 7;
            // 
            // textBoxAdress
            // 
            textBoxAdress.Location = new Point(195, 212);
            textBoxAdress.Name = "textBoxAdress";
            textBoxAdress.Size = new Size(238, 31);
            textBoxAdress.TabIndex = 8;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(195, 266);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(238, 31);
            textBoxPhone.TabIndex = 9;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(12, 404);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(197, 34);
            buttonSave.TabIndex = 10;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.Red;
            buttonCancel.Location = new Point(640, 404);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(148, 34);
            buttonCancel.TabIndex = 11;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += this.buttonCancel_Click;
            // 
            // FormVisit
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxPhone);
            Controls.Add(textBoxAdress);
            Controls.Add(textBoxMidName);
            Controls.Add(textBoxFirstName);
            Controls.Add(textBoxLastName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormVisit";
            Text = "FormVisit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBoxLastName;
        private TextBox textBoxFirstName;
        private TextBox textBoxMidName;
        private TextBox textBoxAdress;
        private TextBox textBoxPhone;
        private Button buttonSave;
        private Button buttonCancel;
    }
}