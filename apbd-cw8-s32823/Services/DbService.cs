using apbd_cw8_s32823.Data;
using apbd_cw8_s32823.DTOs;
using apbd_cw8_s32823.Entities;
using apbd_cw8_s32823.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw8_s32823.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _dbContext;

    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<PCResponseDto>> GetAllPCsAsync()
    {
        return await _dbContext.PCs
            .Select(p => new PCResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            }).ToListAsync();
    }

    public async Task<PCWithComponentsResponseDto> GetPCWithComponentsByIdAsync(int id)
    {
        var res = await _dbContext.PCs
            .Where(p => p.Id == id)
            .Select(p => new PCWithComponentsResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock,
                Components = p.PCComponents.Select(pc => new PCComponentDto
                {
                    Amount = pc.Amount,
                    Component = new ComponentDto
                    {
                        Code = pc.Component.Code,
                        Name = pc.Component.Name,
                        Description = pc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pc.Component.ComponentManufacturer.Id,
                            Abbreviation = pc.Component.ComponentManufacturer.Abbreviation,
                            FullName = pc.Component.ComponentManufacturer.FullName,
                            FoundationDate = pc.Component.ComponentManufacturer.FoundationDate
                        },
                        Type = new TypeDto
                        {
                            Id = pc.Component.ComponentType.Id,
                            Abbreviation = pc.Component.ComponentType.Abbreviation,
                            Name = pc.Component.ComponentType.Name
                        }
                    }
                })
            }).FirstOrDefaultAsync();

        if (res == null)
        {
            throw new NotFoundException();
        }

        return res;
    }

    public async Task<PCResponseDto> AddPCAsync(PCRequestDto request)
    {
        var pc = new PC()
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };
        
        await _dbContext.AddAsync(pc);
        await _dbContext.SaveChangesAsync();

        return new PCResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdatePCAsync(int id, PCRequestDto request)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(e => e.Id == id);
        
        if (pc == null)
        {
            throw new NotFoundException();
        }

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;
        
        await _dbContext.SaveChangesAsync();
    }

    public async Task RemovePCByIdAsync(int id)
    {
        var affectedRows = await _dbContext.PCs.Where(e => e.Id == id).ExecuteDeleteAsync();
        
        if (affectedRows == 0)
        {
            throw new NotFoundException();
        }
    }
}