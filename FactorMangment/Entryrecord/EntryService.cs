using System;
using System.Data;
using FactorMangment.Purpose;

namespace FactorMangment.Entryrecord
{
    public class EntryService
    {
        private EntryRepository repository = new EntryRepository();
        private PurposeService purposeService = new PurposeService();

        public bool Add(int personId, int? vehicleId, int gateId, int guardId, string purpose)
        {
            if (personId <= 0)
                throw new Exception("Select a person");
            
            if (gateId <= 0)
                throw new Exception("Select a gate");
            
            if (guardId <= 0)
                throw new Exception("Select a guard");
            
            if (string.IsNullOrWhiteSpace(purpose))
                throw new Exception("Enter purpose");

            int purposeId = purposeService.GetOrCreate(purpose.Trim());

            EntryModel entry = new EntryModel
            {
                PersonID = personId,
                VehicleID = vehicleId,
                GateID = gateId,
                GuardID = guardId,
                PurposeID = purposeId
            };

            return repository.Add(entry);
        }

        public bool MarkExit(int entryId)
        {
            if (entryId <= 0)
                return false;
            
            return repository.MarkExit(entryId);
        }

        public DataTable GetAll()
        {
            return repository.GetAll();
        }
    }
}
