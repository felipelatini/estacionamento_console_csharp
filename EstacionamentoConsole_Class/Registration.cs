using EstacionamentoConsole_Class.Enum;

namespace EstacionamentoConsole_Class
{
    public class Registration
    {
        public User? User { get; set; }
        public Vehicle? Vehicle { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime DepartureDate { get; set; }
        public double Value { get; set; }
        public ESituation Situation { get; set; }

        // Filters
        public bool OnlyOpen { get; set; }
        public bool OnlyClosed { get; set; }
        public string? LicensePlate { get; set; }
        public DateTime EntryDate_Initial { get; set; }
        public DateTime EntryDate_Final { get; set; }
        public DateTime DepartureDate_Initial { get; set; }
        public DateTime DepartureDate_Final { get; set; }

        // Others
        public bool bMonthlyPayer { get; set; }
    }
}