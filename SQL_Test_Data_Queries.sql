-- ============================================
-- CareConnect Test Data SQL Queries
-- Run these queries in order to populate test data
-- Assumes: User ID 2 = Patient, User ID 3 = Doctor
-- 
-- EXECUTION ORDER:
-- 1. Update/Create Patient Profile (Step 1)
-- 2. Update/Create Doctor Profile and Verify (Step 2)
-- 3. Insert Clinics (Step 3)
-- 4. Insert Operating Hours (Step 4)
-- 5. Insert Availability Slots (Step 5)
-- 6. Insert Appointments (Step 6)
-- 7. Insert Medical History (Step 7)
-- 8. Insert Reviews (Step 8)
-- 9. Insert Chat Messages (Step 9)
-- 10. Insert Notifications (Step 10)
-- 11. Insert Complaints (Step 11)
-- 
-- Run verification queries at the end to check data
-- ============================================

-- STEP 1: Insert Patient Profile (User ID 2)
-- First, get the Patient ID (assuming it exists, if not, create it)
-- If Patient doesn't exist, uncomment and run:
/*
INSERT INTO Patients (UserId, FirstName, LastName, DateOfBirth, PhoneNumber, Address)
VALUES (2, 'John', 'Doe', '1990-05-15', '+1234567890', '123 Main Street, City, Country');
*/

-- If Patient already exists, update it:
UPDATE Patients 
SET FirstName = 'John', 
    LastName = 'Doe', 
    DateOfBirth = '1990-05-15', 
    PhoneNumber = '+1234567890', 
    Address = '123 Main Street, City, Country'
WHERE UserId = 2;

-- STEP 2: Insert Doctor Profile (User ID 3) and Verify
-- If Doctor doesn't exist, uncomment and run:
/*
INSERT INTO Doctors (UserId, FirstName, LastName, Specialty, LicenseNumber, Bio, IsVerified, Rating)
VALUES (3, 'Dr. Sarah', 'Smith', 'Cardiology', 'LIC123456', 'Experienced cardiologist with 15 years of practice. Specialized in heart diseases and preventive care.', 1, 4.5);
*/

-- If Doctor already exists, update and verify:
UPDATE Doctors 
SET FirstName = 'Dr. Sarah', 
    LastName = 'Smith', 
    Specialty = 'Cardiology', 
    LicenseNumber = 'LIC123456', 
    Bio = 'Experienced cardiologist with 15 years of practice. Specialized in heart diseases and preventive care.',
    IsVerified = 1,
    Rating = 4.5
WHERE UserId = 3;

-- STEP 3: Insert Clinics for Doctor (User ID 3)
-- Get DoctorId first, then insert clinics
DECLARE @DoctorId INT = (SELECT Id FROM Doctors WHERE UserId = 3);
DECLARE @PatientId INT = (SELECT Id FROM Patients WHERE UserId = 2);

-- Insert Clinic 1
INSERT INTO Clinics (DoctorId, Name, Address, City, Country, PhoneNumber, Email, LocationEmbedCode, IsVerified)
VALUES (@DoctorId, 'City Medical Center', '456 Health Avenue', 'New York', 'USA', '+1234567891', 'clinic1@careconnect.com', '<iframe src="https://www.google.com/maps/embed?pb=..." width="600" height="450"></iframe>', 1);

-- Insert Clinic 2
INSERT INTO Clinics (DoctorId, Name, Address, City, Country, PhoneNumber, Email, LocationEmbedCode, IsVerified)
VALUES (@DoctorId, 'Downtown Clinic', '789 Wellness Street', 'New York', 'USA', '+1234567892', 'clinic2@careconnect.com', '<iframe src="https://www.google.com/maps/embed?pb=..." width="600" height="450"></iframe>', 1);

-- STEP 4: Insert Operating Hours for Clinics
DECLARE @Clinic1Id INT = (SELECT Id FROM Clinics WHERE DoctorId = @DoctorId AND Name = 'City Medical Center');
DECLARE @Clinic2Id INT = (SELECT Id FROM Clinics WHERE DoctorId = @DoctorId AND Name = 'Downtown Clinic');

