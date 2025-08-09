using System.ComponentModel.DataAnnotations;

namespace Domain.Primitives
{
    public abstract class Entity<TId>
    {
        [Key]
        public TId Id { get; protected set; }

        protected Entity(TId id)
        {
            Id = id;
        }
        protected Entity() { }
        public override bool Equals(object? obj)
        {
            if (obj is not Entity<TId> other)
                return false;

            return EqualityComparer<TId>.Default.Equals(Id, other.Id);
        }

        public override int GetHashCode() => Id?.GetHashCode() ?? 0;
    }
}


