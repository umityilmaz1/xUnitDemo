namespace App.Tests.Mock
{
    public class UserService
    {
        //private readonly UserRepository _repo = new UserRepository(); // ❌ Kötü tasarım, mock örneğini veremeyiz
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;

        public User GetUser(Guid id) => _repo.GetById(id);

        public void CreateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name))
                throw new ArgumentException("User name cannot be empty");

            _repo.Add(user);
        }
    }
}
