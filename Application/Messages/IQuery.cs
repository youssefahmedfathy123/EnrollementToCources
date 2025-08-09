using MediatR;

namespace Application.Messages
{
    public interface IQuery<out TResponse> : IRequest<TResponse>
    {

    }
}


