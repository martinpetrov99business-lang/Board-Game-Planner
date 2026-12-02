using System.ComponentModel.DataAnnotations;
using static BoardGamePlanner.Common.ValidationConstants.Venue;

namespace BoardGamePlanner.ViewModels.Venues
{
    public class VenueFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(AddressMaxLength, MinimumLength = AddressMinLength)]
        public string Address { get; set; } = null!;

        [Range(CapacityMin, CapacityMax)]
        public int Capacity { get; set; }
    }
}