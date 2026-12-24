
using System.Net;
using System.Net.NetworkInformation;
using CryptoExchange;
using CryptoExchange.Features;
using CryptoExchange.Models;
using Microsoft.VisualBasic;
using NBomber.CSharp;
using NBomber.Http.CSharp;
var handler = new SocketsHttpHandler
{
    PooledConnectionLifetime = TimeSpan.FromMinutes(2),
    MaxConnectionsPerServer = 1000,
    EnableMultipleHttp2Connections = true
};
var httpClient = new HttpClient(handler) {Timeout = TimeSpan.FromSeconds(5)};
var scenario = Scenario.Create("registration_crypto_main", async context =>
{
    var suffix = Guid.NewGuid().ToString("N")[..8];
    var payload = new RecordRegister(
    Password: new Password("supermegagoodpasswordin"),
    Login:    new Login($"{suffix}"),
    Name:     new PublicName("supermegagoodpasswordin"),
    UserTag:  new UserTag("supermegagoodpasswordin")
    );
        var request = Http.CreateRequest(
            "POST",
            "http://localhost:8080/api/Registration/crypto/main/registration")
        .WithJsonBody(payload);
var response = await Http.Send(httpClient, request);
return response;
}
).WithLoadSimulations(
    Simulation.Inject(rate: 40, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(60))
);
NBomberRunner.RegisterScenarios(scenario).WithReportFolder("reports").Run();
