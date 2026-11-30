CREATE PROCEDURE usp_GetReservations
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.ReservationID,
        r.GuestID,
        r.RoomID,
        r.RatePerNight,
        r.ReservationNumber,
        g.FirstName + ' ' + g.LastName AS GuestName,
        g.PhoneNumber,

        COALESCE(
            (SELECT STRING_AGG(CAST(m.RoomNumber AS VARCHAR(20)), ', ')
                    WITHIN GROUP (ORDER BY CAST(m.RoomNumber AS INT))
             FROM ReservationRooms rr
             INNER JOIN Rooms m ON m.RoomID = rr.RoomID
             WHERE rr.ReservationID = r.ReservationID),
            CAST(pm.RoomNumber AS VARCHAR(20))) AS RoomNumber,

        COALESCE(
            (SELECT STRING_AGG('(' + CAST(x.Cnt AS VARCHAR(10)) + 'x) ' + x.RoomTypeName, ', ')
                    WITHIN GROUP (ORDER BY x.RoomTypeName)
             FROM (SELECT t.RoomTypeName, COUNT(*) AS Cnt
                   FROM ReservationRooms rr
                   INNER JOIN Rooms m ON m.RoomID = rr.RoomID
                   INNER JOIN RoomTypes t ON t.RoomTypeID = m.RoomTypeID
                   WHERE rr.ReservationID = r.ReservationID
                   GROUP BY t.RoomTypeName) x),
            '(1x) ' + pt.RoomTypeName) AS RoomTypeName,

        r.ValidIDType,
        r.ValidIDNumber,
        r.CheckInDate,
        r.CheckOutDate,
        r.NumberOfGuests,
        r.TotalNights,
        r.TotalPrice,
        r.Status
    FROM Reservations r
    INNER JOIN Guests g ON r.GuestID = g.GuestID
    INNER JOIN Rooms pm ON pm.RoomID = r.RoomID
    INNER JOIN RoomTypes pt ON pt.RoomTypeID = pm.RoomTypeID
    ORDER BY r.CreatedDate DESC;
END