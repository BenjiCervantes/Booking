namespace Tarker.Booking.Application.DataBase.User.Queries.GetAllUsers
{
    public interface IGetAllUsersQuery
    {
        Task<List<GetAllUsersModel>> Execute();
    }
}
