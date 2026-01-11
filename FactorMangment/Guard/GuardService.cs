using System.Data;

namespace FactorMangment.Guard
{
    public class GuardService
    {
        private GuardRepository repository = new GuardRepository();

        public DataTable GetAll()
        {
            return repository.GetAll();
        }
    }
}
