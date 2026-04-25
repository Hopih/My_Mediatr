namespace exam;
public class GetUserRequest:IRequest
{
    public int UserId { get; set; }
}

public class GetUserResponse : IResponse
{
    public string UserName { get; set; }
}

public class GetUserHandler : IHandler<GetUserRequest, GetUserResponse>
{
    public GetUserResponse Handle(GetUserRequest request)
    {
        return new GetUserResponse
        {
            UserName = $"User #{request.UserId}"
        };
    }
}

