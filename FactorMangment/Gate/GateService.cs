using System.Data;

namespace FactorMangment.Gate
{
    public class GateService
    {
        private GateRepository repository = new GateRepository();

        public DataTable GetAll()
        {
            return repository.GetAll();
        }
    }
}
