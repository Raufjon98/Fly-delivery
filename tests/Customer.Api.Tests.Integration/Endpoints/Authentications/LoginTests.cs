using System.Net;
using System.Net.Http.Json;
using Bogus;
using CustomerApi.DTOs;
using CustomerApi.ViewModels;
using FluentAssertions;
using StackExchange.Redis;

namespace Customer.Api.Tests.Integration.Endpoints.Authentications;

public class LoginTests : IClassFixture<CustomerApiFactory>
{
    private readonly HttpClient _client;

    private readonly Faker<RegisterDto> _registerGenerator = new Faker<RegisterDto>()
        .RuleFor(x => x.Username, f => f.Person.UserName)
        .RuleFor(x => x.Firstname, f => f.Person.FirstName)
        .RuleFor(x => x.Lastname, f => f.Person.LastName)
        .RuleFor(x => x.Email, f => f.Internet.Email())
        .RuleFor(x => x.DateOfBirth,
            f => DateOnly.FromDateTime(f.Date.Between(DateTime.Now.AddYears(-100), DateTime.Now.AddYears(-18))))
        .RuleFor(x => x.Role, f => f.PickRandom("Customer", "Administrator"))
        .RuleFor(x => x.Password, (f, u) =>
        {
            var baseWord = u.Role;
            var numbers = f.Random.Number(1000000, 999999999);
            return $"{baseWord}{numbers}!";
        });
    
    public LoginTests(CustomerApiFactory apiFactory)
    {
        _client = apiFactory.CreateClient();
    }

    [Fact]
    public async Task RegisterUser_ReturnsLoginVM_WhenUserCredentialsValid()
    {
        //Arrange
        var user =  _registerGenerator.Generate();
        var response = await _client.PostAsJsonAsync("/Authentication/Register", user);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginDto = new LoginDto()
        {
            Username = user.Username,
            Password = user.Password
        };

        //Act
        var loginResponse = await _client.PostAsJsonAsync("/Authentication/Login", loginDto);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginVM = await loginResponse.Content.ReadFromJsonAsync<LoginVM>();
        
        loginVM!.Username.Should().BeEquivalentTo(user.Username);
        loginVM.Email.Should().BeEquivalentTo(user.Email);
        loginVM.Token.Should().NotBeNullOrEmpty();
        
    }
}