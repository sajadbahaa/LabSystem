
using System.Text.Json.Serialization;

namespace LAB_Buisness.DTOs
{
    public class UpdatePeopleDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public byte Gender { get; set; }
        public byte Age { get; set; }
    }
}
