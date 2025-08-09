using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
        public class Course : AuditableEntity<Guid>
        {
        [Required]
        public string Title { get; private set; }
        [Required]
        public string Description { get;private set; }
        [Required]
        public int Credits { get; set; }

        public Course(string title,string des,int credits) 
        {
          Title = title;
          Description = des;
          Credits = credits;
        }

        private Course() { }

    }
 }










