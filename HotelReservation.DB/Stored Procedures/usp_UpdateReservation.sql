CREATE PROCEDURE usp_UpdateReservation
(
    @ReservationID INT,
    @RoomID INT,
    @RoomIDs VARCHAR(500),
    @ValidIDType VARCHAR(50) = NULL,
    @ValidIDNumber VARCHAR(50) = NULL,
    @CheckInDate DATETIME,
    @CheckOutDate DATETIME,
    @NumberOfGuests INT,
    @TotalNights INT,
    @RatePerNight DECIMAL(18,2),
    @TotalPrice DECIMAL(18,2)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM Reservations
                   WHERE ReservationID = @ReservationID AND Status = 'Pending Downpayment')
        THROW 50004, 'Only a reservation that is waiting for a downpayment can be edited.', 1;

    DECLARE @Rooms TABLE (RoomID INT PRIMARY KEY);

    INSERT INTO @Rooms (RoomID)
    SELECT DISTINCT CAST(value AS INT)
    FROM STRING_SPLIT(@RoomIDs, ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM @Rooms)
        THROW 50001, 'Please select at least one room.', 1;

    IF EXISTS (SELECT 1
               FROM @Rooms t
               LEFT JOIN Rooms r ON r.RoomID = t.RoomID
                                AND r.IsActive = 1
                                AND r.Status <> 'Under Maintenance'
               WHERE r.RoomID IS NULL)
        THROW 50001, 'One of the selected rooms is no longer available.', 1;

    -- Overlap check, ignoring this reservation itself
    IF EXISTS (SELECT 1
               FROM ReservationRooms rr
               INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
               INNER JOIN @Rooms t ON t.RoomID = rr.RoomID
               WHERE x.ReservationID <> @ReservationID
                 AND x.Status IN ('Reserved', 'Checked-In')
                 AND @CheckInDate < x.CheckOutDate
                 AND @CheckOutDate > x.CheckInDate)
        THROW 50001, 'One of the selected rooms is already booked for those dates.', 1;

    IF (SELECT SUM(rt.NumberOfPersons)
        FROM @Rooms t
        INNER JOIN Rooms r ON r.RoomID = t.RoomID
        INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID) < @NumberOfGuests
        THROW 50002, 'The selected rooms cannot hold that many guests.', 1;

    BEGIN TRANSACTION;

    UPDATE Reservations
    SET RoomID = @RoomID,
        ValidIDType = @ValidIDType,
        ValidIDNumber = @ValidIDNumber,
        CheckInDate = @CheckInDate,
        CheckOutDate = @CheckOutDate,
        NumberOfGuests = @NumberOfGuests,
        TotalNights = @TotalNights,
        RatePerNight = @RatePerNight,
        TotalPrice = @TotalPrice,
        PaymentDueDate = CAST(@CheckOutDate AS DATE)
    WHERE ReservationID = @ReservationID;

    DELETE FROM ReservationRooms WHERE ReservationID = @ReservationID;

    INSERT INTO ReservationRooms (ReservationID, RoomID, RatePerNight)
    SELECT @ReservationID, r.RoomID, rt.PricePerNight
    FROM @Rooms t
    INNER JOIN Rooms r ON r.RoomID = t.RoomID
    INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID;

    COMMIT TRANSACTION;
END