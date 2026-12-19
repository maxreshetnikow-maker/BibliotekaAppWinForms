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
            if (_context.genres.Count() < 3)
            {
                _context.genres.AddRange(
                    new genre { genrez = "Фантастика" },
                    new genre { genrez = "Классическая литература" },
                    new genre { genrez = "Детектив" }
                );
                _context.SaveChanges();
            }

            if (_context.books.Count() < 3)
            {
                var gList = _context.genres.ToList();
                _context.books.AddRange(
                    new books { name = "Дюна", author = "Фрэнк Герберт", year = "2020", GenreID = gList[0].id },
                    new books { name = "Марсианин", author = "Энди Вейер", year = "2021", GenreID = gList[0].id },
                    new books { name = "Преступление и наказание", author = "Ф.М. Достоевский", year = "2018", GenreID = gList[1].id },
                    new books { name = "Шерлок Холмс", author = "А. Конан Дойл", year = "2019", GenreID = gList[2].id }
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
