using System;

namespace Domain.Entities
{
    public sealed class Enrollment : AuditableEntity<Guid>
    {
        private Enrollment() { }

        public Enrollment(Guid studentId, Guid courseId)
        {
            StudentId = studentId == Guid.Empty
                ? throw new ArgumentException("Student ID must not be empty", nameof(studentId))
                : studentId;

            CourseId = courseId == Guid.Empty
                ? throw new ArgumentException("Course ID must not be empty", nameof(courseId))
                : courseId;

            Status = EnrollmentStatus.Pending;
            EnrollmentDate = DateTime.UtcNow;
        }

        public void Confirm() => Status = EnrollmentStatus.Confirmed;
        public void Cancel() => Status = EnrollmentStatus.Cancelled;

        public Guid StudentId { get; private set; }
        public Student Student { get; private set; }

        public Guid CourseId { get; private set; }
        public Course Course { get; private set; }

        public DateTime EnrollmentDate { get; private set; }
        public EnrollmentStatus Status { get; private set; }
    }

    public enum EnrollmentStatus
    {
        Pending = 1,
        Confirmed,
        Cancelled
    }
}
