using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public sealed class Student : AuditableEntity<Guid>
    {
        private Student() { }

        public Student(string fullName, string email, DateTime dateOfBirth)
        {
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            Email = email ?? throw new ArgumentNullException(nameof(email));

            if (dateOfBirth == default)
                throw new ArgumentException("Date of birth is required.", nameof(dateOfBirth));

            if (dateOfBirth > DateTime.UtcNow)
                throw new ArgumentException("Date of birth cannot be in the future.", nameof(dateOfBirth));

        }
        [Required]

        public string FullName { get; private set; }
        [Required]

        public string Email { get; private set; }
        [Required]

        public DateTime DateOfBirth { get; private set; }

        public int Age => CalculateAge();

        private int CalculateAge()
        {
            var today = DateTime.Today; 
            var age = today.Year - DateOfBirth.Year; 
            if (DateOfBirth.Date > today.AddYears(-age)) age--; 

            return age;
        }
    }
}


