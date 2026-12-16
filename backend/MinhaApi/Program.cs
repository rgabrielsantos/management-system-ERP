using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;
using MinhaApi.Repositories;
using MinhaApi.Services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MinhaApi.Hubs;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is missing. Configure it with .NET User Secrets for local development.");

if (args.Contains("--bootstrap-admin", StringComparer.OrdinalIgnoreCase))
{
    await BootstrapUsuario.ExecutarAsync(connectionString);
    return;
}

QuestPDF.Settings.License = LicenseType.Community;

var jwtKey = builder.Configuration["Jwt:Key"] ?? "";
if (jwtKey.Length < 32)
    throw new InvalidOperationException("Jwt:Key precisa ter pelo menos 32 caracteres.");

builder.Services
  .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options =>
  {
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true
    };

    // SignalR (WebSocket) não consegue mandar o header Authorization:
    // o token vai na query string, só para o hub de vendas.
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/vendas"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
  });
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cole apenas o token, sem a palavra Bearer."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(
                  "http://localhost:5173", "http://127.0.0.1:5173",
                  "http://localhost:5174", "http://127.0.0.1:5174")   // portas do Vite
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              // sem isso o front não lê o nome do arquivo baixado (Excel/PDF)
              .WithExposedHeaders("Content-Disposition");
    });
});


// ✅ Registra o Repository
builder.Services.AddScoped<
    IProdutoRepository,
    ProdutoRepository>();
builder.Services.AddScoped<
    IClienteRepository,
    ClienteRepository>();
builder.Services.AddScoped<
    IVendaRepository,
    VendaRepository>();
builder.Services.AddScoped<
    IFornecedorRepository,
    FornecedorRepository>();
builder.Services.AddScoped<
    IDepartamentoRepository,
    DepartamentoRepository>();
builder.Services.AddScoped<
    IFuncionarioRepository,
    FuncionarioRepository>();
builder.Services.AddScoped<
    IDashboardRepository,
    DashboardRepository>();
builder.Services.AddScoped<
    IEnderecoRepository,
    EnderecoRepository>();

// ✅ Registra a Service
builder.Services.AddScoped<
    IProdutoService,
    ProdutoService>();
builder.Services.AddScoped<
    IClienteService,
    ClienteService>();
builder.Services.AddScoped<
    ITipoService,
    TipoService>();
builder.Services.AddScoped<
    IVendaService,
    VendaService>();
builder.Services.AddScoped<
    IFornecedorService,
    FornecedorService>();
builder.Services.AddScoped<
    IDepartamentoService,
    DepartamentoService>();
builder.Services.AddScoped<
    IFuncionarioService,
    FuncionarioService>();
builder.Services.AddScoped<
    IDashboardService,
    DashboardService>();
builder.Services.AddScoped<
    IEnderecoService,
    EnderecoService>();

// Busca de CEP (ViaCEP com BrasilAPI de reserva), com cache em memória.
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<ICepService, CepService>(http =>
{
    http.Timeout = TimeSpan.FromSeconds(5);
    http.DefaultRequestHeaders.UserAgent.ParseAdd("SistemaGestao/1.0");
});
builder.Services.AddSingleton<LocalImageStorage>();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddSingleton<IEmailService, EmailService>();
// Fila de e-mails enviada em segundo plano, com novas tentativas (comprovante de venda)
builder.Services.AddSingleton<FilaEmail>();
builder.Services.AddSingleton<IFilaEmail>(sp => sp.GetRequiredService<FilaEmail>());
builder.Services.AddHostedService<EnvioEmailWorker>();
builder.Services.AddSingleton<IPdfService, PdfService>();
builder.Services.AddSingleton<IExportService, ExportService>();
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseDefaultFiles();                
app.UseStaticFiles();
app.UseAuthentication();  // 1º quem é você?
app.UseAuthorization();   // 2º você pode entrar?
app.MapControllers();
app.MapHub<VendasHub>("/hubs/vendas");
app.MapFallbackToFile("index.html");  
app.Run();
