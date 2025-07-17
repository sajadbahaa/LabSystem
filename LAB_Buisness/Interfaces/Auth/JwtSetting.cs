
namespace LAB_Buisness.Interfaces.Auth
{
    public class JwtSetting
    {
        public string SecretKey { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public float ExpirationDays { get; set; } = 0f;
        //public string RefreshTokenSecretKey { get; set; } = null!;
        //public int RefreshTokenExpirationDays { get; set; } = 0;

    }
}
