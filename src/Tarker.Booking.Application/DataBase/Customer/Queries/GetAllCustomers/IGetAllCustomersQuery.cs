namespace Tarker.Booking.Application.DataBase.Customer.Queries.GetAllCustomers
{
    public interface IGetAllCustomersQuery
    {
        Task<List<GetAllCustomersModel>> Execute();
    }
}
