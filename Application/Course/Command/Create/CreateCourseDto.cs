using Application.Messages;

namespace Application.Command.Create;

public record CreateCourseDto(
    string Title, string Description , string Credits
    ) : ICommand<string>;


