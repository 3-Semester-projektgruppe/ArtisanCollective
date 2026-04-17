using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.Tests;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.RestAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class SellerController : ControllerBase
{
    private readonly ISellerLogic sellerLogic;

    public SellerController(ISellerLogic sellerLogic)
    {
        this.sellerLogic = sellerLogic; 
    }

    [HttpPost("InsertSeller")]
    public IActionResult InsertSeller([FromBody] Seller seller)
    {
        if (seller == null)
            return BadRequest("No data received");
        bool success = sellerLogic.InsertSellerToDataBase(seller);

        if (success)
            return Ok("Seller inserted");

        return StatusCode(500, "Something went wrong");
    }
}