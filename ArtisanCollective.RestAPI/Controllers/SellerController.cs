using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.RestAPI.ModelConvert;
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
    public IActionResult InsertSeller([FromBody] SellerDTO sellerDTO)
    {
        if (sellerDTO == null)
            return BadRequest("No data received");
        if (sellerDTO == null)
            return BadRequest("No data received");
        Seller seller = SellerDTOConvert.GetSeller(sellerDTO);
        bool success = sellerLogic.InsertSellerToDataBase(seller);
        return StatusCode(500, "Something went wrong");
    }

    [HttpGet]
    [Route("{id}")]
    public ActionResult<SellerDTO?> GetSellerByID(int id)
    {
        SellerDTO? sellerDTOToReturn = sellerLogic.GetSellerByID(id);
        if(sellerDTOToReturn == null)
        {
            return StatusCode(500, "Something went wrong");
        }

        return sellerDTOToReturn;
        
    }
}