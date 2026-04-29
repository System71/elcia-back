using PdfApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Ajout des controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Ton service
builder.Services.AddScoped<PdfService>();

var app = builder.Build();

// Swagger en dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Active CORS
app.UseCors("AllowAll");

// IMPORTANT : activer les controllers
app.MapControllers();

app.Run();