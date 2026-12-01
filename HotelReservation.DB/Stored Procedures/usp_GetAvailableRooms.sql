CREATE PROCEDURE usp_GetAvailableRooms
(
    @Date DATE
)
AS
BEGIN
    SET NOCOUNT ON;

    -- One night starting on @Date: check-in 1:00 PM, check-out 12:00 PM next day
    DECLARE @CheckIn  DATETIME = DATEADD(HOUR, 13, CAST(@Date AS DATETIME));
    DECLARE @CheckOut DATETIME = DATEADD(HOUR, 12, DATEADD(DAY, 1, CAST(@Date AS DATETIME)));

    SELECT
        rm.RoomID,
        rm.RoomNumber,
        rt.RoomTypeName,
        rt.NumberOfBeds,
        rt.NumberOfPersons,
        rt.PricePerNight
    FROM Rooms rm
    INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID
    WHERE rm.IsActive = 1
      AND rt.IsActive = 1
      AND rm.Status NOT LIKE '%Maintenance%'
      AND NOT EXISTS
      (
          SELECT 1
          FROM ReservationRooms rr
          INNER JOIN Reservations r ON r.ReservationID = rr.ReservationID
          WHERE rr.RoomID = rm.RoomID
            AND r.Status IN ('Reserved', 'Checked-In')
            AND r.CheckInDate < @CheckOut
            AND CASE
                    -- Guest is still inside after the check-out time: room is still taken today
                    WHEN r.Status = 'Checked-In' AND r.CheckOutDate < GETDATE()
                        THEN DATEADD(DAY, 1, CAST(GETDATE() AS DATE))
                    ELSE r.CheckOutDate
                END > @CheckIn
      )
    ORDER BY CAST(rm.RoomNumber AS INT);
END