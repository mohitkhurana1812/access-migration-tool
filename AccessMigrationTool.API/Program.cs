using AccessMigrationTool.API.Middleware;
using AccessMigrationTool.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Access Migration Tool API",
        Version = "v1",
        Description = "API for migrating MS Access/CSV data to SQL Server"
    });
});

builder.Services.AddScoped<ISchemaDetectorService, SchemaDetectorService>();
builder.Services.AddScoped<IDataValidatorService, DataValidatorService>();
builder.Services.AddScoped<ISqlGeneratorService, SqlGeneratorService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();