-- Operating Hours for Clinic 1 (Monday to Friday, 9 AM - 5 PM)
INSERT INTO OperatingHours (ClinicId, DayOfWeek, StartTime, EndTime, IsClosed)
VALUES 
(@Clinic1Id, 1, '09:00:00', '17:00:00', 0), -- Monday
(@Clinic1Id, 2, '09:00:00', '17:00:00', 0), -- Tuesday
(@Clinic1Id, 3, '09:00:00', '17:00:00', 0), -- Wednesday
(@Clinic1Id, 4, '09:00:00', '17:00:00', 0), -- Thursday
(@Clinic1Id, 5, '09:00:00', '17:00:00', 0), -- Friday
(@Clinic1Id, 6, '00:00:00', '00:00:00', 1), -- Saturday (Closed)
(@Clinic1Id, 0, '00:00:00', '00:00:00', 1); -- Sunday (Closed)

-- Operating Hours for Clinic 2 (Monday to Saturday, 10 AM - 6 PM)
INSERT INTO OperatingHours (ClinicId, DayOfWeek, StartTime, EndTime, IsClosed)
VALUES 
(@Clinic2Id, 1, '10:00:00', '18:00:00', 0), -- Monday
(@Clinic2Id, 2, '10:00:00', '18:00:00', 0), -- Tuesday
(@Clinic2Id, 3, '10:00:00', '18:00:00', 0), -- Wednesday
(@Clinic2Id, 4, '10:00:00', '18:00:00', 0), -- Thursday
(@Clinic2Id, 5, '10:00:00', '18:00:00', 0), -- Friday
(@Clinic2Id, 6, '10:00:00', '14:00:00', 0), -- Saturday
(@Clinic2Id, 0, '00:00:00', '00:00:00', 1); -- Sunday (Closed)

-- STEP 5: Insert Availability Slots (for next 7 days - enough for testing)
DECLARE @Today DATE = CAST(GETDATE() AS DATE);
DECLARE @Tomorrow DATE = DATEADD(DAY, 1, @Today);
DECLARE @DayAfter DATE = DATEADD(DAY, 2, @Today);
DECLARE @NextWeek DATE = DATEADD(DAY, 7, @Today);

