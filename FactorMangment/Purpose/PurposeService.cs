using System.Data;

namespace FactorMangment.Purpose
{
    public class PurposeService
    {
        private PurposeRepository repository = new PurposeRepository();

        public DataTable GetAll()
        {
            return repository.GetAll();
        }

        public int GetOrCreate(string purposeName)
        {
            return repository.GetOrCreate(purposeName);
        }
    }
}
