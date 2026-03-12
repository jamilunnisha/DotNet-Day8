var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/hello", () =>
{
    return "Hello Nisha, welcome to ASP.NET Core!";
});
app.MapGet("/sum/{a}/{b}", (int a, int b) =>
{
    return a + b;
});
app.MapGet("/student", () =>
{
    return new
    {
        Id = 1,
        Name = "Nisha",
        Course = ".NET"
    };
});
app.Run();