using Application.Messages;

namespace Application.Enrollement.Query.Read;
    public record GetAllEnrollements() :ICommand<List<EnrollementDto>>;
           
        

