using BibliotekaAppWinForms.data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BibliotekaAppWinForms
{
    public partial class FormVisit : Form
    {
        public visitors CreatedVisitor { get; private set; }
        public FormVisit()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            CreatedVisitor = new visitors
            {
                LastName = textBoxLastName.Text.Trim(),
                FirstName = textBoxFirstName.Text.Trim(),
                MidName = textBoxMidName.Text.Trim(),
                Adress = textBoxAdress.Text.Trim(),
                Phone = textBoxPhone.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
