using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class UpdateRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Minimum length of {0} is 3")]
        [MaxLength(3, ErrorMessage = "Maximum length of {0} is 3")]
        public string? Code { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "Maximum length of {0} is 3")]
        public required string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
