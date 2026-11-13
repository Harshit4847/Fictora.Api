using Fictora.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<RecommendationDto> recommendation =
[
    new (
        "Naruto",
        1
        )
];
// GET /recommendation
app.MapGet("/recommendation", () => recommendation);
    
// GET /recommendation/1

app.MapGet("/recommendation/{id}", (int id) => recommendation.FirstOrDefault(recommend => recommend.Id == id));
app.Run();
