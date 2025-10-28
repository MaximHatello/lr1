using Entities.Interfaces;

namespace Entities
{
    public class SoftwareDeveloper : AbstractPerson, Interfaces.IBicycleRider
    {
        public string EmployeeId { get; set; }
        public string ProgrammingLanguage { get; set; }

        public SoftwareDeveloper(string lastName, string firstName, string employeeId, string programmingLanguage)
            : base(lastName, firstName)
        {
            EmployeeId = employeeId;
            ProgrammingLanguage = programmingLanguage;
        }

        public override string GetId()
        {
            return EmployeeId;
        }

        public void RideBicycle()
        {
            Console.WriteLine($"Developer {FirstName} {LastName} is riding a bicycle to the office");
        }

        public override string ToString()
        {
            return $"Software Developer: {FirstName} {LastName}, Employee ID: {EmployeeId}, " +
                   $"Language: {ProgrammingLanguage}";
        }
    }
}