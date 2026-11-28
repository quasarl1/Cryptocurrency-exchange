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
using Moq;
namespace Crypto.Tests;
public class OutboxTests(   )
{

    [Fact]
    public async Task OutboxShouldProcessPendingOutboxMessages()
    {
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
        //var email = new Email("john@example.com");
        var domain = new UserRegisteredEvent
    (
        userId: "userid",
        registrationTime: DateTime.UtcNow
    );
        var command = new RecordRegister
    (
        password,
        login,
        name,
        userTag
    );
        var userDto = new UserDto 
    { 
        Id = "sh1masss",
        PublicName = "JaneSmith", 
        UserTag = "Tagssss",
        IsBlocked = false,
        Email = "jane@example.com" 
    };
        var response = new BaseResponse<UserDto>
    {
        Data = userDto,
        Success = true,
        Message = "User found"
    };
    var serviceMock = new Mock<IEventPublisher>();
    var mediatorMock = new Mock<IMediator>();
    serviceMock.Setup(m => m.PublishAsync(domain, It.IsAny<CancellationToken>()));
    mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).Returns(Task.FromResult(response));
    var handler = new RegisterHandler(serviceMock.Object,db);
    var result = await handler.Handle(command, CancellationToken.None);
    Assert.True(result.Success);

    serviceMock.Verify(
        m => m.PublishAsync(It.IsAny<UserRegisteredEvent>(), It.IsAny<CancellationToken>()),
        Times.Once);

    var user = await db.users.AsNoTracking().FirstOrDefaultAsync();
    Assert.NotNull(user);
    }
}