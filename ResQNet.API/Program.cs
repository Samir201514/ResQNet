using DotNetEnv;
using ReliefGrid.Mapper;
using ResQNet.BLL;
using ResQNet.DAL.EF;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddBusinessLogic(
    builder.Configuration.GetConnectionString("DefaultConnection")!
);

//Remove if auto mapper not required
builder.Services.AddAutoMapper(cfg => { }, typeof(UserMapper).Assembly);


builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// TODO: Integrate Member 1's authentication and organization context.
// builder.Services.AddScoped<IOrganizationContext, OrganizationContext>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.UseSession();

app.Run();