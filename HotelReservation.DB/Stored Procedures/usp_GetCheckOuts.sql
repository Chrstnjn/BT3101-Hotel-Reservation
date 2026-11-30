CREATE PROCEDURE usp_GetCheckOuts
AS
BEGIN
    SET NOCOUNT ON;

    EXEC usp_ApplyLateCharges;

    SELECT
        r.ReservationID,
        r.ReservationNumber,
        g.FirstName + ' ' + g.LastName AS GuestName,
        g.PhoneNumber,

        (SELECT STRING_AGG(CAST(m.RoomNumber AS VARCHAR(20)), ', ')
                WITHIN GROUP (ORDER BY CAST(m.RoomNumber AS INT))
         FROM ReservationRooms rr
         INNER JOIN Rooms m ON m.RoomID = rr.RoomID
         WHERE rr.ReservationID = r.ReservationID) AS RoomNumber,

        (SELECT STRING_AGG('(' + CAST(x.Cnt AS VARCHAR(10)) + 'x) ' + x.RoomTypeName, ', ')
                WITHIN GROUP (ORDER BY x.RoomTypeName)
         FROM (SELECT t.RoomTypeName, COUNT(*) AS Cnt
               FROM ReservationRooms rr
               INNER JOIN Rooms m ON m.RoomID = rr.RoomID
               INNER JOIN RoomTypes t ON t.RoomTypeID = m.RoomTypeID
               WHERE rr.ReservationID = r.ReservationID
               GROUP BY t.RoomTypeName) x) AS RoomTypeName,

        r.CheckInDate,
        r.CheckOutDate,
        ISNULL(r.CheckedInAt, r.CheckInDate) AS CheckedInAt,
        r.NumberOfGuests,
        r.TotalNights,
        r.TotalPrice,
        ISNULL(c.TotalCharges, 0) AS Charges,
        ISNULL(af.TotalFees, 0) AS AdditionalCharge,
        ISNULL(p.TotalPaid, 0) AS Paid,
        r.TotalPrice + ISNULL(c.TotalCharges, 0) + ISNULL(af.TotalFees, 0) - ISNULL(p.TotalPaid, 0) AS Balance,
        r.PaymentDueDate,
        nx.NextCheckInDate,
        CASE WHEN nx.NextCheckInDate IS NOT NULL
              AND GETDATE() >= DATEADD(HOUR, 12, CAST(CAST(r.CheckOutDate AS DATE) AS DATETIME))
             THEN 1 ELSE 0 END AS MustLeave,
        r.Status
    FROM Reservations r
    INNER JOIN Guests g ON r.GuestID = g.GuestID
    LEFT JOIN (SELECT ReservationID, SUM(Amount) AS TotalPaid
               FROM DPayments GROUP BY ReservationID) p ON p.ReservationID = r.ReservationID
    LEFT JOIN (SELECT ReservationID, SUM(Amount) AS TotalCharges
               FROM Charge GROUP BY ReservationID) c ON c.ReservationID = r.ReservationID
    LEFT JOIN (SELECT ReservationID, SUM(Amount) AS TotalFees
               FROM AdditionalFees GROUP BY ReservationID) af ON af.ReservationID = r.ReservationID
    OUTER APPLY
    (
        SELECT TOP 1 n.CheckInDate AS NextCheckInDate
        FROM ReservationRooms mine
        INNER JOIN ReservationRooms nr ON nr.RoomID = mine.RoomID
                                      AND nr.ReservationID <> r.ReservationID
        INNER JOIN Reservations n ON n.ReservationID = nr.ReservationID
        WHERE mine.ReservationID = r.ReservationID
          AND n.Status = 'Reserved'
          AND CAST(n.CheckInDate AS DATE) >= CAST(r.CheckOutDate AS DATE)
        ORDER BY n.CheckInDate
    ) nx
    WHERE r.Status = 'Checked-In'
    ORDER BY r.CheckOutDate ASC;
END
GO