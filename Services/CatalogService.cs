using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using Library.Models;

namespace Library.Services
{
    public class CatalogService : ICatalogService
    {
        private readonly List<Book> _books = new List<Book>();
        private readonly string _storagePath;

        public CatalogService()
        {
            // storage file next to executable
            _storagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "catalog.json");

            // try load existing catalog; if none, create sample data and save
            if (!LoadFromStorage())
            {
                // sample data
                _books.Add(new Book { Title = "Moromeții", Author = "Marin Preda", IsBorrowed = true, BorrowedBy = "Radu Nistor", DueDate = DateTime.Today.AddDays(3), Rating = 4.2 });
                _books.Add(new Book { Title = "Enigma Otiliei", Author = "G. Călinescu", IsBorrowed = true, BorrowedBy = "Ana Popesscu", DueDate = DateTime.Today.AddDays(7), Rating = 4.1 });
                _books.Add(new Book { Title = "Luceafărul", Author = "Mihai Eminescu", IsBorrowed = true, BorrowedBy = "Ion Pop", DueDate = DateTime.Today.AddDays(13), Rating = 4.6 });

                for (int i = 1; i <= 12; i++)
                {
                    _books.Add(new Book { Title = $"Carte {i}", Author = $"Autor {i}", Rating = 4.0 + (i % 5) * 0.1 });
                }

                SaveToStorage();
            }
        }

        private bool LoadFromStorage()
        {
            try
            {
                if (!File.Exists(_storagePath)) return false;
                var json = File.ReadAllText(_storagePath);
                var list = JsonSerializer.Deserialize<List<Book>>(json);
                if (list != null)
                {
                    _books.Clear();
                    _books.AddRange(list);
                    return true;
                }
            }
            catch { }
            return false;
        }

        private void SaveToStorage()
        {
            try
            {
                var opts = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_books, opts);
                File.WriteAllText(_storagePath, json);
            }
            catch { }
        }

        public IEnumerable<Book> GetAll() => _books.ToList();
        public Book Get(Guid id) => _books.FirstOrDefault(b => b.Id == id);
        public void Add(Book book)
        {
            _books.Add(book);
            SaveToStorage();
        }

        public void Update(Book book)
        {
            var idx = _books.FindIndex(b => b.Id == book.Id);
            if (idx >= 0) _books[idx] = book;
            SaveToStorage();
        }

        public void Delete(Guid id)
        {
            var b = _books.FirstOrDefault(x => x.Id == id);
            if (b != null) _books.Remove(b);
            SaveToStorage();
        }
    }
}
