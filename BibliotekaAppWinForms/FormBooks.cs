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
    public partial class FormBooks : Form
    {
        private readonly BiblContext _context;
        public FormBooks(BiblContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                BooksbindingSource.EndEdit();
                _context.SaveChanges();
                MessageBox.Show("Изменения сохранены!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormBooks_Load(object sender, EventArgs e)
        {
            if (!_context.genres.Any())
            {
                _context.genres.AddRange(
                    new genre { genrez = "Фантастика" },
                    new genre { genrez = "Классическая литература" },
                    new genre { genrez = "Детектив" }
                );
                _context.SaveChanges();
            }

            if (!_context.books.Any())
            {
                var firstGenreId = _context.genres.First().id;
                _context.books.Add(new books
                {
                    name = "Дюна",
                    author = "Фрэнк Герберт",
                    year = "2020",
                    GenreID = firstGenreId
                });
                _context.SaveChanges();
            }

            GenrebindingSource2.DataSource = _context.genres.ToList();
            BooksbindingSource.DataSource = _context.books.ToList();
            
        }
    }
}
