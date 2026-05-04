using Microsoft.AspNetCore.Mvc;
using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.RestAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderLogic _OrderLogic;
        public OrderController(IOrderLogic orderLogic)
        {
            _OrderLogic = orderLogic;
        }



        //[HttpPost]
        //public IActionResult PostOrderToDB(Order orderToSave)
        //{
        //    var res = _OrderLogic.InsertOrderIntoDB(orderToSave);
        //    if(res == null)
        //    {
        //        return BadRequest();
        //    }
        //    return Ok();
        //}
        [HttpPost]
        public IActionResult PostOrderToDB([FromBody] Order orderToSave)
        {
            if (orderToSave == null)
                return BadRequest("Ingen ordredata modtaget");

            bool success = _OrderLogic.InsertOrderIntoDB(orderToSave);
            if (!success)
                return Conflict("Produktet er udsolgt");

            return Ok();
        }

        [HttpGet]
        public IActionResult GetAllOrders() 
        {
            return Ok(_OrderLogic.GetAllOrders());
        }
    }
}
