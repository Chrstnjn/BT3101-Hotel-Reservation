CREATE PROCEDURE usp_CheckOutReservation
(
    @ReservationID INT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @Found BIT = 0, @TotalPrice DECIMAL(18,2),
            @Charges DECIMAL(18,2), @Paid DECIMAL(18,2),
            @Fees DECIMAL(18,2);

    SELECT @Found = 1, @TotalPrice = TotalPrice
    FROM Reservations
    WHERE ReservationID = @ReservationID AND Status = 'Checked-In';

    IF @Found = 0
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50007, 'Only a Checked-In reservation can be checked out.', 1;
    END

    SELECT @Charges = ISNULL(SUM(Amount), 0)
    FROM Charge WHERE ReservationID = @ReservationID;

    SELECT @Fees = ISNULL(SUM(Amount), 0)
    FROM AdditionalFees WHERE ReservationID = @ReservationID;

    SELECT @Paid = ISNULL(SUM(Amount), 0)
    FROM DPayments WHERE ReservationID = @ReservationID;

    IF @TotalPrice + @Charges + @Fees - @Paid > 0
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50008, 'This reservation still has a balance. Please process the billing first.', 1;
    END

    UPDATE Reservations
    SET Status = 'Checked-Out',
        CheckedOutAt = GETDATE()
    WHERE ReservationID = @ReservationID;

    -- Each room: Reserved if the next guest already paid, otherwise Available
    UPDATE rm
    SET Status = CASE WHEN EXISTS (SELECT 1
                                   FROM ReservationRooms rr
                                   INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
                                   WHERE rr.RoomID = rm.RoomID
                                     AND x.Status = 'Reserved')
                      THEN 'Reserved' ELSE 'Available' END
    FROM Rooms rm
    INNER JOIN ReservationRooms mine ON mine.RoomID = rm.RoomID
    WHERE mine.ReservationID = @ReservationID;

    COMMIT TRANSACTION;
END
GO