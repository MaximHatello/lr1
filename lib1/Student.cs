using Entities.Interfaces;

namespace Entities
{
    public class Student : AbstractPerson, Interfaces.IBicycleRider
    {
        public double Height { get; set; }
        public double Weight { get; set; }
        public string StudentId { get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }

        public Student(string lastName, string firstName, double height, double weight,
                      string studentId, string passportSeries, string passportNumber)
            : base(lastName, firstName)
        {
            Height = height;
            Weight = weight;
            StudentId = studentId;
            PassportSeries = passportSeries;
            PassportNumber = passportNumber;
        }

        public override string GetId()
        {
            return StudentId;
        }

        public void RideBicycle()
        {
            Console.WriteLine($"Student {FirstName} {LastName} is riding a bicycle to university");
        }

        public bool HasIdealWeight()
        {
            return Weight == (Height - 110);
        }

        public override string ToString()
        {
            return $"Student: {FirstName} {LastName}, Height: {Height}cm, Weight: {Weight}kg, " +
                   $"Student ID: {StudentId}, Passport: {PassportSeries} {PassportNumber}";
        }
    }
}