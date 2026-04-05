using Discounts.Application;
using Discounts.Application.Common.Interfaces;
using Discounts.Infrastructure;
using Discounts.Persistence;
using Discounts.Persistence.Identity;
using Discounts.Worker;
using Discounts.Worker.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddSingleton<ICurrentUserService, WorkerCurrentUserService>();

builder.Services.AddHostedService<ReservationCleanupWorker>();

var host = builder.Build();
host.Run();