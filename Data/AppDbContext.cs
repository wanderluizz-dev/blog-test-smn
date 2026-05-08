using Microsoft.EntityFrameworkCore;
using BlogTestSmn.Models;

namespace BlogTestSmn.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Definição das entidades BlogPost e Comment e sua relação no banco de dados
    public DbSet<BlogPost> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }
}