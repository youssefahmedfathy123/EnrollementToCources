using Application.Common.Interfaces;
using Application.Student.Command.Create;
using Application.Student.Command.Delete;
using Application.Student.Command.Update;
using Application.Student.Query.Get;
using AutoMapper;
using Domain.Entities;
using Gatherly.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    internal class StudentServices : IStudentServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapping;

        public StudentServices(ApplicationDbContext context, IMapper mappimg)
        {
            _context = context;
            _mapping = mappimg;
        }

        public async Task<string> Create(CreateStudentDto input, CancellationToken cancellationToken)
        {
            var newRecord = _mapping.Map<CreateStudentDto, Student>(input);
            await _context.AddAsync(newRecord);
            await _context.SaveChangesAsync(cancellationToken);

            return "Created successfully!";

        }

        public async Task<Result<string>> Delete(DeleteStudent input, CancellationToken cancellationToken)
        {
            var findornot = await _context.Students.FindAsync(input.Id);

            if (findornot is null)
                return Result.Failure<string>(new Error("idNotFound", $"Id {input.Id}u inserted is not found"));


            _context.Students.Remove(findornot);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(findornot.FullName);
        }

        public async Task<List<StudentDto>> Read()
        {
            var All = await _context.Students.ToListAsync();
            return _mapping.Map<List<Student>, List<StudentDto>>(All);

        }

        public async Task<Result<string>> Update(UpdateStudentDto input, CancellationToken cancellationToken)
        {

            var findornot = await _context.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == input.Id);

            if (findornot is null)
                return Result.Failure<string>(new Error("idNotFound", "Id u inserted is not found"));

            var Record = _mapping.Map<UpdateStudentDto, Student>(input);

            _context.Update(Record);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(Record.FullName);

        }

    }
}



