CREATE PROCEDURE usp_ConfirmDownpayment
(
    @ReservationID INT,
    @Amount DECIMAL(18,2),
    @PaymentMethod VARCHAR(30)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @Found BIT = 0, @TotalPrice DECIMAL(18,2),
            @CheckIn DATETIME, @CheckOut DATETIME;

    SELECT @Found = 1, @TotalPrice = TotalPrice,
           @CheckIn = CheckInDate, @CheckOut = CheckOutDate
    FROM Reservations
    WHERE ReservationID = @ReservationID AND Status = 'Pending Downpayment';

    IF @Found = 0
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50002, 'This reservation is not waiting for a downpayment.', 1;
    END

    IF @Amount < ROUND(@TotalPrice * 0.5, 2)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50012, 'The downpayment must be at least 50% of the total price.', 1;
    END

    -- Nobody else paid for any of these rooms on the same dates first
    IF EXISTS (SELECT 1
               FROM ReservationRooms mine
               INNER JOIN ReservationRooms rr ON rr.RoomID = mine.RoomID
                                             AND rr.ReservationID <> @ReservationID
               INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
               WHERE mine.ReservationID = @ReservationID
                 AND x.Status IN ('Reserved', 'Checked-In')
                 AND @CheckIn < x.CheckOutDate
                 AND @CheckOut > x.CheckInDate)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50003, 'One of the rooms was already taken by another guest for those dates.', 1;
    END

    -- Mark each room Reserved only if it is free right now
    UPDATE Rooms
    SET Status = 'Reserved'
    WHERE Status = 'Available'
      AND RoomID IN (SELECT RoomID FROM ReservationRooms
                     WHERE ReservationID = @ReservationID);

    INSERT INTO DPayments (ReservationID, PaymentType, PaymentMethod, Amount)
    VALUES (@ReservationID, 'Downpayment', @PaymentMethod, @Amount);

    UPDATE Reservations
    SET Status = 'Reserved'
    WHERE ReservationID = @ReservationID;

    COMMIT TRANSACTION;
END
GO