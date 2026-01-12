using System.Net;
using System.Net.Http.Json;
using Bogus;
using CustomerApi.DTOs;
using CustomerApi.ViewModels;
using FluentAssertions;

namespace Customer.Api.Tests.Integration.Endpoints.Authentications;

public class RegisterTests : IClassFixture<CustomerApiFactory>
{
    private readonly HttpClient _client;

    private readonly Faker<RegisterDto> _registerGenerator = new Faker<RegisterDto>()
        .RuleFor(x => x.Username, f => f.Person.UserName)
        .RuleFor(x => x.Firstname, f => f.Person.FirstName)
        .RuleFor(x => x.Lastname, f => f.Person.LastName)
        .RuleFor(x => x.Email, f => f.Internet.Email())
        .RuleFor(x=> x.Role, f =>f.PickRandom("Customer", "Administrator"))
        .RuleFor(x => x.Password, (f, u) =>
        {
            var baseWord = u.Role; 
            var numbers = f.Random.Number(100000, 999999);

            return $"{baseWord}{numbers}!";
        })
        .RuleFor(x => x.DateOfBirth,
            f => DateOnly.FromDateTime(f.Date.Between(DateTime.Today.AddYears(-100), DateTime.Today.AddYears(-18))));
        
    public RegisterTests(CustomerApiFactory apiFactory)
    {
        _client = apiFactory.CreateClient();
    }

    [Fact]
    public async Task RegisterUser_ReturnsHttpOk_WhenUserDataValid()
    {
        //Arrange
        var user = _registerGenerator.Generate();
       
        //Act
        var response = await _client.PostAsJsonAsync("/Authentication/Register", user);
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var userResponse = await response.Content.ReadFromJsonAsync<string>();
        userResponse.Should().NotBeNull();
        userResponse.Should().Be($"{user.Role} created successfully!");
    }
}