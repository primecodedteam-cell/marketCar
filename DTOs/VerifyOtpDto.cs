namespace CarMarketplace.Api.Dtos.Auth
{
    public class VerifyOtpDto
    {
        public string PhoneNumber { get; set; }
        public string OtpCode { get; set; }
    }
}