-- Create availability for Clinic 1 (Monday to Friday, 9 AM - 5 PM, hourly slots)
-- Tomorrow - 9 AM to 4 PM (8 slots)
INSERT INTO Availabilities (DoctorId, ClinicId, Date, StartTime, EndTime, IsAvailable, MaxBookings) VALUES
(@DoctorId, @Clinic1Id, @Tomorrow, '09:00:00', '10:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @Tomorrow, '10:00:00', '11:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @Tomorrow, '11:00:00', '12:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @Tomorrow, '12:00:00', '13:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @Tomorrow, '13:00:00', '14:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @Tomorrow, '14:00:00', '15:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @Tomorrow, '15:00:00', '16:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @Tomorrow, '16:00:00', '17:00:00', 1, 2);

-- Day after tomorrow
INSERT INTO Availabilities (DoctorId, ClinicId, Date, StartTime, EndTime, IsAvailable, MaxBookings) VALUES
(@DoctorId, @Clinic1Id, @DayAfter, '09:00:00', '10:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @DayAfter, '10:00:00', '11:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @DayAfter, '11:00:00', '12:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @DayAfter, '12:00:00', '13:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @DayAfter, '13:00:00', '14:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @DayAfter, '14:00:00', '15:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @DayAfter, '15:00:00', '16:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @DayAfter, '16:00:00', '17:00:00', 1, 2);

-- Next week
INSERT INTO Availabilities (DoctorId, ClinicId, Date, StartTime, EndTime, IsAvailable, MaxBookings) VALUES
(@DoctorId, @Clinic1Id, @NextWeek, '09:00:00', '10:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @NextWeek, '10:00:00', '11:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @NextWeek, '11:00:00', '12:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @NextWeek, '12:00:00', '13:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @NextWeek, '13:00:00', '14:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @NextWeek, '14:00:00', '15:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @NextWeek, '15:00:00', '16:00:00', 1, 2),
(@DoctorId, @Clinic1Id, @NextWeek, '16:00:00', '17:00:00', 1, 2);

-- Create availability for Clinic 2 (Monday to Saturday, 10 AM - 6 PM, hourly slots)
-- Tomorrow - 10 AM to 5 PM (8 slots)
INSERT INTO Availabilities (DoctorId, ClinicId, Date, StartTime, EndTime, IsAvailable, MaxBookings) VALUES
(@DoctorId, @Clinic2Id, @Tomorrow, '10:00:00', '11:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @Tomorrow, '11:00:00', '12:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @Tomorrow, '12:00:00', '13:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @Tomorrow, '13:00:00', '14:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @Tomorrow, '14:00:00', '15:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @Tomorrow, '15:00:00', '16:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @Tomorrow, '16:00:00', '17:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @Tomorrow, '17:00:00', '18:00:00', 1, 2);

-- Day after tomorrow
INSERT INTO Availabilities (DoctorId, ClinicId, Date, StartTime, EndTime, IsAvailable, MaxBookings) VALUES
(@DoctorId, @Clinic2Id, @DayAfter, '10:00:00', '11:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @DayAfter, '11:00:00', '12:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @DayAfter, '12:00:00', '13:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @DayAfter, '13:00:00', '14:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @DayAfter, '14:00:00', '15:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @DayAfter, '15:00:00', '16:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @DayAfter, '16:00:00', '17:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @DayAfter, '17:00:00', '18:00:00', 1, 2);

-- Next week
INSERT INTO Availabilities (DoctorId, ClinicId, Date, StartTime, EndTime, IsAvailable, MaxBookings) VALUES
(@DoctorId, @Clinic2Id, @NextWeek, '10:00:00', '11:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @NextWeek, '11:00:00', '12:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @NextWeek, '12:00:00', '13:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @NextWeek, '13:00:00', '14:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @NextWeek, '14:00:00', '15:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @NextWeek, '15:00:00', '16:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @NextWeek, '16:00:00', '17:00:00', 1, 2),
(@DoctorId, @Clinic2Id, @NextWeek, '17:00:00', '18:00:00', 1, 2);

-- STEP 6: Insert Appointments (Various statuses and dates)
-- Past Completed Appointment
INSERT INTO Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, StartTime, EndTime, Status, Notes, CreatedAt)
VALUES (@PatientId, @DoctorId, @Clinic1Id, DATEADD(DAY, -30, @Today), '10:00:00', '11:00:00', 3, 'Regular checkup', DATEADD(DAY, -35, GETDATE()));

-- Past Completed Appointment 2
INSERT INTO Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, StartTime, EndTime, Status, Notes, CreatedAt)
VALUES (@PatientId, @DoctorId, @Clinic2Id, DATEADD(DAY, -15, @Today), '14:00:00', '15:00:00', 3, 'Follow-up visit', DATEADD(DAY, -20, GETDATE()));

-- Upcoming Confirmed Appointment (Tomorrow)
INSERT INTO Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, StartTime, EndTime, Status, Notes, CreatedAt)
VALUES (@PatientId, @DoctorId, @Clinic1Id, DATEADD(DAY, 1, @Today), '11:00:00', '12:00:00', 1, 'Annual checkup scheduled', DATEADD(DAY, -5, GETDATE()));

-- Upcoming Confirmed Appointment (Next Week)
INSERT INTO Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, StartTime, EndTime, Status, Notes, CreatedAt)
VALUES (@PatientId, @DoctorId, @Clinic2Id, DATEADD(DAY, 7, @Today), '15:00:00', '16:00:00', 1, 'Cardiac consultation', DATEADD(DAY, -3, GETDATE()));

-- Cancelled Appointment
INSERT INTO Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, StartTime, EndTime, Status, Notes, CreatedAt)
VALUES (@PatientId, @DoctorId, @Clinic1Id, DATEADD(DAY, -10, @Today), '13:00:00', '14:00:00', 2, 'Patient cancelled', DATEADD(DAY, -15, GETDATE()));

-- STEP 7: Insert Medical History Records
-- Medical History 1 (from past appointment)
INSERT INTO MedicalHistory (PatientId, DoctorId, VisitDate, Diagnosis, Treatment, Prescription, Notes, CreatedAt)
VALUES (@PatientId, @DoctorId, DATEADD(DAY, -30, @Today), 'Hypertension', 'Prescribed medication and lifestyle changes', 'Lisinopril 10mg daily', 'Patient shows improvement in blood pressure readings', DATEADD(DAY, -30, GETDATE()));

