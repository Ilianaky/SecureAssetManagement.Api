
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureAssetManagement.Api.Models;
using SecureAssetManagement.Api.Data;
using SecureAssetManagement.Api.Contracts.Requests;
using SecureAssetManagement.Api.Contracts.Responses;

namespace SecureAssetManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AssetsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AssetResponse>> GetAssetById(int id)
    {
        var asset = await _context.Assets
            .FirstOrDefaultAsync(a => a.Id == id);

        if (asset == null)
        {
            return NotFound();
        }

        return Ok(ToResponse(asset));
    }

    [HttpPost]
    public async Task<ActionResult<AssetResponse>> CreateAsset(
        CreateAssetRequest request)
    {
        var assetTag = request.AssetTag.Trim();
        var serialNumber = request.SerialNumber.Trim();

        // Check for duplicate AssetTag
        if (await _context.Assets.AnyAsync(a =>
            a.AssetTag.ToLower() == assetTag.ToLower()))
        {
            return Conflict(new
            {
                message = "An asset with this AssetTag already exists."
            });
        }

        // Check for duplicate SerialNumber
        if (await _context.Assets.AnyAsync(a =>
            a.SerialNumber.ToLower() == serialNumber.ToLower()))
        {
            return Conflict(new
            {
                message = "An asset with this SerialNumber already exists."
            });
        }

        // Map Request to internal Asset model
        var asset = new Asset
        {
            Name = request.Name.Trim(),
            AssetTag = assetTag,
            AssetType = request.AssetType.Trim(),
            SerialNumber = serialNumber,
            OperatingSystem = request.OperatingSystem?.Trim(),
            Owner = request.Owner.Trim(),
            Department = request.Department.Trim(),
            PurchaseDate = request.PurchaseDate!.Value,
            IsActive = true
        };

        _context.Assets.Add(asset);

        await _context.SaveChangesAsync();

        var response = ToResponse(asset);

        return CreatedAtAction(
            nameof(GetAssetById),
            new { id = asset.Id },
            response
        );
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsset(int id)
    {
        var asset = await _context.Assets
            .FirstOrDefaultAsync(a => a.Id == id);

        if (asset == null)
        {
            return NotFound();
        }

        _context.Assets.Remove(asset);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AssetResponse>> UpdateAsset(
        int id,
        UpdateAssetRequest request)
    {
        var asset = await _context.Assets
            .FirstOrDefaultAsync(a => a.Id == id);

        if (asset == null)
        {
            return NotFound();
        }

        var assetTag = request.AssetTag.Trim();
        var serialNumber = request.SerialNumber.Trim();

        // Check for duplicate AssetTag, excluding the current asset
        if (await _context.Assets.AnyAsync(a =>
            a.Id != id &&
            a.AssetTag.ToLower() == assetTag.ToLower()))
        {
            return Conflict(new
            {
                message = "Another asset with this AssetTag already exists."
            });
        }

        // Check for duplicate SerialNumber, excluding the current asset
        if (await _context.Assets.AnyAsync(a =>
            a.Id != id &&
            a.SerialNumber.ToLower() == serialNumber.ToLower()))
        {
            return Conflict(new
            {
                message = "Another asset with this SerialNumber already exists."
            });
        }

        // Update asset properties
        asset.Name = request.Name.Trim();
        asset.AssetTag = assetTag;
        asset.AssetType = request.AssetType.Trim();
        asset.SerialNumber = serialNumber;
        asset.OperatingSystem = request.OperatingSystem?.Trim();
        asset.Owner = request.Owner.Trim();
        asset.Department = request.Department.Trim();
        asset.PurchaseDate = request.PurchaseDate!.Value;
        asset.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return Ok(ToResponse(asset));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AssetResponse>>> GetAllAssets()
    {
        var assets = await _context.Assets.ToListAsync();

        var response = assets.Select(ToResponse).ToList();

        return Ok(response);
    }

    // Map internal Asset model to API Response
    private static AssetResponse ToResponse(Asset asset)
    {
        return new AssetResponse
        {
            Id = asset.Id,
            Name = asset.Name,
            AssetTag = asset.AssetTag,
            AssetType = asset.AssetType,
            SerialNumber = asset.SerialNumber,
            OperatingSystem = asset.OperatingSystem,
            Owner = asset.Owner,
            Department = asset.Department,
            PurchaseDate = asset.PurchaseDate,
            IsActive = asset.IsActive
        };
    }
}
