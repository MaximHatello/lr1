using Entities.Interfaces;

namespace Entities
{
    public abstract class AbstractPerson : IEntity
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }

        protected AbstractPerson(string lastName, string firstName)
        {
            LastName = lastName;
            FirstName = firstName;
        }

        public abstract string GetId();

        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }
    }
}