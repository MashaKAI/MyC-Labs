using System;
// Dance додав я знизу не виносячи в окремий файл ( це по завданню йопт)

namespace DAL.Interfaces
{
    [Serializable]
    public abstract class BasePerson
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public BasePerson(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public BasePerson() { }

        public virtual string GetInfo()
        {
            return $"{FirstName} {LastName}";
        }

        
        public virtual string Dance()
        {
            return $"{FirstName} {LastName} is dancing awkwardly.";
        }
    }
}
