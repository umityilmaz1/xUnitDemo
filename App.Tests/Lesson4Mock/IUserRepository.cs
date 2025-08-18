namespace App.Tests.Mock
{
    public interface IUserRepository
    {
        User GetById(Guid id);
        void Add(User user);
    }
}
