using System;
using System.Data;

namespace FactorMangment.Vehicle
{
    public class VehicleService
    {
        private VehicleRepository repository = new VehicleRepository();

        public bool Add(VehicleModel vehicle)
        {
            if (string.IsNullOrWhiteSpace(vehicle.VehicleNumber))
                throw new Exception("Vehicle number is required");
            
            if (string.IsNullOrWhiteSpace(vehicle.VehicleType))
                throw new Exception("Vehicle type is required");
            
            return repository.Add(vehicle);
        }

        public bool Update(VehicleModel vehicle)
        {
            if (vehicle.VehicleID <= 0)
                throw new Exception("Select a vehicle to update");
            
            if (string.IsNullOrWhiteSpace(vehicle.VehicleNumber))
                throw new Exception("Vehicle number is required");
            
            if (string.IsNullOrWhiteSpace(vehicle.VehicleType))
                throw new Exception("Vehicle type is required");
            
            return repository.Update(vehicle);
        }

        public DataTable GetAll()
        {
            return repository.GetAll();
        }

        public bool Delete(int vehicleId)
        {
            return repository.Delete(vehicleId);
        }
    }
}
