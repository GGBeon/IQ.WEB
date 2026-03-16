using AutoMapper;
using IQ.WEB.Profiles;
using IQ.WEB.Servies;
using IQ.WEB.Utility;
using SqlSugar;

namespace IQ.WEB
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddHttpClient();

            builder.Services.AddSingleton<JwtHelper>();

            builder.Services.AddAutoMapper(cfg => {
                cfg.AddProfile<UserProfile>();
            });

            builder.Services.AddScoped<ISqlSugarClient>(s =>
            {
                SqlSugarClient db = new SqlSugarClient(new ConnectionConfig()
                {
                    // 从配置文件读取连接字符串
                    ConnectionString = builder.Configuration["DataBase:ConnectionString"],
                    DbType = DbType.SqlServer,         
                    IsAutoCloseConnection = true,    
                    InitKeyType = InitKeyType.Attribute 
                });

                // 配置 AOP
                db.Aop.OnLogExecuting = (sql, pars) =>
                {
                    Console.WriteLine($"SQL: {sql}");
                };

                return db;
            });

            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
                options.InstanceName = "IQ_Web_"; 
            });

            builder.Services.AddScoped<IUserService, UserService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
