using Application.Common.Interfaces;
using Application.Enrollement.Command.Create;
using Application.Enrollement.Command.Delete;
using Application.Enrollement.Command.Update;
using Application.Enrollement.Query.Read;
using AutoMapper;
using Domain.Entities;
using Gatherly.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    internal class EnrollementServices : IEnrollementServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapping;

        public EnrollementServices(ApplicationDbContext context, IMapper mappimg)
        {
            _context = context;
            _mapping = mappimg;
        }

        public async Task<string> Create(CreateEnrollementDto input, CancellationToken cancellationToken)
        {
            var newRecord = _mapping.Map<CreateEnrollementDto, Enrollment>(input);
            await _context.AddAsync(newRecord);
            await _context.SaveChangesAsync(cancellationToken);

            return "Created Successfully!";

        }


        public async Task<Result<DateTime>> Delete(DeleteEnrollement input, CancellationToken cancellationToken)
        {
            var findornot = await _context.Enrollments.FindAsync(input.Id);

            if (findornot is null)
                return Result.Failure<DateTime>(new Error("idNotFound", $"Id {input.Id} u inserted is not found"));


            _context.Enrollments.Remove(findornot);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(findornot.EnrollmentDate);
        }



        public async Task<List<EnrollementDto>> Read()
        {
            var All = await _context.Enrollments.ToListAsync();
            return _mapping.Map<List<Enrollment>, List<EnrollementDto>>(All);

        }



        public async Task<Result<DateTime>> Update(UpdateEnrollementDto input, CancellationToken cancellationToken)
        {

            var findornot = await _context.Enrollments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == input.Id);

            if (findornot is null)
                return Result.Failure<DateTime>(new Error("idNotFound", "Id u inserted is not found"));

            var Record = _mapping.Map<UpdateEnrollementDto, Enrollment>(input);

            _context.Update(Record);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(Record.EnrollmentDate);

        }

    }
}
