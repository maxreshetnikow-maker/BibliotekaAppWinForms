using BibliotekaAppWinForms.data;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BibliotekaAppWinForms
{
    public partial class FormAnalytics : Form
    {
        private readonly BiblContext _context;
        public FormAnalytics(BiblContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void FormAnalytics_Load(object sender, EventArgs e)
        {
            this.Width = 750;
            this.Height = 650;

            cartesianChart1.Left = 20;
            cartesianChart1.Top = 40;
            cartesianChart1.Width = 690;
            cartesianChart1.Height = 250;

            pieChart1.Left = 20;
            pieChart1.Top = 330;
            pieChart1.Width = 690;
            pieChart1.Height = 250;
            BuildBarChart();
            BuildPieChart();
        }

        private void cartesianChart1_Load(object sender, EventArgs e)
        {

        }

        private void BuildBarChart()
        {
            var bookStats = _context.books
                .GroupBy(b => b.GenreID)
                .Select(g => new
                {
                    GenreId = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var genres = _context.genres
                .OrderBy(g => g.genrez)
                .ToList();

            var genreNames = genres.Select(g => g.genrez).ToList();

            var bookCounts = genres
                .Select(g => bookStats.FirstOrDefault(s => s.GenreId == g.id)?.Count ?? 0)
                .Select(c => (double)c)
                .ToList();

            cartesianChart1.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Количество книг",
                    Values = bookCounts
                }
            };

            cartesianChart1.XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = genreNames,
                    LabelsRotation = 15
                }
            };
        }
        private void BuildPieChart()
        {
            var allBooks = _context.books.ToList();

            var yearGroups = allBooks
                .GroupBy(b => int.TryParse(b.year, out int y) && y >= 2020)
                .Select(g => new
                {
                    IsNew = g.Key,
                    Count = g.Count()
                })
                .ToList();

            pieChart1.Series = yearGroups
                .Select(d => new PieSeries<double>
                {
                    Name = d.IsNew ? "Новые издания (с 2020 г.)" : "Издания до 2020 г.",
                    Values = new[] { (double)d.Count }
                })
                .ToArray();

            pieChart1.LegendPosition = LegendPosition.Right;
        }
    }
}
