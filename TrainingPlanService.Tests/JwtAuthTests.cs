using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using TrainingPlanService.Api.Contracts;
using TrainingPlanService.Api.Infrastructure;

namespace TrainingPlanService.Tests;

public class JwtAuthTests
{
    private const string TestKey = "FitlifeDigital-Dev-Secret-Key-2026-Min32Chars!";
    private static readonly Guid TrainerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid TheisId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid MikkelId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    private static HttpClient CreateTestClient()
    {
        var repo = new InMemoryTrainingPlanRepository();

        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = TestKey,
                    ["Jwt:Issuer"] = "FitlifeIdentity",
                    ["Jwt:Audience"] = "FitlifeDigital"
                });
            });
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ITrainingPlanRepository>();
                services.AddSingleton<ITrainingPlanRepository>(repo);
            });
        });

        return factory.CreateClient();
    }

    private static string CreateJwt(Guid userId, string role, string key = TestKey)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        };
        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "FitlifeIdentity",
            audience: "FitlifeDigital",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    [Fact]
    public async Task Endpoints_return_401_without_jwt_token()
    {
        using var client = CreateTestClient();

        var response = await client.GetAsync("/api/trainingplans");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Endpoints_return_401_when_jwt_is_signed_with_wrong_key()
    {
        using var client = CreateTestClient();
        var forged = CreateJwt(TrainerId, "trainer", "Wrong-Secret-Key-That-Does-Not-Match-Identity!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", forged);

        var response = await client.GetAsync("/api/trainingplans");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Trainer_can_create_plan_and_member_can_fetch_and_pause_own_plan()
    {
        using var client = CreateTestClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateJwt(TrainerId, "trainer"));

        var createReq = new CreateTrainingPlanRequest(TheisId, "Styrke", [new ExerciseRequest("Squat", 3, 10)]);
        var createRes = await client.PostAsJsonAsync("/api/trainingplans", createReq);
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);
        var created = (await createRes.Content.ReadFromJsonAsync<TrainingPlanResponse>())!;

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateJwt(TheisId, "member"));

        var listRes = await client.GetAsync($"/api/trainingplans?memberId={TheisId}");
        var pauseRes = await client.PostAsync($"/api/trainingplans/{created.Id}/pause", null);

        Assert.Equal(HttpStatusCode.OK, listRes.StatusCode);
        Assert.Equal(HttpStatusCode.OK, pauseRes.StatusCode);
    }

    [Fact]
    public async Task Member_gets_403_when_creating_plan_or_fetching_other_members_plans()
    {
        using var client = CreateTestClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateJwt(MikkelId, "member"));

        var createReq = new CreateTrainingPlanRequest(MikkelId, "Styrke", [new ExerciseRequest("Squat", 3, 10)]);
        var createRes = await client.PostAsJsonAsync("/api/trainingplans", createReq);
        var otherMemberListRes = await client.GetAsync($"/api/trainingplans?memberId={TheisId}");

        Assert.Equal(HttpStatusCode.Forbidden, createRes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherMemberListRes.StatusCode);
    }
}
