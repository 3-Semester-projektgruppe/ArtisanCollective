
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.BusinessLogic;
using Microsoft.AspNetCore.Mvc;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.RestAPI.ModelConvert;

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
    public IActionResult InsertSeller([FromBody] SellerDTO sellerDTO)
    {
        if (sellerDTO == null)
            return BadRequest("No data received");
        Seller seller = SellerDTOConvert.GetSeller(sellerDTO);
        if (seller == null)
        {
            return BadRequest("No data received");
        }
        bool success = sellerLogic.InsertSellerToDataBase(seller);

        if (success)
            return Ok("Seller inserted");

        return StatusCode(500, "Something went wrong");
    }
}