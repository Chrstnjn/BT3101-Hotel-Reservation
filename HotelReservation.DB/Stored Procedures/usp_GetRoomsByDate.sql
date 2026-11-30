CREATE PROCEDURE usp_GetRoomsByDate
(
    @Date DATE
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        rm.RoomID,
        rm.RoomNumber,
        t.RoomTypeName,
        t.NumberOfBeds,
        t.NumberOfPersons,
        t.PricePerNight,
        rm.Description,
        CASE
            WHEN rm.Status = 'Under Maintenance' THEN 'Under Maintenance'
            WHEN EXISTS (SELECT 1
                         FROM ReservationRooms rr
                         INNER JOIN Reservations r ON r.ReservationID = rr.ReservationID
                         WHERE rr.RoomID = rm.RoomID
                           AND r.Status = 'Checked-In'
                           AND CAST(r.CheckInDate AS DATE) <= @Date
                           AND CAST(r.CheckOutDate AS DATE) > @Date)
                THEN 'Checked-In'
            WHEN EXISTS (SELECT 1
                         FROM ReservationRooms rr
                         INNER JOIN Reservations r ON r.ReservationID = rr.ReservationID
                         WHERE rr.RoomID = rm.RoomID
                           AND r.Status = 'Reserved'
                           AND CAST(r.CheckInDate AS DATE) <= @Date
                           AND CAST(r.CheckOutDate AS DATE) > @Date)
                THEN 'Reserved'
            ELSE 'Available'
        END AS Status
    FROM Rooms rm
    INNER JOIN RoomTypes t ON t.RoomTypeID = rm.RoomTypeID
    ORDER BY rm.RoomNumber;
END