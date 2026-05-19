using System;
using System.Collections.Generic;
using System.Linq;
using Library.Models;

namespace Library.Services
{
    public class UserService : IUserService
    {
        private List<User> _users = new List<User>();
        private int _nextId = 1;

        public UserService()
        {
            _users.Add(new User { Id = _nextId++, FullName = "Radu Nistor", Email = "radu@example.com", Username = "radu", Role = "Cititor" });
            _users.Add(new User { Id = _nextId++, FullName = "Ana Popesscu", Email = "ana@example.com", Username = "ana", Role = "Admin" });
        }

        public IEnumerable<User> GetAll() => _users.ToList();
        public User Get(int id) => _users.FirstOrDefault(u => u.Id == id);
        public void Add(User user) { user.Id = _nextId++; _users.Add(user); }
        public void Update(User user)
        {
            var idx = _users.FindIndex(u => u.Id == user.Id);
            if (idx >= 0) _users[idx] = user;
        }
        public void Delete(int id)
        {
            var u = _users.FirstOrDefault(x => x.Id == id);
            if (u != null) _users.Remove(u);
        }
    }
}
