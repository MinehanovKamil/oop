using System;

namespace SmakLivery
{
    public class Device
    {
        public long Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public long ManufacturerId { get; set; }
    }
}
