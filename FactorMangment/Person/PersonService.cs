using System;
using System.Data;

namespace FactorMangment.Person
{
    public class PersonService
    {
        private PersonRepository repository = new PersonRepository();

        public bool Add(PersonModel person)
        {
            if (string.IsNullOrWhiteSpace(person.Name))
                throw new Exception("Name is required");
            
            if (person.PersonTypeID <= 0)
                throw new Exception("Select person type");
            
            return repository.Add(person);
        }

        public bool Update(PersonModel person)
        {
            if (person.PersonID <= 0)
                throw new Exception("Select a person to update");
            
            if (string.IsNullOrWhiteSpace(person.Name))
                throw new Exception("Name is required");
            
            if (person.PersonTypeID <= 0)
                throw new Exception("Select person type");
            
            return repository.Update(person);
        }

        public DataTable GetAll()
        {
            return repository.GetAll();
        }

        public DataTable GetTypes()
        {
            return repository.GetTypes();
        }

        public bool Delete(int personId)
        {
            return repository.Delete(personId);
        }
    }
}
