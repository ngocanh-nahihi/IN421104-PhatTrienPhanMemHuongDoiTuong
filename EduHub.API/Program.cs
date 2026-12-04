using EduHub.Application.Clubs.Commands;
using EduHub.Application.Clubs.Queries;
using EduHub.Application.Members.Commands;
using EduHub.Application.Members.Queries;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new() { Title = "EduHub API", Version = "v1" }));

builder.Services.AddScoped<IClubRepository, InMemoryClubRepository>();
builder.Services.AddScoped<IMemberRepository, InMemoryMemberRepository>();

builder.Services.AddScoped<GetClubsQueryHandler>();
builder.Services.AddScoped<GetClubByIdQueryHandler>();
builder.Services.AddScoped<CreateClubCommandHandler>();
builder.Services.AddScoped<DeleteClubCommandHandler>();
builder.Services.AddScoped<GetMembersQueryHandler>();
builder.Services.AddScoped<GetMemberByIdQueryHandler>();
builder.Services.AddScoped<AddMemberCommandHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
