
using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.DataAccess.DatabaseAccess;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddScoped<ISellerLogic, SellerLogic>();
//builder.Services.AddScoped<ISellerAccess, SellerAccess>();
builder.Services.AddScoped<IProductLogic, ProductLogic>();
builder.Services.AddScoped<IProductAccess, ProductAccess>();
builder.Services.AddScoped <IOrderLogic, OrderLogic>();
builder.Services.AddScoped<IOrderAccess, OrderAccess>();
builder.Services.AddScoped<IJewelryLogic, JewelryLogic>();
builder.Services.AddScoped<IJewelryAccess, JewelryAccess>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
});

//builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//}
//app.MapOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapSwagger();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("v1/swagger.json", "SellerAPI V1");
    
});

app.Run();

//using Microsoft.Extensions.Configuration;
//using System.Data.SqlClient;
//using System.Data;
//using Microsoft.Data.SqlClient;
//using static DatabaseAccess.ConfigurationHelper;

//// Get an IConfiguration object
//IConfiguration inConfig = GetIConfigurationRoot();

//Console.WriteLine("Connects to database");
//TryConnect try1 = new TryConnect();
//List<ConnectionState>? connStates = null;
//try {
//    connStates = try1.TryConnection(inConfig);
//}
//catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException) {
//    Console.WriteLine(ex.Message);
//}

//if (connStates is not null) {
//    foreach (ConnectionState connStat in connStates) {
//        Console.WriteLine("Connection state was : " + connStat);
//    }
//} else {
//    Console.WriteLine("Error: No connection established");
//}