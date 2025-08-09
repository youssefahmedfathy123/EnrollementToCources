using Application.Command.Create;
using Application.Command.Delete;
using Application.Command.Update;
using Application.Common.Interfaces;
using Application.Query.Get;
using AutoMapper;
using Domain.Entities;
using Gatherly.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    internal class CourceServices : ICourceServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapping;

        public CourceServices(ApplicationDbContext context, IMapper mappimg)
        {
            _context = context;
            _mapping = mappimg;
        }

        public async Task<string> Create(CreateCourseDto input, CancellationToken cancellationToken)
        {
            var newRecord = _mapping.Map<CreateCourseDto, Course>(input);
            await _context.AddAsync(newRecord);
            await _context.SaveChangesAsync(cancellationToken);

            return "Created Successfully!";

        }


        public async Task<Result<string>> Delete(DeleteCource input, CancellationToken cancellationToken)
        {
            var findornot = await _context.Cources.FindAsync(input.Id);

            if (findornot is null)
                return Result.Failure<string>(new Error("idNotFound", $"Id {input.Id} u inserted is not found"));


            _context.Cources.Remove(findornot);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(findornot.Description);
        }



        public async Task<List<CourceDto>> Read()
        {
            var All = await _context.Cources.ToListAsync();
            return _mapping.Map<List<Course>, List<CourceDto>>(All);

        }


        public async Task<Result<string>> Update(UpdateCourceDto input, CancellationToken cancellationToken)
        {

            var findornot = await _context.Cources.AsNoTracking().FirstOrDefaultAsync(x => x.Id == input.Id);

            if (findornot is null)
                return Result.Failure<string>(new Error("idNotFound", "Id u inserted is not found"));

            var Record = _mapping.Map<UpdateCourceDto, Course>(input);

            _context.Update(Record);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(Record.Description);

        }

    }
}
