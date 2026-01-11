using System;

namespace FactorMangment.Entryrecord
{
    public class EntryModel
    {
        public int EntryID { get; set; }
        public int PersonID { get; set; }
        public int? VehicleID { get; set; }
        public int GateID { get; set; }
        public int GuardID { get; set; }
        public int PurposeID { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
    }
}
