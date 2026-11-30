namespace HotelReservation.Model
{
    public class RoomModel
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public int RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
    }
}
