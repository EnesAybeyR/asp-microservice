using System;
using System.Diagnostics;
using PlatformService.Models;

namespace PlatformService.Data;

public class PrepDb
{
    public static void PrepPopulation(IApplicationBuilder app)
    {
        using(var serviceScope = app.ApplicationServices.CreateScope())
        {
            SeedData(serviceScope.ServiceProvider.GetService<AppDbContext>());
        }
    }
    private static void SeedData(AppDbContext ctx)
    {
        if (ctx == null) 
        {
        Console.WriteLine("Error: DbContext is null!");
        return;
        }
        if (!ctx.Platforms.Any())
        {
            Console.WriteLine("Seeding Data");
            ctx.Platforms.AddRange(
                new Platform()
                {
                    Name="Dotnet",
                    Cost="Free",
                    Publisher="Microsoft"
                },new Platform()
                {
                    Name="Docker",
                    Cost="Free",
                    Publisher="Docker Inc."
                }
            );

            ctx.SaveChanges();
        }
        else
        {
            Console.WriteLine("We already have data");
            
        }
        
    }
}
