using ELF.LocalStore.Models;
using Microsoft.EntityFrameworkCore;

namespace ELF.LocalStore.Data;

public class LocalStoreContext(DbContextOptions<LocalStoreContext> options) : DbContext(options)
{
    public DbSet<LocalData> LocalData { get; set; }
}
