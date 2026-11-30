CREATE TABLE RoomTransfers
(
    TransferID INT IDENTITY(1,1) PRIMARY KEY,
    ReservationID INT NOT NULL REFERENCES Reservations(ReservationID),
    OldRooms VARCHAR(200) NOT NULL,
    NewRooms VARCHAR(200) NOT NULL,
    Reason VARCHAR(300) NOT NULL,
    TransferredAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO