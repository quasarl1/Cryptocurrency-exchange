
using CryptoExchange;
using CryptoExchange.Common.Response;
using CryptoExchange.Data;
using CryptoExchange.Events;
using CryptoExchange.Features;
using CryptoExchange.Features.User;
using CryptoExchange.Models;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using NSubstitute;
using Serilog;
namespace Crypto.Tests;
public class UserRegisterHandle()
{
    [Fact]
public async Task UserRegisterTest()
{
    // Arrange
    await using var connection = new SqliteConnection("DataSource=:memory:");
    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<DataBase>()
        .UseSqlite(connection)
        .EnableSensitiveDataLogging()
        .Options;

    await using var db = new DataBase(options);
    await db.Database.EnsureCreatedAsync();

    var password = new Password("SecurePass123!");
    var login = new Login("johndoe");
    var name = new PublicName("JohnDoe");
    var userTag = new UserTag("johndoe");

    var command = new RecordRegister(password, login, name, userTag);

    var publisherMock = new Mock<IEventPublisher>();
    var loggerMock = new Mock<ILogger<RegisterHandler>>();

    var logs = new List<string>();
    loggerMock.Setup(x => x.Log(
            It.IsAny<LogLevel>(),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception, string>>()))
        .Callback(new InvocationAction(inv =>
        {
            var level = (LogLevel)inv.Arguments[0];
            var state = inv.Arguments[2]?.ToString();
            logs.Add($"{level}: {state}");
        }));


    var handler = new RegisterHandler(loggerMock.Object, publisherMock.Object, db);
    var result = await handler.Handle(command, CancellationToken.None);

    Assert.True(result.Success);
    Assert.NotNull(result.Data);

    var user = await db.users.AsNoTracking().FirstOrDefaultAsync();
    Assert.NotNull(user);
    Assert.Equal("johndoe", user.Tag.Value); 

    publisherMock.Verify(
        m => m.PublishAsync(
            It.Is<UserRegisteredEvent>(e => e.Action == "UserRegistered"),
            It.IsAny<CancellationToken>()),
        Times.Once,
        "UserRegisteredEvent has to be published");

}
}