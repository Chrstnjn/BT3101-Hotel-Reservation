using HotelReservation.Model;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HotelReservation.Businesslogic.Repository
{
    public class ReservationRepository
    {
        private readonly string connectionString =
           ConfigurationManager.ConnectionStrings["HighlandsDB"].ConnectionString;

        // Hotel times
        private static readonly TimeSpan CheckInTime = TimeSpan.FromHours(13);   // 1:00 PM
        private static readonly TimeSpan CheckOutTime = TimeSpan.FromHours(12);  // 12:00 PM

        public void AddReservation(ReservationModel reservation)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_AddReservation", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@GuestID", reservation.GuestID);
                cmd.Parameters.AddWithValue("@RoomID", reservation.RoomID);
                cmd.Parameters.AddWithValue("@RoomIDs", string.Join(",", reservation.Rooms.Select(r => r.RoomID)));
                cmd.Parameters.AddWithValue("@ValidIDType", (object?)reservation.ValidIDType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ValidIDNumber", (object?)reservation.ValidIDNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CheckInDate", reservation.CheckInDate);
                cmd.Parameters.AddWithValue("@CheckOutDate", reservation.CheckOutDate);
                cmd.Parameters.AddWithValue("@NumberOfGuests", reservation.NumberOfGuests);
                cmd.Parameters.AddWithValue("@TotalNights", reservation.TotalNights);
                cmd.Parameters.AddWithValue("@RatePerNight", reservation.RatePerNight);
                cmd.Parameters.AddWithValue("@TotalPrice", reservation.TotalPrice);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetReservations()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("usp_GetReservations", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.Fill(dt);
            }

            return dt;
        }

        public void ConfirmDownpayment(int reservationId, decimal amount, string paymentMethod)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_ConfirmDownpayment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationID", reservationId);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateReservation(int reservationId, ReservationModel reservation)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_UpdateReservation", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationID", reservationId);
                cmd.Parameters.AddWithValue("@RoomID", reservation.RoomID);
                cmd.Parameters.AddWithValue("@RoomIDs", string.Join(",", reservation.Rooms.Select(r => r.RoomID)));
                cmd.Parameters.AddWithValue("@ValidIDType", (object?)reservation.ValidIDType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ValidIDNumber", (object?)reservation.ValidIDNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CheckInDate", reservation.CheckInDate);
                cmd.Parameters.AddWithValue("@CheckOutDate", reservation.CheckOutDate);
                cmd.Parameters.AddWithValue("@NumberOfGuests", reservation.NumberOfGuests);
                cmd.Parameters.AddWithValue("@TotalNights", reservation.TotalNights);
                cmd.Parameters.AddWithValue("@RatePerNight", reservation.RatePerNight);
                cmd.Parameters.AddWithValue("@TotalPrice", reservation.TotalPrice);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CancelReservation(int reservationId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_CancelReservation", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationID", reservationId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CheckInReservation(int reservationId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_CheckInReservation", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationID", reservationId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetCheckOuts()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("usp_GetCheckOuts", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.Fill(dt);
            }

            return dt;
        }

        public void CheckOutReservation(int reservationId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_CheckOutReservation", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationID", reservationId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ProcessBilling(int reservationId, decimal amountReceived, string paymentMethod)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_ProcessBilling", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationID", reservationId);
                cmd.Parameters.AddWithValue("@AmountReceived", amountReceived);
                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetBillingRecords()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("usp_GetBillingRecords", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.Fill(dt);
            }

            return dt;
        }

        // One night starting on the chosen date (1:00 PM -> 12:00 PM next day)
        public DataTable GetAvailableRooms(DateTime date)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("usp_GetAvailableRooms", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@Date", date.Date);

                da.Fill(dt);
            }

            return dt;
        }

        public DataTable GetRecentActivity()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("usp_GetRecentActivity", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.Fill(dt);
            }

            return dt;
        }

        // Reservation form: exact check-in / check-out date and time
        public DataTable GetAvailableRoomsForStay(DateTime checkIn, DateTime checkOut)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("usp_GetAvailableRoomsForStay", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@CheckIn", checkIn);
                da.SelectCommand.Parameters.AddWithValue("@CheckOut", checkOut);

                da.Fill(dt);
            }

            return dt;
        }

        // Dashboard From / To (dates only).
        // From = 1:00 PM (check-in time), To = 12:00 PM (check-out time), so a room that
        // is checked out at 12:00 PM on the From date is available from 1:00 PM.
        public DataTable GetAvailableRooms(DateTime from, DateTime to)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("usp_GetAvailableRoomsForStay", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@CheckIn", from.Date + CheckInTime);
                da.SelectCommand.Parameters.AddWithValue("@CheckOut", to.Date + CheckOutTime);

                da.Fill(dt);
            }

            // The dashboard grid doesn't need these extra columns
            if (dt.Columns.Contains("Status")) dt.Columns.Remove("Status");
            if (dt.Columns.Contains("Description")) dt.Columns.Remove("Description");

            return dt;
        }

        public List<ReservationRoomModel> GetReservationRooms(int reservationId)
        {
            List<ReservationRoomModel> list = new List<ReservationRoomModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT r.RoomID, r.RoomNumber, rt.RoomTypeName,
                       rr.RatePerNight, rt.NumberOfPersons, r.Description
                FROM ReservationRooms rr
                INNER JOIN Rooms r ON r.RoomID = rr.RoomID
                INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID
                WHERE rr.ReservationID = @ID
                ORDER BY CAST(r.RoomNumber AS INT)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", reservationId);
                con.Open();

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new ReservationRoomModel
                        {
                            RoomID = rd.GetInt32(0),
                            RoomNumber = rd.GetString(1),
                            RoomTypeName = rd.GetString(2),
                            RatePerNight = rd.GetDecimal(3),
                            MaxPersons = rd.GetInt32(4),
                            Description = rd.IsDBNull(5) ? "" : rd.GetString(5)
                        });
                    }
                }
            }

            return list;
        }

        public void TransferRooms(int reservationId, List<int> roomIds, string reason)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_TransferRooms", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationID", reservationId);
                cmd.Parameters.AddWithValue("@RoomIDs", string.Join(",", roomIds));
                cmd.Parameters.AddWithValue("@Reason", reason);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void TransferCheckedInRooms(int reservationId, List<int> roomIds, string reason)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("usp_TransferCheckedInRooms", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReservationID", reservationId);
                cmd.Parameters.AddWithValue("@RoomIDs", string.Join(",", roomIds));
                cmd.Parameters.AddWithValue("@Reason", reason);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetRoomTransfers(int reservationId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT OldRooms, NewRooms, Reason, TransferredAt
                      FROM RoomTransfers WHERE ReservationID = @ID
                      ORDER BY TransferredAt", con);
                da.SelectCommand.Parameters.AddWithValue("@ID", reservationId);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetAdditionalFees(int reservationId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT FeeID, Description, Amount, CreatedDate
                      FROM AdditionalFees WHERE ReservationID = @ID
                      ORDER BY CreatedDate", con);
                da.SelectCommand.Parameters.AddWithValue("@ID", reservationId);
                da.Fill(dt);
            }
            return dt;
        }

        public void AddAdditionalFee(int reservationId, string description, decimal amount)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO AdditionalFees (ReservationID, Description, Amount)
                      SELECT @ID, @Desc, @Amount
                      WHERE EXISTS (SELECT 1 FROM Reservations
                                    WHERE ReservationID = @ID AND Status = 'Checked-In')", con);
                cmd.Parameters.AddWithValue("@ID", reservationId);
                cmd.Parameters.AddWithValue("@Desc", description);
                cmd.Parameters.AddWithValue("@Amount", amount);

                con.Open();
                if (cmd.ExecuteNonQuery() == 0)
                    throw new Exception("Fees can only be added to a checked-in guest.");
            }
        }

        public DataTable GetPayments(int reservationId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT PaymentType, PaymentMethod, Amount FROM DPayments WHERE ReservationID = @ID", con);
                da.SelectCommand.Parameters.AddWithValue("@ID", reservationId);
                da.Fill(dt);
            }
            return dt;
        }
    }
}