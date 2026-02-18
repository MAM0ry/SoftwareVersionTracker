using Microsoft.EntityFrameworkCore;
using SoftwareVersionTracker.Collectors;
using SoftwareVersionTracker.Core.Interfaces;
using SoftwareVersionTracker.Core.Services;
using SoftwareVersionTracker.Infrastructure;
using SoftwareVersionTracker.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Добавляем контроллеры и Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Настраиваем базу данных PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Регистрируем репозитории
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductVersionRepository, ProductVersionRepository>();

// 4. Регистрируем сервис обработки данных
builder.Services.AddScoped<VersionDataService>();

// 5. Настраиваем HTTP клиенты для ВАШИХ 5 коллекторов
builder.Services.AddHttpClient(); // Общий HttpClient
builder.Services.AddHttpClient<RoundcubeCollector>();
builder.Services.AddHttpClient<AsteriskCollector>();
builder.Services.AddHttpClient<JoomlaCollector>();
builder.Services.AddHttpClient<PiholeCollector>();
builder.Services.AddHttpClient<HarborCollector>();

// 6. Регистрируем ВАШИ 5 коллекторов
builder.Services.AddScoped<IVersionCollector, RoundcubeCollector>();
builder.Services.AddScoped<IVersionCollector, AsteriskCollector>();
builder.Services.AddScoped<IVersionCollector, JoomlaCollector>();
builder.Services.AddScoped<IVersionCollector, PiholeCollector>();
builder.Services.AddScoped<IVersionCollector, HarborCollector>();

var app = builder.Build();

// 7. Настраиваем пайплайн
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// 8. Подключаем контроллеры
app.MapControllers();

// 9. Применяем миграции к базе данных
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!dbContext.Products.Any())
    {
        var products = new[]
        {
            new SoftwareVersionTracker.Core.Entities.Product
            {
                Name = "Roundcube",
                Vendor = "Roundcube Team",
                SourceUrl = "https://github.com/roundcube/roundcubemail",
                CreatedAt = DateTime.UtcNow
            },
            new SoftwareVersionTracker.Core.Entities.Product
            {
                Name = "Asterisk",
                Vendor = "Digium/Sangoma",
                SourceUrl = "https://github.com/asterisk/asterisk",
                CreatedAt = DateTime.UtcNow
            },
            new SoftwareVersionTracker.Core.Entities.Product
            {
                Name = "Joomla!",
                Vendor = "Joomla Project",
                SourceUrl = "https://github.com/joomla/joomla-cms",
                CreatedAt = DateTime.UtcNow
            },
            new SoftwareVersionTracker.Core.Entities.Product
            {
                Name = "Pi-hole",
                Vendor = "Pi-hole Team",
                SourceUrl = "https://github.com/pi-hole/pi-hole",
                CreatedAt = DateTime.UtcNow
            },
            new SoftwareVersionTracker.Core.Entities.Product
            {
                Name = "Harbor",
                Vendor = "VMware/CNCF",
                SourceUrl = "https://github.com/goharbor/harbor",
                CreatedAt = DateTime.UtcNow
            }
        };
        dbContext.Products.AddRange(products);
        await dbContext.SaveChangesAsync();
    }
}
// 10. Запускаем приложение
app.Run();