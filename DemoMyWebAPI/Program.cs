var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<DemoMyWebAPI.CustomMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();

//Middleware in a Web APPLICATION
//Request → Middleware 1 → Middleware 2 → Controller → Response
//Common Built-in Middleware in ASP.NET Core Web APP
    //Authentication
    //Authorization
    //Logging
    //Routing

//Steps for implementing Middleware in ASP.NET :
//Step 1: Create a Middleware class
//Step 2: Registering Middleware 
