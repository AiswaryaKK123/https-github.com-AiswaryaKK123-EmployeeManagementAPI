//var builder = WebApplication.CreateBuilder(args);

//// Swagger configuration
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
//var app = builder.Build();

//// Configure the HTTP request pipelineif (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();




//app.Run();



var builder = WebApplication.CreateBuilder(args);

// Register Controllers
builder.Services.AddControllers(); 

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Map API Controllers
app.MapControllers();

app.Run();
