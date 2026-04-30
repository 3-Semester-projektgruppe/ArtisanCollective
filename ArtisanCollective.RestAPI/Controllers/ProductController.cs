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
    private readonly IProductLogic _productLogic;

    public ProductController(IProductLogic productLogic)
    {
        _productLogic = productLogic;
    }

    [HttpPost]
    public IActionResult InsertProduct([FromBody] Product productToInsert )
    {
        if (productToInsert == null)
            return BadRequest("No data received");

        if (_productLogic.InsertProductToDataBase(productToInsert))
        {
            return Ok();
        }
        return StatusCode(500, "Something went wrong"); //return actual status code depending on success
    }
    
    
    [HttpGet]
    public IActionResult GetAllProducts() 
    {
        return Ok(_productLogic.GetAllProducts());
    }
    /*
    [HttpGet]
    [Route("{id}")]
    public ActionResult<ProductDTO?> GetProductByID(int id)
    {
        ProductDTO? prodcutDTOToReturn = _productLogic.GetProductByID(id);
        if (sellerDTOToReturn == null)
        {
            return StatusCode(500, "Something went wrong");
        }

        return productDTOToReturn;

    }
    */
    
}