namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public interface IOrderLogic
    {
        bool InsertOrderIntoDB(Order orderToSave);
    }
}
