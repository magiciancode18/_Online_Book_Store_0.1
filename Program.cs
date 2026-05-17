using Backend.Data;
using Backend.Dto;
using Backend.Models;
using Backend.Repository;
using Backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(t=>t.UseSqlServer(builder.Configuration.GetConnectionString("MyCon")));
builder.Services.AddTransient<IUserRepository,UserRepository>();
builder.Services.AddTransient<IAuthorRepository,AuthorRepository>();
builder.Services.AddTransient<IBookRepository , BookRepository>();
builder.Services.AddTransient<ICartRepository , CartRepository>();
builder.Services.AddTransient<IOrderRepository , OrderRepository>();
builder.Services.AddTransient<IPaymentRepository , PaymentRepository>();
builder.Services.AddTransient<IUserService,UserService>();
builder.Services.AddTransient<IAuthorService,AuthorService>();
builder.Services.AddTransient<IBookService,BookService>();
builder.Services.AddTransient<ICartService , CartService>();
builder.Services.AddTransient<IOrderService , OrderService>();
builder.Services.AddTransient<IPaymentService , PaymentService>();
builder.Services.AddAutoMapper(typeof(Program).Assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

