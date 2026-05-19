using System;
using System.Collections.Generic;
using Library.Models;
using Library.Forms;

namespace Library.Services
{
    public interface ICatalogService
    {
        IEnumerable<Book> GetAll();
        Book Get(Guid id);
        void Add(Book book);
        void Update(Book book);
        void Delete(Guid id);
    }
}
