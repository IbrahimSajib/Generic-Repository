using GenericRepository.Data;
using GenericRepository.Models;
using GenericRepository.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DataContext>(opt => opt.UseInMemoryDatabase("GenericRepoDb"));
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DataContext>();
    context.Item.AddRange(
        new Item { Name = "Notebook", Price = 50 },
        new Item { Name = "Pen", Price = 5 }
    );
    context.Customer.AddRange(
        new Customer { Name = "Ibrahim", Mobile = "123456" },
        new Customer { Name = "Sajib", Mobile = "654321" }
    );
    context.Supplier.AddRange(
        new Supplier { Name = "Lorem", Mobile = "111111" },
        new Supplier { Name = "Ipsum", Mobile = "222222" }
    );
    context.SaveChanges();
}


app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});


app.Run();
