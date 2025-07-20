namespace LAB_Buisness.DTOs
{
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string UserName { get; set; }= string.Empty;
        public string? PhoneNumber { get; set; }
        public List<string> Roles { get; set; } = [];
        public bool IsLocked { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}
