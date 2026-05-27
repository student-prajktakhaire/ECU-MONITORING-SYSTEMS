using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlarmSystemHMI.Models
{
    [Table("Alarms")]
    public class Alarm
    {
        public int Id { get; set; }           // if this is string in your DB, keep string
        public string Code { get; set; }
        public string Message { get; set; }
        public string Severity { get; set; }  // "Low" | "Medium" | "High" | "Critical"
        public int EcuId { get; set; }
        public Ecu? Ecu { get; set; }
        public string Status { get; set; } = "Inactive"; // Active | Inactive
        public bool IsAcknowledged { get; set; }

        // NEW: timestamps
        public DateTime TriggeredAt { get; set; }             // UTC
        public DateTime? AcknowledgedAt { get; set; }         // UTC, null until acknowledged
    }
}
