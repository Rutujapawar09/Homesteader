using System.ComponentModel.DataAnnotations;

namespace Homesteader.Models
{
    public class Fertilizer
    {
        public int Id { get; set; }

        [Required]
        public string FertilizerName { get; set; }

        public string Type { get; set; }

        public string Usage { get; set; }

        public string SuitableCrops { get; set; }
    }
}
