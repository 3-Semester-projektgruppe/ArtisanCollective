using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.RestAPI.Controllers
{
    [Route("Controller")]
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
            var res = _OrderLogic.SaveOrderToDB(orderToSave);
            if(res != null)
            {
                return Ok();
            }
        }
        [HttpGet]
        public IActionResult GetAllOrders() //#TODO
        {
            return Ok();
        }
    }
}
