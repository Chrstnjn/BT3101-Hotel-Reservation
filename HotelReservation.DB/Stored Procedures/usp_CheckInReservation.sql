CREATE PROCEDURE usp_CheckInReservation
(
    @ReservationID INT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM Reservations
                   WHERE ReservationID = @ReservationID AND Status = 'Reserved')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50006, 'Only a Reserved reservation can be checked in.', 1;
    END

    -- Cannot check in before the check-in date
    IF EXISTS (SELECT 1 FROM Reservations
               WHERE ReservationID = @ReservationID
                 AND CAST(CheckInDate AS DATE) > CAST(GETDATE() AS DATE))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50030, 'This reservation cannot be checked in before its check-in date.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM ReservationRooms WHERE ReservationID = @ReservationID)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50015, 'This reservation has no rooms.', 1;
    END

    -- Every room must be empty
    IF EXISTS (SELECT 1
               FROM ReservationRooms mine
               INNER JOIN ReservationRooms rr ON rr.RoomID = mine.RoomID
                                             AND rr.ReservationID <> @ReservationID
               INNER JOIN Reservations x ON x.ReservationID = rr.ReservationID
               WHERE mine.ReservationID = @ReservationID
                 AND x.Status = 'Checked-In')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50014, 'The previous guest has not checked out of one of these rooms yet.', 1;
    END

    UPDATE Rooms
    SET Status = 'Checked-In'
    WHERE RoomID IN (SELECT RoomID FROM ReservationRooms
                     WHERE ReservationID = @ReservationID);

    UPDATE Reservations
    SET Status = 'Checked-In',
        CheckedInAt = GETDATE()
    WHERE ReservationID = @ReservationID;

    COMMIT TRANSACTION;
END