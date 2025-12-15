using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace LibraryApi.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
        {
        }


        public DbSet<Book> Books => Set<Book>();
    }
}
