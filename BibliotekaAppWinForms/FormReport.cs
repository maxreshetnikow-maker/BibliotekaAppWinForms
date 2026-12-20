using BibliotekaAppWinForms.data;
using FastReport;
using FastReport.Export.PdfSimple;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BibliotekaAppWinForms
{
    public partial class FormReport : Form
    {
        private readonly BiblContext _context;
        public FormReport(BiblContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            comboBoxGenre.DataSource = _context.genres.ToList();
            comboBoxGenre.DisplayMember = "genrez";
            comboBoxGenre.ValueMember = "id";
        }

        private void buttonCreateReport_Click(object sender, EventArgs e)
        {
            if (comboBoxGenre.SelectedValue == null)
            {
                MessageBox.Show("Вы не выбрали жанр!");
                return;
            }

            var genreId = (int)comboBoxGenre.SelectedValue;
            var genreName = _context.genres
                .FirstOrDefault(g => g.id == genreId)?.genrez ?? "";

            var booksList = _context.books
                .Where(b => b.GenreID == genreId)
                .Select(b => new
                {
                    b.Id,
                    Name = b.name,
                    Author = b.author,
                    Year = b.year
                })
                .ToList();

            try
            {
                using Report report = new Report();
                report.Load("books.frx");

                report.RegisterData(booksList, "Books");
                report.SetParameterValue("GenreName", genreName);

                report.Prepare();

                PDFSimpleExport pdfExport = new PDFSimpleExport();
                var pdfDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pdf");
                Directory.CreateDirectory(pdfDirectory);

                var pdfPath = Path.Combine(pdfDirectory, $"{DateTime.Now:yyyy-MM-dd_HH_mm_ss}_report.pdf");
                pdfExport.Export(report, pdfPath);

                MessageBox.Show("Отчёт успешно сформирован и сохранён в PDF!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "explorer.exe"
                };
                startInfo.ArgumentList.Add(pdfDirectory);
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании отчёта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboboxGenre_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
