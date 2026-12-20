using BibliotekaAppWinForms.data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BibliotekaAppWinForms
{
    public partial class Form1 : Form
    {
        private readonly BiblContext _context;
        public Form1()
        {
            InitializeComponent();
            _context = new BiblContext();
            //genreCroud();
            //employeesCroud();
            //visitorsCroud();
            //booksCroud();
            //ArendaCroud();
        }

        public void genreCroud()
        {
            using (var context = new BiblContext())
            {
                if (!context.genres.Any())
                {
                    var genre1 = new genre
                    {
                        genrez = "Фантастика"
                    };

                    var genre2 = new genre
                    {
                        genrez = "Классическая Литература"
                    };

                    var genre3 = new genre
                    {
                        genrez = "Детектив"
                    };

                    var genre4 = new genre
                    {
                        genrez = "Исторический роман"
                    };

                    var genre5 = new genre
                    {
                        genrez = "Ноучпоп"
                    };

                    context.genres.Add(genre1);
                    context.genres.Add(genre2);
                    context.genres.Add(genre3);
                    context.genres.Add(genre4);
                    context.genres.Add(genre5);
                    context.SaveChanges();
                }
            }



            using (var context = new BiblContext())
            {
                var genre = context.genres.ToList();
                foreach (var s in genre)
                {
                    Console.WriteLine(s.genrez);
                }
            }

        }



        public void ArendaCroud()
        {
            using (var context = new BiblContext())
            {
                if (!context.Arenda.Any())
                {
                    var Arenda1 = new Arenda
                    {
                        BookId = 1,
                        VisitorsId = 1,
                        employeesId = 1,
                        Date_of_issue = "01.10.2026",
                        Return_date = "15.10.2026"

                    };
                    var Arenda2 = new Arenda
                    {
                        BookId = 2,
                        VisitorsId = 2,
                        employeesId = 2,
                        Date_of_issue = "05.10.2026",
                        Return_date = "20.10.2026"

                    };
                    var Arenda3 = new Arenda
                    {
                        BookId = 3,
                        VisitorsId = 3,
                        employeesId = 3,
                        Date_of_issue = "10.10.2026",
                        Return_date = ""

                    };
                    var Arenda4 = new Arenda
                    {
                        BookId = 4,
                        VisitorsId = 4,
                        employeesId = 2,
                        Date_of_issue = "12.10.2026",
                        Return_date = "25.10.2026"

                    };
                    var Arenda5 = new Arenda
                    {
                        BookId = 5,
                        VisitorsId = 5,
                        employeesId = 1,
                        Date_of_issue = "15.10.2026",
                        Return_date = ""

                    };
                    context.Arenda.Add(Arenda1);
                    context.Arenda.Add(Arenda2);
                    context.Arenda.Add(Arenda3);
                    context.Arenda.Add(Arenda4);
                    context.Arenda.Add(Arenda5);
                    context.SaveChanges();
                }
            }
            using (var context = new BiblContext())
            {
                var Arenda = context.Arenda.ToList();
                foreach (var s in Arenda)
                {
                    Console.WriteLine(s.Date_of_issue);
                    Console.WriteLine(s.Return_date);
                }
            }
        }

        public void employeesCroud()
        {
            using (var context = new BiblContext())
            {
                if (!context.employees.Any())
                {
                    var employess1 = new employees
                    {
                        LastName = "Иванова",
                        FirstName = "Елена",
                        MidName = "Петровна",
                        Position = "Старший библиотекарь",
                        Phone = "+7-912-000-0101"
                    };
                    var employess2 = new employees
                    {
                        LastName = "Петров",
                        FirstName = "Алексей",
                        MidName = "Сергеевич",
                        Position = "Библиотекарь",
                        Phone = "+7-912-000-0102"
                    };
                    var employess3 = new employees
                    {
                        LastName = "Сидорова",
                        FirstName = "Мария",
                        MidName = "Николаевна",
                        Position = "Младший библиотекарь",
                        Phone = "+7-912-000-0103"
                    };
                    context.employees.Add(employess1);
                    context.employees.Add(employess2);
                    context.employees.Add(employess3);
                    context.SaveChanges();
                }

            }
            using (var context = new BiblContext())
            {
                var employees = context.employees.ToList();
                foreach (var s in employees)
                {
                    Console.WriteLine(s.LastName);
                    Console.WriteLine(s.FirstName);
                    Console.WriteLine(s.MidName);
                    Console.WriteLine(s.Position);
                    Console.WriteLine(s.Phone);
                }
            }
        }

        public void visitorsCroud()
        {
            using (var context = new BiblContext())
            {
                if (!context.visitors.Any())
                {
                    var visitors1 = new visitors
                    {
                        LastName = "Кузнецов",
                        FirstName = "Дмитрий",
                        MidName = "Андреевич",
                        Adress = "ул. Ленина, д. 10, кв. 5",
                        Phone = "+7-900-800-2211"
                    };
                    var visitors2 = new visitors
                    {
                        LastName = "Смирнова",
                        FirstName = "Анна",
                        MidName = "Дмитриевна",
                        Adress = "ул. Пушкина, д. 4, кв. 3",
                        Phone = "+7-900-222-3344"
                    };
                    var visitors3 = new visitors
                    {
                        LastName = "Кузнецов",
                        FirstName = "Дмитрий",
                        MidName = "Андреевич",
                        Adress = "ул. Ленина, д. 10, кв. 5",
                        Phone = "+7-900-800-22-11"
                    };
                    var visitors4 = new visitors
                    {
                        LastName = "Васильева",
                        FirstName = "Ольга",
                        MidName = "Владимировна",
                        Adress = "ул. Садовая, д. 8, кв. 14",
                        Phone = "+7-900-666-7788"
                    };
                    var visitors5 = new visitors
                    {
                        LastName = "Соколов",
                        FirstName = "Артём",
                        MidName = "Денисович",
                        Adress = "tул. Новая, д. 50, кв. 6",
                        Phone = "+7-900-888-9900"
                    };
                    context.visitors.Add(visitors1);
                    context.visitors.Add(visitors2);
                    context.visitors.Add(visitors3);
                    context.visitors.Add(visitors4);
                    context.visitors.Add(visitors5);
                    context.SaveChanges();
                }
            }
            using (var context = new BiblContext())
            {
                var visitors = context.visitors.ToList();
                foreach (var s in visitors)
                {
                    Console.WriteLine(s.LastName);
                    Console.WriteLine(s.FirstName);
                    Console.WriteLine(s.MidName);
                    Console.WriteLine(s.Adress);
                    Console.WriteLine(s.Phone);
                }
            }
        }

        public void booksCroud()
        {
            using (var context = new BiblContext())
            {
                if (!context.books.Any())
                {

                    var books1 = new books
                    {
                        name = "Дюна",
                        author = "Фрэнк Герберт",
                        year = "2020",
                        GenreID = 1
                    };
                    var books2 = new books
                    {
                        name = "Преступление и наказание",
                        author = "Фёдор Достоевский",
                        year = "2018",
                        GenreID = 2
                    };
                    var books3 = new books
                    {
                        name = "Шерлок Холмс",
                        author = "Артур Конан Дойл",
                        year = "2019",
                        GenreID = 3
                    };
                    var books4 = new books
                    {
                        name = "Мастер и Маргарита",
                        author = "Михаил Булгаков",
                        year = "2021",
                        GenreID = 4
                    };
                    var books5 = new books
                    {
                        name = "Краткая история времени",
                        author = "Стивен Хокинг",
                        year = "2015",
                        GenreID = 5
                    };
                    context.books.Add(books1);
                    context.books.Add(books2);
                    context.books.Add(books3);
                    context.books.Add(books4);
                    context.books.Add(books5);
                    context.SaveChanges();
                }
            }

            using (var context = new BiblContext())
            {
                var books = context.books.ToList();
                foreach (var s in books)
                {
                    Console.WriteLine(s.name);
                    Console.WriteLine(s.author);
                    Console.WriteLine(s.year);

                }
            }
        }


        private void Form1_Load_1(object sender, EventArgs e)
        {
            _context.Database.EnsureCreated();
            LoadVisitors();
        }


        private void LoadVisitors()
        {
            visitorsBindingSource.DataSource = _context.visitors.ToList();
        }

        private void RefreshTable(List<visitors> list)
        {
            dataGridViewVisitors.DataSource = null;
            dataGridViewVisitors.DataSource = list;
        }

        public void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                visitorsBindingSource.EndEdit();

                if (_context.visitors.Local.Any(v => string.IsNullOrWhiteSpace(v.LastName) || string.IsNullOrWhiteSpace(v.FirstName)))
                {
                    MessageBox.Show("Фамилия и имя посетителя не могут быть пустыми!", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _context.SaveChanges();
                MessageBox.Show("Изменения успешно сохранены в базе данных.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void выходToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormAbout().ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new FormVisit(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadVisitors();
            }
        }

        private void dataGridViewVisitors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                LoadVisitors();
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            var query = _context.visitors.AsQueryable();
            var text = textBoxSearch.Text.Trim();

            if (!string.IsNullOrWhiteSpace(text))
            {
                query = query.Where(v => v.LastName.Contains(text));
            }

            visitorsBindingSource.DataSource = query.ToList();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (visitorsBindingSource.Current == null)
            {
                MessageBox.Show("Выберите запись для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selected = (visitors)visitorsBindingSource.Current;
            var confirm = MessageBox.Show($"Удалить посетителя {selected.LastName}?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _context.visitors.Remove(selected);
                    _context.SaveChanges();
                    LoadVisitors();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context.Dispose();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {

        }

        private void книгиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormBooks(_context).ShowDialog();
        }

        private void анализДанныхToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormAnalytics(_context).ShowDialog();
        }

        private void сформироватьОтчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void сформироватьОтчётToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormReport(_context).ShowDialog();
        }
    }
}
