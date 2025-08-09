using Domain.Primitives;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public sealed class Hr : AuditableEntity<Guid>
    {
        [Required]
        public string NationalId { get;private set; }
        [Required]
        public string Name { get; private set; }
        [Required]
        public DateTime BirthDate { get; private set; }
        public Hr()
        {
            
        }
        public Hr(string nationalId, string name, DateTime birthOfDate)
        {
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new ArgumentException("National ID must not be empty.", nameof(nationalId));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name must not be empty.", nameof(name));

            if (birthOfDate == default)
                throw new ArgumentException("Birth date must be provided.", nameof(birthOfDate));

            if (birthOfDate > DateTime.UtcNow)
                throw new ArgumentException("Birth date cannot be in the future.", nameof(birthOfDate));

            NationalId = nationalId.Trim();
            Name = name.Trim();
            BirthDate = birthOfDate;
        }
    }
}


