using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TankManagementAPI.Models
{
    public class Tank
    {
        [Key]
        public int TankId { get; set; }

        [Required]
        public string TankName { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public double CapacityLitres { get; set; }

        [Range(0, 1000000)]
        public double CurrentWaterLevelLitres { get; set; }

        public bool IsSensorInstalled { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public double WaterLevelPercentage =>
            CapacityLitres > 0
                ? Math.Round((CurrentWaterLevelLitres / CapacityLitres) * 100, 2)
                : 0;
    }
}