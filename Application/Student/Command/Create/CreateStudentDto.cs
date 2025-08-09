using Application.Messages;

namespace Application.Student.Command.Create;
    public record CreateStudentDto(
          string FullName, string Email , DateTime DateOfBirth
        ) : ICommand<string>;
    



