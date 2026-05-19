using System.Collections.Generic;
using Library.Models;

namespace Library.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        User Get(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }
}
