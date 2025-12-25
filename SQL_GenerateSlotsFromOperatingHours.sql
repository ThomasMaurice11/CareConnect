-- SQL Script to Generate Slots from Existing Operating Hours
-- This script generates 30-minute slots for all operating hours for the next 52 weeks (1 year)
-- Run this script if you've added operating hours directly to the database

DECLARE @SlotDurationMinutes INT = 30;
DECLARE @WeeksToGenerate INT = 52;
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

-- Cursor to iterate through all operating hours
DECLARE @OperatingHoursId INT;
DECLARE @ClinicId INT;
DECLARE @DoctorId INT;
DECLARE @DayOfWeek INT;
DECLARE @StartTime TIME;
DECLARE @EndTime TIME;
DECLARE @IsClosed BIT;

DECLARE operatingHours_cursor CURSOR FOR
SELECT 
    oh.Id,
    oh.ClinicId,
    c.DoctorId,
    oh.DayOfWeek,
    oh.StartTime,
    oh.EndTime,
    oh.IsClosed
FROM OperatingHours oh
INNER JOIN Clinics c ON oh.ClinicId = c.Id
WHERE oh.IsClosed = 0;

OPEN operatingHours_cursor;
FETCH NEXT FROM operatingHours_cursor INTO @OperatingHoursId, @ClinicId, @DoctorId, @DayOfWeek, @StartTime, @EndTime, @IsClosed;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @Week INT = 0;
    
    WHILE @Week < @WeeksToGenerate
    BEGIN
        -- Calculate the date for this day of week
        DECLARE @DaysUntilTargetDay INT = (@DayOfWeek - DATEPART(WEEKDAY, @Today) + 7) % 7;
        IF @DaysUntilTargetDay = 0 AND @Week = 0
        BEGIN
            SET @DaysUntilTargetDay = 7; -- If today is the target day, move to next week
        END
        
        DECLARE @SlotDate DATE = DATEADD(DAY, @DaysUntilTargetDay + (@Week * 7), @Today);
        
        -- Generate slots for this day
        DECLARE @CurrentTime TIME = @StartTime;
        
        WHILE @CurrentTime < @EndTime
        BEGIN
            DECLARE @SlotEndTime TIME = DATEADD(MINUTE, @SlotDurationMinutes, @CurrentTime);
            IF @SlotEndTime > @EndTime
            BEGIN
                SET @SlotEndTime = @EndTime;
            END
            
            -- Check if slot already exists
            IF NOT EXISTS (
                SELECT 1 FROM Slots 
                WHERE DoctorId = @DoctorId 
                  AND ClinicId = @ClinicId 
                  AND OperatingHoursId = @OperatingHoursId
                  AND Date = @SlotDate
                  AND StartTime = @CurrentTime
                  AND EndTime = @SlotEndTime
            )
            BEGIN
                INSERT INTO Slots (DoctorId, ClinicId, OperatingHoursId, Date, StartTime, EndTime, IsAvailable, MaxBookings, CurrentBookings)
                VALUES (@DoctorId, @ClinicId, @OperatingHoursId, @SlotDate, @CurrentTime, @SlotEndTime, 1, 1, 0);
            END
            
            SET @CurrentTime = @SlotEndTime;
        END
        
        SET @Week = @Week + 1;
    END
    
    FETCH NEXT FROM operatingHours_cursor INTO @OperatingHoursId, @ClinicId, @DoctorId, @DayOfWeek, @StartTime, @EndTime, @IsClosed;
END

CLOSE operatingHours_cursor;
DEALLOCATE operatingHours_cursor;

PRINT 'Slots generation completed!';

