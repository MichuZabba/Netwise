namespace Net_Netwise.Domain.Dto
{
    public record CatFactResponse
    {
        public string? Fact { get; set; }
        public int Length { get; set; }
    }
}
