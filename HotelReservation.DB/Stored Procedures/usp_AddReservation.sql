CREATE PROCEDURE usp_AddReservation
(
    @GuestID INT,
    @RoomID INT,                    -- primary (first) room
    @RoomIDs VARCHAR(500),          -- all rooms, e.g. '12,5,9'
    @ValidIDType VARCHAR(50) = NULL,
    @ValidIDNumber VARCHAR(50) = NULL,
    @CheckInDate DATETIME,
    @CheckOutDate DATETIME,
    @NumberOfGuests INT,
    @TotalNights INT,
    @RatePerNight DECIMAL(18,2),    -- combined rate of all rooms
    @TotalPrice DECIMAL(18,2)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Rooms TABLE (RoomID INT PRIMARY KEY);

    INSERT INTO @Rooms (RoomID)
    SELECT DISTINCT CAST(value AS INT)
    FROM STRING_SPLIT(@RoomIDs, ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM @Rooms)
        THROW 50001, 'Please select at least one room.', 1;

    -- Every room must exist, be active, and not be under maintenance
    IF EXISTS (SELECT 1
               FROM @Rooms t
               LEFT JOIN Rooms r ON r.RoomID = t.RoomID
                                AND r.IsActive = 1
                                AND r.Status <> 'Under Maintenance'
               WHERE r.RoomID IS NULL)
        THROW 50001, 'One of the selected rooms is not available.', 1;

    -- The dates must not overlap with a paid or checked-in reservation
    IF EXISTS (SELECT 1
               FROM ReservationRooms rr
               INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
               INNER JOIN @Rooms t ON t.RoomID = rr.RoomID
               WHERE x.Status IN ('Reserved', 'Checked-In')
                 AND @CheckInDate < x.CheckOutDate
                 AND @CheckOutDate > x.CheckInDate)
        THROW 50001, 'One of the selected rooms is already booked for those dates.', 1;

    -- The rooms must be able to hold all the guests
    IF (SELECT SUM(rt.NumberOfPersons)
        FROM @Rooms t
        INNER JOIN Rooms r ON r.RoomID = t.RoomID
        INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID) < @NumberOfGuests
        THROW 50002, 'The selected rooms cannot hold that many guests.', 1;

    BEGIN TRANSACTION;

    INSERT INTO Reservations
        (GuestID, RoomID, ValidIDType, ValidIDNumber, CheckInDate, CheckOutDate,
         NumberOfGuests, TotalNights, RatePerNight, TotalPrice, Status, PaymentDueDate)
    VALUES
        (@GuestID, @RoomID, @ValidIDType, @ValidIDNumber, @CheckInDate, @CheckOutDate,
         @NumberOfGuests, @TotalNights, @RatePerNight, @TotalPrice, 'Pending Downpayment',
         CAST(@CheckOutDate AS DATE));

    DECLARE @NewReservationID INT = SCOPE_IDENTITY();

    INSERT INTO ReservationRooms (ReservationID, RoomID, RatePerNight)
    SELECT @NewReservationID, r.RoomID, rt.PricePerNight
    FROM @Rooms t
    INNER JOIN Rooms r ON r.RoomID = t.RoomID
    INNER JOIN RoomTypes rt ON rt.RoomTypeID = r.RoomTypeID;

    COMMIT TRANSACTION;

    SELECT ReservationNumber
    FROM Reservations
    WHERE ReservationID = @NewReservationID;
END