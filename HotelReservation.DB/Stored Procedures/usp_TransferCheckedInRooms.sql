CREATE PROCEDURE usp_TransferCheckedInRooms
(
    @ReservationID INT,
    @RoomIDs VARCHAR(500),
    @Reason VARCHAR(300)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CheckOut DATETIME, @CheckedInAt DATETIME, @Guests INT,
            @Nights INT, @OldRate DECIMAL(18,2), @Found BIT = 0;

    SELECT @Found = 1, @CheckOut = CheckOutDate,
           @CheckedInAt = ISNULL(CheckedInAt, CheckInDate),
           @Guests = NumberOfGuests, @Nights = TotalNights, @OldRate = RatePerNight
    FROM Reservations
    WHERE ReservationID = @ReservationID AND Status = 'Checked-In';

    IF @Found = 0
        THROW 50030, 'Only a Checked-In guest can be transferred here.', 1;

    DECLARE @Now DATETIME = GETDATE();
    DECLARE @To DATETIME = CASE WHEN @CheckOut > @Now THEN @CheckOut
                                ELSE DATEADD(DAY, 1, CAST(@Now AS DATE)) END;

    DECLARE @New TABLE (RoomID INT PRIMARY KEY);
    INSERT INTO @New (RoomID)
    SELECT DISTINCT CAST(value AS INT)
    FROM STRING_SPLIT(@RoomIDs, ',') WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM @New)
        THROW 50031, 'Please select at least one room.', 1;

    DECLARE @Old TABLE (RoomID INT PRIMARY KEY);
    INSERT INTO @Old SELECT RoomID FROM ReservationRooms WHERE ReservationID = @ReservationID;

    -- Rooms must exist, be active, not under maintenance, and not occupied by someone else
    IF EXISTS (SELECT 1 FROM @New n
               LEFT JOIN Rooms r ON r.RoomID = n.RoomID
                                AND r.IsActive = 1
                                AND r.Status NOT LIKE '%Maintenance%'
                                AND (r.Status <> 'Checked-In' OR r.RoomID IN (SELECT RoomID FROM @Old))
               WHERE r.RoomID IS NULL)
        THROW 50032, 'One of the selected rooms is not available.', 1;

    -- No other paid or checked-in booking on those rooms until check-out
    IF EXISTS (SELECT 1
               FROM ReservationRooms rr
               INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
               INNER JOIN @New n ON n.RoomID = rr.RoomID
               WHERE x.ReservationID <> @ReservationID
                 AND x.Status IN ('Reserved', 'Checked-In')
                 AND @Now < x.CheckOutDate
                 AND @To > x.CheckInDate)
        THROW 50033, 'One of the selected rooms is booked by another guest.', 1;

    IF (SELECT SUM(rt.NumberOfPersons) FROM @New n
        INNER JOIN Rooms r ON r.RoomID = n.RoomID
        INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID) < @Guests
        THROW 50034, 'The selected rooms cannot hold that many guests.', 1;

    DECLARE @OldNos VARCHAR(200), @NewNos VARCHAR(200), @NewRate DECIMAL(18,2);

    SELECT @OldNos = STRING_AGG(CAST(r.RoomNumber AS VARCHAR(20)), ', ')
    FROM @Old o INNER JOIN Rooms r ON r.RoomID = o.RoomID;

    SELECT @NewNos = STRING_AGG(CAST(r.RoomNumber AS VARCHAR(20)), ', '),
           @NewRate = SUM(rt.PricePerNight)
    FROM @New n INNER JOIN Rooms r ON r.RoomID = n.RoomID
    INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID;

    -- Nights already stayed are charged at the old rate, the rest at the new rate
    DECLARE @Used INT = DATEDIFF(DAY, CAST(@CheckedInAt AS DATE), CAST(@Now AS DATE));
    IF @Used < 0 SET @Used = 0;
    IF @Used > @Nights SET @Used = @Nights;
    DECLARE @NewTotal DECIMAL(18,2) = @OldRate * @Used + @NewRate * (@Nights - @Used);

    BEGIN TRANSACTION;

    DELETE FROM ReservationRooms WHERE ReservationID = @ReservationID;

    INSERT INTO ReservationRooms (ReservationID, RoomID, RatePerNight)
    SELECT @ReservationID, r.RoomID, rt.PricePerNight
    FROM @New n INNER JOIN Rooms r ON r.RoomID = n.RoomID
    INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID;

    UPDATE Reservations
    SET RoomID = (SELECT TOP 1 RoomID FROM @New ORDER BY RoomID),
        RatePerNight = @NewRate,
        TotalPrice = @NewTotal
    WHERE ReservationID = @ReservationID;

    -- Old rooms are released (Reserved again if the next guest already paid)
    UPDATE r SET Status = CASE WHEN EXISTS
        (SELECT 1 FROM ReservationRooms rr
         INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
         WHERE rr.RoomID = r.RoomID AND x.Status = 'Reserved')
        THEN 'Reserved' ELSE 'Available' END
    FROM Rooms r INNER JOIN @Old o ON o.RoomID = r.RoomID
    WHERE r.RoomID NOT IN (SELECT RoomID FROM @New);

    -- New rooms are now occupied
    UPDATE Rooms SET Status = 'Checked-In'
    WHERE RoomID IN (SELECT RoomID FROM @New);

    INSERT INTO RoomTransfers (ReservationID, OldRooms, NewRooms, Reason)
    VALUES (@ReservationID, @OldNos, @NewNos, @Reason);

    COMMIT TRANSACTION;
END
GO