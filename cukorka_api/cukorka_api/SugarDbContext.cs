using Microsoft.EntityFrameworkCore;

namespace cukorka_api;

public class SugarDbContext(DbContextOptions<SugarDbContext> options) : DbContext(options) 
{
    public DbSet<Product> Products { get; set; }
}

