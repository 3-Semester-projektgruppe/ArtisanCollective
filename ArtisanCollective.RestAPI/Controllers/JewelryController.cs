using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.RestAPI.DTO;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.RestAPI.Controllers;

[Route("[controller]")]
[ApiController]
public class JewelryController : ControllerBase
{
    private readonly IJewelryLogic _jewelryLogic;

    public JewelryController(IJewelryLogic jewelryLogic)
    {
        _jewelryLogic = jewelryLogic;
    }

    // GET: jewelry
    [HttpGet]
    public ActionResult<IEnumerable<JewelryDTO>> GetAllJewelry()
    {
        IEnumerable<JewelryDTO?>? allJewelry = _jewelryLogic.GetAllJewelries();
        if (allJewelry != null)
        {
            return Ok(allJewelry);
        }
        return NoContent();
    }

    // GET: jewelry/5
    [HttpGet]
    [Route("{id}")]
    public ActionResult<JewelryDTO> GetJewelryById(int id)
    {
        JewelryDTO? jewelry = _jewelryLogic.GetJewelryById(id);
        if (jewelry != null)
        {
            return Ok(jewelry);
        }
        return NotFound();
    }
    [HttpGet]
    [Route("checkstock/{id}")]
    public ActionResult<bool> CheckStock(int id, int quantity)
    {
        bool inStock = _jewelryLogic.CheckStock(id, quantity);
        return Ok(inStock);
    }
    [HttpPost]
    [Route("reducestock")]
    public ActionResult<bool> ReduceStock(int jewelryId, int quantity)
    {
        bool result = _jewelryLogic.ReduceStock(jewelryId, quantity);
        if (result)
        {
            return Ok(result);
        }
        return BadRequest("Kunne ikke reducere lagerbeholdning");
    }
}