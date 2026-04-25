namespace exam;

public interface IRequest{};
public interface IResponse{};
public interface IHandler<Trequest,Tresponse>
    where Trequest : IRequest
    where Tresponse : IResponse
{
    Tresponse Handle(Trequest request);
}
