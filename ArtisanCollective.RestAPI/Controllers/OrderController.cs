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



        [HttpPost]
        public IActionResult PostOrderToDB(Order orderToSave)
        {
            var res = _OrderLogic.InsertOrderIntoDB(orderToSave);
            if(res == null)
            {
                return BadRequest();
            }
            return Ok();
        }
        [HttpGet]
        public IActionResult GetAllOrders() 
        {
            return Ok(_OrderLogic.GetAllOrders());
        }

        [HttpGet]
        [Route("{id}")]
        public ActionResult<Order?> GetOrderByID(int id)
        {
            var res = _OrderLogic.GetOrderByID(id);
            return Ok(res);
        
        }

        [HttpGet]
        [Route("customer/{customerId}")]
        public IActionResult GetOrdersByCustomerId(int customerId)  // ← ny
        {
            return Ok(_OrderLogic.GetOrdersByCustomerId(customerId));
        }

        [HttpGet]
        [Route("seller/{sellerId}")]
        public IActionResult GetOrdersBySellerId(int sellerId)      // ← ny
        {
            return Ok(_OrderLogic.GetOrdersBySellerId(sellerId));
        }

    }
}
                                                                                                                                            