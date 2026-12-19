using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BibliotekaAppWinForms.data
{
    public class books
    {
        public int Id { get; set; }

        public string name { get; set; }

        public string author { get; set; }

        public string year { get; set; }

        public int GenreID { get; set; }

        [ForeignKey("GenreID")] 
        public genre genres { get; set; }
    }
}
