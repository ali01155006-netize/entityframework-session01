using Microsoft.EntityFrameworkCore;
using ReadMoreBooks.Data;
using ReadMoreBooks.Entities;


namespace ReadMoreBooks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EF CORE
            using var context = new BookStoreContext();
            context.Database.EnsureCreated();

            // ---------- إضافة بيانات (مرة واحدة بس) ----------
            if (!context.Books.Any())
            {
                var authors = new List<Author>
                {
                    new Author { FirstName = "Naguib", LastName = "Mahfouz", Email = "naguib@example.com",
                                 Biography = "Egyptian writer, Nobel Prize in Literature 1988.",
                                 DateOfBirth = new DateTime(1911, 12, 11) },
                    new Author { FirstName = "Taha", LastName = "Hussein", Email = "taha@example.com",
                                 Biography = "Egyptian writer and intellectual.",
                                 DateOfBirth = new DateTime(1889, 11, 14) },
                    new Author { FirstName = "Ahmed", LastName = "Khaled Tawfik", Email = "ahmed@example.com",
                                 Biography = null,
                                 DateOfBirth = new DateTime(1962, 6, 10) }
                };

                var categories = new List<Category>
                {
                    new Category { Name = "Novel", Description = "Fiction novels", IsActive = true },
                    new Category { Name = "Autobiography", Description = "Life stories", IsActive = true },
                    new Category { Name = "Horror", Description = null, IsActive = false }
                };

                context.Authors.AddRange(authors);
                context.Categories.AddRange(categories);

                var books = new List<Book>
                {
                    new Book { Title = "Midaq Alley", ISBN = "9789774248344", Price = 150.50m,
                               NumberOfPages = 280, PublishedYear = 1947, IsInStock = true,
                               Author = authors[0], Category = categories[0] },
                    new Book { Title = "Palace Walk", ISBN = "9789774248351", Price = 220.00m,
                               NumberOfPages = 500, PublishedYear = 1956, IsInStock = true,
                               Author = authors[0], Category = categories[0] },
                    new Book { Title = "Al-Ayyam", ISBN = "9789774248368", Price = 120.75m,
                               NumberOfPages = 350, PublishedYear = 1929, IsInStock = false,
                               Author = authors[1], Category = categories[1] },
                    new Book { Title = "Utopia", ISBN = "9789774248375", Price = 99.99m,
                               NumberOfPages = 200, PublishedYear = 2008, IsInStock = true,
                               Author = authors[2], Category = categories[0] }
                };

                context.Books.AddRange(books);
                context.SaveChanges();
                Console.WriteLine("Sample data inserted.\n");
            }

            // ---------- 1) كل الكتب ----------
            Console.WriteLine("=== All Books ===");
            foreach (var b in context.Books.ToList())
                Console.WriteLine($"{b.BookId} - {b.Title} - {b.Price}");

            // ---------- 2) كتاب بالـ ID ----------
            Console.WriteLine("\n=== Book with Id = 1 ===");
            var book = context.Books.Find(1);
            if (book != null)
                Console.WriteLine($"{book.Title} ({book.PublishedYear})");

            // ---------- 3) كل المؤلفين ----------
            Console.WriteLine("\n=== All Authors ===");
            foreach (var a in context.Authors.ToList())
                Console.WriteLine($"{a.AuthorId} - {a.FullName} - {a.DateOfBirth:yyyy-MM-dd}");

            // ---------- 4) كل التصنيفات ----------
            Console.WriteLine("\n=== All Categories ===");
            foreach (var c in context.Categories.ToList())
                Console.WriteLine($"{c.CategoryId} - {c.Name} - Active: {c.IsActive}");

            // ---------- 5) الكتب مع المؤلف والتصنيف (Include) ----------
            Console.WriteLine("\n=== Books with Author and Category ===");
            var booksFull = context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToList();

            foreach (var b in booksFull)
                Console.WriteLine($"{b.Title} | by {b.Author.FullName} | {b.Category.Name} | In stock: {b.IsInStock}");
            #endregion
        }
    }
}