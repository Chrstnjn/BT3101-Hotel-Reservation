CREATE TABLE ReservationRooms
(
    ReservationRoomID INT IDENTITY(1,1) PRIMARY KEY,
    ReservationID INT NOT NULL,
    RoomID INT NOT NULL,
    RatePerNight DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_ResRooms_Reservations FOREIGN KEY (ReservationID) REFERENCES Reservations(ReservationID),
    CONSTRAINT FK_ResRooms_Rooms FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
);

