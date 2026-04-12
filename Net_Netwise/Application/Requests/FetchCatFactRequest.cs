using MediatR;
using Net_Netwise.Application.Responses;

namespace Net_Netwise.Application.Requests;

public sealed record FetchCatFactRequest() : IRequest<FetchCatFactResponse>;
