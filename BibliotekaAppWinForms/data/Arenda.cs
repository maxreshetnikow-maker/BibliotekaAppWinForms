using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BibliotekaAppWinForms.data
{
    public class Arenda
    {
        public int id { get; set; }

        public int BookId { get; set; }
        [ForeignKey("BookId")] 
        public books books { get; set; }

        public int VisitorsId { get; set; }
        [ForeignKey("VisitorsId")] 
        public visitors visitors { get; set; }

        public int employeesId { get; set; }
        [ForeignKey("employeesId")] 
        public employees employees { get; set; }

        public string Date_of_issue { get; set; }
        public string Return_date { get; set; }
    }
}
