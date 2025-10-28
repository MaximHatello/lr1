using Entities.Interfaces;

namespace Entities
{
    public class Librarian : AbstractPerson, Interfaces.IBicycleRider
    {
        public string LibraryCode { get; set; }

        public Librarian(string lastName, string firstName, string libraryCode)
            : base(lastName, firstName)
        {
            LibraryCode = libraryCode;
        }

        public override string GetId()
        {
            return LibraryCode;
        }

        public void RideBicycle()
        {
            Console.WriteLine($"Librarian {FirstName} {LastName} is riding a bicycle to work");
        }

        public override string ToString()
        {
            return $"Librarian: {FirstName} {LastName}, Library Code: {LibraryCode}";
        }
    }
}