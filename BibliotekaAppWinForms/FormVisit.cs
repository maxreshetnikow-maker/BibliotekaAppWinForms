using BibliotekaAppWinForms.data;
using Microsoft.EntityFrameworkCore;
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

        private readonly BiblContext _context;
        public FormVisit(BiblContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLastName.Text))
            {
                MessageBox.Show("Введите фамилию посетителя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxLastName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text))
            {
                MessageBox.Show("Введите имя посетителя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxFirstName.Focus();
                return;
            }

            try
            {
                var visitor = new visitors
                {
                    LastName = textBoxLastName.Text.Trim(),
                    FirstName = textBoxFirstName.Text.Trim(),
                    MidName = textBoxMidName.Text.Trim(),
                    Adress = textBoxAdress.Text.Trim(),
                    Phone = textBoxPhone.Text.Trim()
                };

                _context.visitors.Add(visitor);
                _context.SaveChanges();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
