namespace SmakLivery
{
    public class Manufacturer
    {
        public long Id { get; set; }
        public string Country { get; set; } = string.Empty;
        public string Site { get; set; } = string.Empty;
        public string DisplayName => $"{Country} — {Site}";
    }
}
