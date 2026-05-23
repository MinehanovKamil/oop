namespace SmakLivery
{
    public class DeviceWithManufacturer
    {
        public long Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public long ManufacturerId { get; set; }
        public string Country { get; set; } = string.Empty;
        public string Site { get; set; } = string.Empty;

        public Device ToDevice()
        {
            return new Device
            {
                Id = Id,
                Model = Model,
                Price = Price,
                ManufacturerId = ManufacturerId
            };
        }
    }
}
