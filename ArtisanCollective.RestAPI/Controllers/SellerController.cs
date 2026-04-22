using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.RestAPI.ModelConvert;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.RestAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class SellersController : ControllerBase
{
    private readonly ISellerLogic _sellerLogic;

    public SellersController(ISellerLogic sellerLogic)
    {
        this._sellerLogic = sellerLogic; 
    }

    [HttpPost("createSeller")]
    public IActionResult InsertSeller([FromBody] Seller sellerToInsert)
    {
       
        if (sellerToInsert == null)
            return BadRequest("No data received");
        //Seller seller = SellerDTOConvert.GetSeller(sellerDTO);
        if (_sellerLogic.InsertSellerToDataBase(sellerToInsert))
        {
            return Ok();
        }
        return StatusCode(500, "Something went wrong"); //return actual status code depending on success
    }

    [HttpGet]
    [Route("{id}")]
    public ActionResult<SellerDTO?> GetSellerByID(int id)
    {
        SellerDTO? sellerDTOToReturn = _sellerLogic.GetSellerByID(id);
        if(sellerDTOToReturn == null)
        {
            return StatusCode(500, "Something went wrong");
        }

        return sellerDTOToReturn;
        
    }
}