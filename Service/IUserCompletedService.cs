namespace Fictora.Api.Service;
using Fictora.Api.Dtos;
public interface IUserCompletedService
{
    public CompletedDto CompleteAsync(CompletedDto  completedDto);
}