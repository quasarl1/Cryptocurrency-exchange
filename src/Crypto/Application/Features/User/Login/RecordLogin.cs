using CryptoExchange.Common.Response;
using CryptoExchange.Models;
using MediatR;
namespace CryptoExchange.Features;
public record LoginRecord(Password Password, Login Login) : IRequest<BaseResponse<UserDto>> {}