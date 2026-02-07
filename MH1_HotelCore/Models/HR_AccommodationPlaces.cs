using System.ComponentModel.DataAnnotations;

namespace MH1_HotelCore.Models
{
    public class HR_AccommodationPlaces
    {
        [Key]
        public int PlaceId { get; set; }
        public string PlaceName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int Capacity { get; set; }
    }
}
