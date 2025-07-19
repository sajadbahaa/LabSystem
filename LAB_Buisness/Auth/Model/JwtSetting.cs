namespace LAB_Buisness.Auth.Model
{
    public class JwtSetting
    {
        public string SecretKey { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public float ExpirationDays { get; set; }
    }
}
