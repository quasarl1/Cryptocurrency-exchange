using CryptoExchange;
using CryptoExchange.Data;
using CryptoExchange.Events;
using CryptoExchange.Features;
using CryptoExchange.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StackExchange.Redis;

namespace Crypto.Tests;

public class UserRegisterHandle()
{
    [Fact]
    public async Task UserRegisterTest()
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
        var command = new RecordRegister(password, login, name, userTag);

        var publisherMock = new Mock<IEventPublisher>();
        
        var mockRedisDb = new Mock<IDatabase>();
        mockRedisDb.Setup(x => x.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                   .ReturnsAsync((RedisValue.Null));
        mockRedisDb.Setup(x => x.StringSetAsync(
                It.IsAny<RedisKey>(), 
                It.IsAny<RedisValue>(), 
                It.IsAny<TimeSpan?>(), 
                It.IsAny<When>(), 
                It.IsAny<CommandFlags>()))
                   .ReturnsAsync(true);

        var mockMultiplexer = new Mock<IConnectionMultiplexer>();
        mockMultiplexer.Setup(m => m.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                       .Returns(mockRedisDb.Object);

        var logger = NullLogger<RegisterHandler>.Instance;

        var handler = new RegisterHandler(logger, publisherMock.Object, db, mockMultiplexer.Object);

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
            "UserRegisteredEvent must be published exactly once");
    }
}