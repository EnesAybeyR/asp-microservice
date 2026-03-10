using System;
using PlatformService.Models;

namespace PlatformService.Data;

public class PlatformRepo : IPlatformRepo
{
    private readonly AppDbContext _ctx;

    public PlatformRepo(AppDbContext ctx)
    {
        _ctx = ctx;
    }
    public void CreatePlatform(Platform plat)
    {
        if(plat.Equals == null)
        {
            throw new ArgumentNullException(nameof(plat));
        }
        _ctx.Add(plat);
       
    }

    public IEnumerable<Platform> GetAllPlatforms()
    {
        return _ctx.Platforms.ToList();
    }

    public Platform GetPlatformById(int id)
    {
        Platform plat = _ctx.Platforms.FirstOrDefault(p => p.Id == id);
        if(plat == null)
        {
             throw new ArgumentNullException();
        }
        return plat;
    }

    public bool SaveChanges()
    {
       return (_ctx.SaveChanges() >= 0);
    }
}
