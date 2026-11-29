using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CryptoExchange.Data; 

public class DataBaseFactory : IDesignTimeDbContextFactory<DataBase>
{
    public DataBase CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DataBase>();

           var connectionString = "Host=localhost;Port=7777;Database=myname;Username=postgres;Password=postgres";
        
        optionsBuilder.UseNpgsql(connectionString);

        return new DataBase(optionsBuilder.Options);
    }
}