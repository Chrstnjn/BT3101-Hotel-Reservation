CREATE PROCEDURE usp_TransferRooms
(
    @ReservationID INT,
    @RoomIDs VARCHAR(500),
    @Reason VARCHAR(300)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CheckIn DATETIME, @CheckOut DATETIME, @Guests INT, @Nights INT;

    SELECT @CheckIn = CheckInDate, @CheckOut = CheckOutDate,
           @Guests = NumberOfGuests, @Nights = TotalNights
    FROM Reservations
    WHERE ReservationID = @ReservationID AND Status = 'Reserved';

    IF @CheckIn IS NULL
        THROW 50020, 'Only a Reserved reservation can transfer rooms.', 1;

    DECLARE @New TABLE (RoomID INT PRIMARY KEY);
    INSERT INTO @New (RoomID)
    SELECT DISTINCT CAST(value AS INT)
    FROM STRING_SPLIT(@RoomIDs, ',') WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM @New)
        THROW 50021, 'Please select at least one room.', 1;

    IF EXISTS (SELECT 1 FROM @New n
               LEFT JOIN Rooms r ON r.RoomID = n.RoomID
                                AND r.IsActive = 1
                                AND r.Status NOT LIKE '%Maintenance%'
               WHERE r.RoomID IS NULL)
        THROW 50022, 'One of the selected rooms is not available.', 1;

    IF EXISTS (SELECT 1
               FROM ReservationRooms rr
               INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
               INNER JOIN @New n ON n.RoomID = rr.RoomID
               WHERE x.ReservationID <> @ReservationID
                 AND x.Status IN ('Reserved', 'Checked-In')
                 AND @CheckIn < x.CheckOutDate
                 AND @CheckOut > x.CheckInDate)
        THROW 50023, 'One of the selected rooms is already booked for those dates.', 1;

    IF (SELECT SUM(rt.NumberOfPersons) FROM @New n
        INNER JOIN Rooms r ON r.RoomID = n.RoomID
        INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID) < @Guests
        THROW 50024, 'The selected rooms cannot hold that many guests.', 1;

    DECLARE @Old TABLE (RoomID INT PRIMARY KEY);
    INSERT INTO @Old SELECT RoomID FROM ReservationRooms WHERE ReservationID = @ReservationID;

    DECLARE @OldNos VARCHAR(200), @NewNos VARCHAR(200), @Rate DECIMAL(18,2);

    SELECT @OldNos = STRING_AGG(CAST(r.RoomNumber AS VARCHAR(20)), ', ')
    FROM @Old o INNER JOIN Rooms r ON r.RoomID = o.RoomID;

    SELECT @NewNos = STRING_AGG(CAST(r.RoomNumber AS VARCHAR(20)), ', '),
           @Rate = SUM(rt.PricePerNight)
    FROM @New n INNER JOIN Rooms r ON r.RoomID = n.RoomID
    INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID;

    BEGIN TRANSACTION;

    DELETE FROM ReservationRooms WHERE ReservationID = @ReservationID;

    INSERT INTO ReservationRooms (ReservationID, RoomID, RatePerNight)
    SELECT @ReservationID, r.RoomID, rt.PricePerNight
    FROM @New n INNER JOIN Rooms r ON r.RoomID = n.RoomID
    INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID;

    UPDATE Reservations
    SET RoomID = (SELECT TOP 1 RoomID FROM @New ORDER BY RoomID),
        RatePerNight = @Rate,
        TotalPrice = @Rate * @Nights
    WHERE ReservationID = @ReservationID;

    -- Old rooms: free again unless another paid reservation holds them
    UPDATE r SET Status = CASE WHEN EXISTS
        (SELECT 1 FROM ReservationRooms rr
         INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
         WHERE rr.RoomID = r.RoomID AND x.Status = 'Reserved')
        THEN 'Reserved' ELSE 'Available' END
    FROM Rooms r INNER JOIN @Old o ON o.RoomID = r.RoomID
    WHERE r.Status = 'Reserved' AND r.RoomID NOT IN (SELECT RoomID FROM @New);

    -- New rooms: Reserved if free
    UPDATE Rooms SET Status = 'Reserved'
    WHERE Status = 'Available' AND RoomID IN (SELECT RoomID FROM @New);

    INSERT INTO RoomTransfers (ReservationID, OldRooms, NewRooms, Reason)
    VALUES (@ReservationID, @OldNos, @NewNos, @Reason);

    COMMIT TRANSACTION;
END
GO