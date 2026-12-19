using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotekaAppWinForms.data;
public class BiblContext : DbContext
    {
       public DbSet<Arenda> Arenda {  get; set; }
        public DbSet<books> books { get; set; }
        public DbSet<employees> employees { get; set; }
        public DbSet<genre> genres { get; set; }
        public DbSet<visitors> visitors { get; set; }

    protected override void

    OnConfiguring(DbContextOptionsBuilder options)
     => options.UseSqlite("Data Source=bibl.db");

    }

