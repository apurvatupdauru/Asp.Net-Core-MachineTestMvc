using MachineTestMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace MachineTestMvc.Data
{
    public class MachineTestMvcDbContext:DbContext
    {
        
             public MachineTestMvcDbContext(DbContextOptions<MachineTestMvcDbContext> options) : base(options)
        {

        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
    

