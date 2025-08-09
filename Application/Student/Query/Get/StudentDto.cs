using Application.Messages;

namespace Application.Student.Query.Get;

public record StudentDto(
    string FullName, string Email, DateTime DateOfBirth
    );


    