-- Medical History 2
INSERT INTO MedicalHistory (PatientId, DoctorId, VisitDate, Diagnosis, Treatment, Prescription, Notes, CreatedAt)
VALUES (@PatientId, @DoctorId, DATEADD(DAY, -15, @Today), 'Routine Checkup', 'Physical examination completed', 'No medication needed', 'All vitals normal, continue current treatment', DATEADD(DAY, -15, GETDATE()));

-- Medical History 3 (Patient added themselves)
INSERT INTO MedicalHistory (PatientId, DoctorId, VisitDate, Diagnosis, Treatment, Prescription, Notes, CreatedAt)
VALUES (@PatientId, @DoctorId, DATEADD(DAY, -60, @Today), 'General Consultation', 'General health check', 'Multivitamin supplement', 'Patient notes from previous visit', DATEADD(DAY, -60, GETDATE()));

-- STEP 8: Insert Reviews
-- Review 1
INSERT INTO Reviews (PatientId, DoctorId, Rating, Comment, CreatedAt)
VALUES (@PatientId, @DoctorId, 5, 'Excellent doctor! Very professional and caring. Explained everything clearly.', DATEADD(DAY, -25, GETDATE()));

-- Review 2
INSERT INTO Reviews (PatientId, DoctorId, Rating, Comment, CreatedAt)
VALUES (@PatientId, @DoctorId, 4, 'Good experience overall. The clinic is well-maintained and staff is friendly.', DATEADD(DAY, -10, GETDATE()));

-- Update Doctor Rating (average of reviews)
UPDATE Doctors 
SET Rating = (
    SELECT CAST(AVG(CAST(Rating AS DECIMAL(4,2))) AS DECIMAL(4,2))
    FROM Reviews 
    WHERE DoctorId = @DoctorId
)
WHERE Id = @DoctorId;

-- STEP 9: Insert Chat Messages (Patient-Doctor conversation)
DECLARE @PatientUserId INT = 2;
DECLARE @DoctorUserId INT = 3;

-- Chat messages from Patient to Doctor
INSERT INTO ChatMessages (SenderId, ReceiverId, Message, SentAt, IsRead)
VALUES 
(@PatientUserId, @DoctorUserId, 'Hello Doctor, I have a question about my medication.', DATEADD(HOUR, -24, GETDATE()), 1),
(@PatientUserId, @DoctorUserId, 'When should I take the medication?', DATEADD(HOUR, -23, GETDATE()), 1),
(@PatientUserId, @DoctorUserId, 'Thank you for the clarification!', DATEADD(HOUR, -20, GETDATE()), 1);

-- Chat messages from Doctor to Patient
INSERT INTO ChatMessages (SenderId, ReceiverId, Message, SentAt, IsRead)
VALUES 
(@DoctorUserId, @PatientUserId, 'Hello! You should take it in the morning with breakfast.', DATEADD(HOUR, -22, GETDATE()), 1),
(@DoctorUserId, @PatientUserId, 'If you have any other questions, feel free to ask.', DATEADD(HOUR, -21, GETDATE()), 1),
(@DoctorUserId, @PatientUserId, 'You are welcome! See you at your next appointment.', DATEADD(HOUR, -19, GETDATE()), 0); -- Unread message

-- STEP 10: Insert Notifications
-- Notifications for Patient (User ID 2)
INSERT INTO Notifications (UserId, Title, Message, Type, IsRead, CreatedAt)
VALUES 
(2, 'Appointment Booked', 'Your appointment with Dr. Sarah Smith has been confirmed for tomorrow at 11:00 AM', 0, 0, DATEADD(DAY, -5, GETDATE())),
(2, 'Appointment Reminder', 'Reminder: You have an appointment tomorrow at 11:00 AM', 2, 0, DATEADD(DAY, -1, GETDATE())),
(2, 'New Message', 'You have a new message from Dr. Sarah Smith', 4, 0, DATEADD(HOUR, -19, GETDATE())),
(2, 'Review Received', 'Thank you for your review!', 5, 1, DATEADD(DAY, -10, GETDATE()));

