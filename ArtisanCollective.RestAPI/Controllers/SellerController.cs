using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.RestAPI.ModelConvert;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.RestAPI.Controllers;

[Route("[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly ISellerLogic _sellerLogic;

    public ProductController(ISellerLogic sellerLogic)
    {
        this._sellerLogic = sellerLogic; 
    }

    [HttpPost]
    public IActionResult InsertSeller([FromBody] Product sellerToInsert)
    {
       
        if (sellerToInsert == null)
            return BadRequest("No data received");
        //Product seller = SellerDTOConvert.GetSeller(sellerDTO);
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
        SellerDTO? sellerDTOToReturn = null;//_sellerLogic.GetSellerByID(id);
        if(sellerDTOToReturn == null)
        {
            return StatusCode(500, "Something went wrong");
        }

        return sellerDTOToReturn;
        
    }
}