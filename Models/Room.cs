namespace HotelManagement
{
    public class Room
    {
        public int Id { get; set; }
        public string Number { get; set; } = null!;
        public string Type { get; set; } = "Standard";
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
