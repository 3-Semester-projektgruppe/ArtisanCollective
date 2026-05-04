using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.DataAccess.DatabaseAccess;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public class OrderLogic : IOrderLogic
    {
        private readonly IOrderAccess _OrderAccess;
        private readonly IProductAccess _ProductAccess;
        public OrderLogic(IOrderAccess orderAccess, IProductAccess productAccess)
        {
            _OrderAccess = orderAccess;
            _ProductAccess = productAccess;
        }

        public IEnumerable<Order> GetAllOrders()
        {
            return _OrderAccess.getAllOrders();
        }

        //public bool InsertOrderIntoDB(Order orderToSave)
        //{
        //    return _OrderAccess.CreateOrder(orderToSave) > 0;
        //}

        public bool InsertOrderIntoDB(Order orderToSave)
        {
            // 1. checker lagerbeholdning for product
            Product? product = _ProductAccess.GetProductById(orderToSave.ProductNO.Value);
            if (product == null || product.Quantity <= 0)
                return false; // Product not found or out of stock

            // 2. Opret order i databasen
            orderToSave.Price = CalculatePrice(orderToSave);
            bool orderCreated = _OrderAccess.CreateOrder(orderToSave) > 0;
            if (!orderCreated)
                return false; // Failed to create order

            // 3. Opdater product lagerbeholdning
            product.Quantity -= 1;
            return _ProductAccess.UpdateProduct(product);
        }

        private bool isProductAvailable(Product productToCheck)
        {
            return true;
        }

        //#TODO
        //Mock CalculatePrice v0.1
        private decimal CalculatePrice(Order order) 
        {
            return 500;
        }
    }
}
