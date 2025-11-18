namespace BLL.Base
{
    public abstract class PersonModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public PersonModel() { }

        public PersonModel(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }
    }
}