CREATE PROCEDURE usp_ApplyLateCharges
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FeePerHour DECIMAL(18,2) = 500;   -- fee per hour late
    DECLARE @CheckOutHour INT = 12;            -- check-out time (12 = 12:00 PM)
    DECLARE @GraceMinutes INT = 0;             -- free minutes
    DECLARE @Now DATETIME = GETDATE();

    DECLARE @Overdue TABLE
    (
        ReservationID INT PRIMARY KEY,
        DueTime DATETIME,
        HoursLate INT,
        Amount DECIMAL(18,2)
    );

    INSERT INTO @Overdue (ReservationID, DueTime, HoursLate, Amount)
    SELECT y.ReservationID, y.DueTime, y.HoursLate,
           -- every full 24 hours = the rate of ALL the rooms,
           -- the rest is hourly but never more than that rate
           (y.HoursLate / 24) * y.RatePerNight
             + CASE WHEN (y.HoursLate % 24) * @FeePerHour > y.RatePerNight
                    THEN y.RatePerNight
                    ELSE (y.HoursLate % 24) * @FeePerHour END
    FROM
    (
        SELECT x.ReservationID, x.DueTime, x.RatePerNight,
               CAST(CEILING((DATEDIFF(MINUTE, x.DueTime, @Now) - @GraceMinutes) / 60.0) AS INT) AS HoursLate
        FROM
        (
            SELECT r.ReservationID,
                   -- total rate per night of every room of the reservation
                   ISNULL((SELECT SUM(rr.RatePerNight)
                           FROM ReservationRooms rr
                           WHERE rr.ReservationID = r.ReservationID),
                          r.RatePerNight) AS RatePerNight,
                   DATEADD(HOUR, @CheckOutHour, CAST(CAST(r.CheckOutDate AS DATE) AS DATETIME)) AS DueTime
            FROM Reservations r
            WHERE r.Status = 'Checked-In'
              -- already paid at billing = the charge is frozen
              AND NOT EXISTS (SELECT 1 FROM DPayments p
                              WHERE p.ReservationID = r.ReservationID
                                AND p.PaymentType = 'Full Payment')
        ) x
        WHERE DATEDIFF(MINUTE, x.DueTime, @Now) > @GraceMinutes
    ) y;

    -- The charge already exists: it grows with the hours
    UPDATE c
    SET c.Amount = o.Amount,
        c.Description = 'Overdue ' + CAST(o.HoursLate AS VARCHAR(10)) + ' hour(s) since '
                        + FORMAT(o.DueTime, 'MMM dd, yyyy hh:mm tt'),
        c.ChargedDate = @Now
    FROM Charge c
    INNER JOIN @Overdue o ON o.ReservationID = c.ReservationID
    WHERE c.ChargeType = 'Overdue'
      AND o.Amount > 0;                       -- Charge.Amount must be greater than 0

    -- First charge
    INSERT INTO Charge (ReservationID, ChargeType, Description, Amount)
    SELECT o.ReservationID, 'Overdue',
           'Overdue ' + CAST(o.HoursLate AS VARCHAR(10)) + ' hour(s) since '
               + FORMAT(o.DueTime, 'MMM dd, yyyy hh:mm tt'),
           o.Amount
    FROM @Overdue o
    WHERE o.Amount > 0
      AND NOT EXISTS (SELECT 1 FROM Charge c
                      WHERE c.ReservationID = o.ReservationID
                        AND c.ChargeType = 'Overdue');
END