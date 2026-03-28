using Livraria.Models;
using Livraria.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<BookService>();

builder.Services.AddSingleton<List<Book>>(new List<Book>
    {
        new Book { Id = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), Title = "O Senhor dos Anéis", Author = "J.R.R. Tolkien", Genre = "Fantasia", Stock = 15, Price = 89.90m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"), Title = "Duna", Author = "Frank Herbert", Genre = "Ficção Científica", Stock = 8, Price = 64.50m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012"), Title = "O Iluminado", Author = "Stephen King", Genre = "Terror", Stock = 5, Price = 55.00m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123"), Title = "Sherlock Holmes: Um Estudo em Vermelho", Author = "Arthur Conan Doyle", Genre = "Suspense", Stock = 20, Price = 39.90m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"), Title = "Orgulho e Preconceito", Author = "Jane Austen", Genre = "Romance", Stock = 12, Price = 45.00m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("f6a7b8c9-d0e1-2345-fabc-456789012345"), Title = "A Culpa é das Estrelas", Author = "John Green", Genre = "Drama", Stock = 25, Price = 34.90m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("a7b8c9d0-e1f2-3456-abcd-567890123456"), Title = "1984", Author = "George Orwell", Genre = "Distopia", Stock = 30, Price = 42.00m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("b8c9d0e1-f2a3-4567-bcde-678901234567"), Title = "O Hobbit", Author = "J.R.R. Tolkien", Genre = "Aventura", Stock = 18, Price = 59.90m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("c9d0e1f2-a3b4-5678-cdef-789012345678"), Title = "Steve Jobs", Author = "Walter Isaacson", Genre = "Biografia", Stock = 7, Price = 79.90m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
        new Book { Id = Guid.Parse("d0e1f2a3-b4c5-6789-defa-890123456789"), Title = "O Poder do Hábito", Author = "Charles Duhigg", Genre = "Autoajuda", Stock = 40, Price = 49.90m, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
    });

builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();