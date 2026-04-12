using MediatR;
using Net_Netwise.Api.Dto;
using Net_Netwise.Application.Requests;
using Net_Netwise.Application.Responses;
using Net_Netwise.Domain.Interfaces;

namespace Net_Netwise.Application.Handlers;

public class FetchCatFactRequestHandler : IRequestHandler<FetchCatFactRequest, FetchCatFactResponse>
{
    private readonly HttpClient _httpClient;
    private readonly IFactQueue _factQueue;
    public FetchCatFactRequestHandler(HttpClient httpClient, IFactQueue factQueue)
    {
        _httpClient = httpClient;
        _factQueue = factQueue;
    }

    public async Task<FetchCatFactResponse> Handle(FetchCatFactRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var data = await _httpClient.GetFromJsonAsync<CatFactResponse>("https://catfact.ninja/fact", cancellationToken);
            if(data != null && !string.IsNullOrEmpty(data.Fact))
            {
                await _factQueue.EnqueueFactAsync(data.Fact);
                return Success(data.Fact);
            }
            return Failure("No fact available.");
        }
        catch
        {
            return Failure("An error occurred while fetching the cat fact.");
        }
    }
    public FetchCatFactResponse Failure(string errorMessage)
    {
        return new FetchCatFactResponse(errorMessage, Fact: null);
    }
    public FetchCatFactResponse Success(string fact)
    {
        return new FetchCatFactResponse(ErrorMessage: null, Fact: fact);
    }
}
