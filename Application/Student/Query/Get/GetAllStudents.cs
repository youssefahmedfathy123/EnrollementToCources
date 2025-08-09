using Application.Messages;

namespace Application.Student.Query.Get;
    public record GetAllStudents() : ICommand<List<StudentDto>>;

       
