using Application.Messages;

namespace Application.Enrollement.Command.Create;

public record CreateEnrollementDto(
        Guid StudentId ,Guid CourseId 
    ) : ICommand<string>;


