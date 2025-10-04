using prjAPI4.Data;
using prjAPI4.Models.catEmpleados;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//CREA UNA SOLA INSTANCIA DE LA CLASE DATA PARA QUE PUEDA SER ACCEDIDA DESDE CUALQUIER CONTROLADOR

builder.Services.AddSingleton<clsCatEmpleadosData>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPoliticas", builder =>
    {
        builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});


var app = builder.Build();

// Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseCors("NuevaPoliticas");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

