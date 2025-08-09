using MediatR;

namespace Application.Messages
{
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {

    }
}




