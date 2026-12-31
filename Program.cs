using core.Interfaces;
using core.Midleware;
using core.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddNut();
builder.Services.AddActiveUser();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // הוספת כפתור Authorize בממשק Swagger, כדי לשלוח טוקן Bearer בקלות
    c.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT Authorization header using the Bearer scheme."
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = NutTokenService.GetTokenValidationParameters();
    });

builder.Services.AddAuthorization(cfg =>
{
    cfg.AddPolicy("Admin", policy => policy.RequireClaim("type", "Admin"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseErrorHandling(); // מידלוור ראשון — תופס חריגות מכל המידלוורים והקונטרולרים שאחריו
app.UseHttpsRedirection();
app.UseDefaultFiles();   // מגיש wwwroot/index.html בכתובת השורש
app.UseStaticFiles();    // מגיש את קבצי ה-UI המינימלי
app.UsestoreClosed(); // שימוש במידלוור לבדיקת מצב החנות

app.UseAuthentication(); // חייב לבוא לפני UseAuthorization — קורא ומפענח את ה-JWT
app.UseAuthorization();

app.MapControllers();

app.Run();
