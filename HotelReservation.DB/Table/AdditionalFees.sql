CREATE TABLE AdditionalFees
(
    FeeID INT IDENTITY(1,1) PRIMARY KEY,
    ReservationID INT NOT NULL REFERENCES Reservations(ReservationID),
    Description VARCHAR(300) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO