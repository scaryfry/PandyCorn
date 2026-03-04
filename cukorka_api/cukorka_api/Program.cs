using cukorka_api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<SugarDbContext>(options => options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=cukorka;Trusted_Connection=True;MultipleActiveResultSets=true"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/getAll", (SugarDbContext dbContext) => { return dbContext.Products.ToList(); });

app.MapGet("/get/{id:int}", (SugarDbContext dbContext, int id) => { return dbContext.Products.Single(p => p.Id == id); });

app.MapPost("/post", (SugarDbContext dbContext, Product product) =>
{
    dbContext.Products.Add(product);
    dbContext.SaveChanges();
});
app.MapPut("/update/{id:int}", (SugarDbContext dbContext, Product product, int id) =>
{
    var s = dbContext.Products.Single(p => p.Id == id);
    if (s != null)
    {
        s.Name = product.Name;
        s.Price = product.Price;
        s.Stock = product.Stock;
        dbContext.Products.Update(s);
        dbContext.SaveChanges();
    }
    return;
});
app.MapDelete("/delete/{id:int}", (SugarDbContext dbContext, int id) =>
{
    var s = dbContext.Products.Single(p => p.Id == id);
    if (s != null)
    {
        dbContext.Products.Remove(s);
        dbContext.SaveChanges();
    }
});
app.MapGet("/mostExpensive", (SugarDbContext dbContext) =>
{
    return dbContext.Products.OrderByDescending(x => x.Price).First();
});
app.Map("/smallestStock", (SugarDbContext dbContext) =>
{
    return dbContext.Products.OrderBy(x => x.Stock).FirstOrDefault();
});


app.UseHttpsRedirection();

app.Run();
