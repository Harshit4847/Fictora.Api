namespace Fictora.Api.Service;
using Dtos;

public class UserCompletedService
{
    public CompletedDto CompleteAsync(CompletedDto request)
    {
        CompletedDto response = request;
        
        response.Title = request.Title;
        response.Score = request.Score;
        response.Status = request.Status;
        
        return response;
    }
}