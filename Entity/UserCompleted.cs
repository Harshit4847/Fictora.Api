namespace Fictora.Api.Entity;

public class UserCompleted
{
    public Guid Id {get; set;}
    public required String Title { get; set; }
    public Decimal Score { get; set; }
    public Guid UserId { get; set; }
    public required String Status { get; set; }
}