-- Notifications for Doctor (User ID 3)
INSERT INTO Notifications (UserId, Title, Message, Type, IsRead, CreatedAt)
VALUES 
(3, 'Appointment Booked', 'New appointment booked with John Doe on ' + CONVERT(VARCHAR, DATEADD(DAY, 1, @Today), 23) + ' at 11:00 AM', 0, 1, DATEADD(DAY, -5, GETDATE())),
(3, 'New Review', 'You received a 5-star review from John Doe', 5, 1, DATEADD(DAY, -25, GETDATE())),
(3, 'New Message', 'You have a new message from John Doe', 4, 0, DATEADD(HOUR, -24, GETDATE())),
(3, 'Appointment Cancelled', 'Appointment with John Doe on ' + CONVERT(VARCHAR, DATEADD(DAY, -10, @Today), 23) + ' has been cancelled', 1, 1, DATEADD(DAY, -15, GETDATE()));

-- STEP 11: Insert Complaints (for Admin testing)
-- Complaint 1 (Pending)
INSERT INTO Complaints (PatientId, DoctorId, Subject, Description, Status, CreatedAt)
VALUES (@PatientId, @DoctorId, 'Long waiting time', 'Had to wait for more than an hour past the scheduled appointment time', 0, DATEADD(DAY, -20, GETDATE()));

-- Complaint 2 (Resolved)
INSERT INTO Complaints (PatientId, DoctorId, Subject, Description, Status, CreatedAt, ResolvedAt)
VALUES (@PatientId, @DoctorId, 'Billing issue', 'Charged incorrectly for the consultation', 2, DATEADD(DAY, -40, GETDATE()), DATEADD(DAY, -35, GETDATE()));

-- Complaint 3 (In Progress)
INSERT INTO Complaints (PatientId, DoctorId, Subject, Description, Status, CreatedAt)
VALUES (@PatientId, @DoctorId, 'Service quality', 'The clinic facilities need improvement', 1, DATEADD(DAY, -5, GETDATE()));

-- ============================================
-- VERIFICATION QUERIES (Run these to check data)
-- ============================================

-- Check Patient Data
SELECT * FROM Patients WHERE UserId = 2;

-- Check Doctor Data
SELECT * FROM Doctors WHERE UserId = 3;

-- Check Clinics
SELECT * FROM Clinics WHERE DoctorId = @DoctorId;

-- Check Operating Hours
SELECT oh.*, c.Name as ClinicName 
FROM OperatingHours oh
INNER JOIN Clinics c ON oh.ClinicId = c.Id
WHERE c.DoctorId = @DoctorId;

-- Check Availability
SELECT COUNT(*) as TotalAvailabilitySlots FROM Availabilities WHERE DoctorId = @DoctorId;

-- Check Appointments
SELECT a.*, p.FirstName + ' ' + p.LastName as PatientName, d.FirstName + ' ' + d.LastName as DoctorName, c.Name as ClinicName
FROM Appointments a
INNER JOIN Patients p ON a.PatientId = p.Id
INNER JOIN Doctors d ON a.DoctorId = d.Id
INNER JOIN Clinics c ON a.ClinicId = c.Id
WHERE a.PatientId = @PatientId OR a.DoctorId = @DoctorId;

-- Check Medical History
SELECT * FROM MedicalHistory WHERE PatientId = @PatientId;

-- Check Reviews
SELECT r.*, p.FirstName + ' ' + p.LastName as PatientName, d.FirstName + ' ' + d.LastName as DoctorName
FROM Reviews r
INNER JOIN Patients p ON r.PatientId = p.Id
INNER JOIN Doctors d ON r.DoctorId = d.Id;

-- Check Chat Messages
SELECT * FROM ChatMessages WHERE SenderId = 2 OR ReceiverId = 2 OR SenderId = 3 OR ReceiverId = 3;

-- Check Notifications
SELECT * FROM Notifications WHERE UserId IN (2, 3);

-- Check Complaints
SELECT c.*, p.FirstName + ' ' + p.LastName as PatientName, d.FirstName + ' ' + d.LastName as DoctorName
FROM Complaints c
LEFT JOIN Patients p ON c.PatientId = p.Id
LEFT JOIN Doctors d ON c.DoctorId = d.Id;

