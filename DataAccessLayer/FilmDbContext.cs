using Model;
using System.Data.Entity;

namespace DataAccessLayer
{
    public class FilmDbContext : DbContext
    {
        public FilmDbContext()
            : base("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CinemaDB;Integrated Security=True")
        {
        }

        public DbSet<Film> Films { get; set; }
    }
}
