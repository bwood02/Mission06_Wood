using Microsoft.EntityFrameworkCore;

namespace Mission06_Wood.Models
{
    public class MovieFormContext : DbContext
    {
        // constructor -> get a context of type MovieFormContext & give this DB configuration for the session
        public MovieFormContext(DbContextOptions<MovieFormContext> options) : base(options)
        {
        }
        // create a DbSet of type Movie, named Movies (the DB table name)
        public DbSet<Movie> Movies { get; set; }
        // create a DbSet of type Category, named Categories (the DB table name)
        public DbSet<Category> Categories { get; set; }
    }
}
