namespace HotelReservation.Model
{
    public class ReservationModel
    {
        public int GuestID { get; set; }
        public int RoomID { get; set; }          // primary (first) room
        public string ValidIDType { get; set; }
        public string ValidIDNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public int TotalNights { get; set; }
        public decimal RatePerNight { get; set; }   // combined rate of all rooms
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = string.Empty;
        public DateTime? PaymentDueDate { get; set; }
        public int ReservationID { get; set; }

        // All rooms of this reservation
        public List<ReservationRoomModel> Rooms { get; set; } = new List<ReservationRoomModel>();
    }

    public class ReservationRoomModel
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public decimal RatePerNight { get; set; }
        public int MaxPersons { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}