# Debugging Operating Hours and Slot Generation

## Common Issues and Solutions

### 1. **DayOfWeek Enum Issue**
The `DayOfWeek` enum in C# uses:
- `0 = Sunday`
- `1 = Monday`
- `2 = Tuesday`
- `3 = Wednesday`
- `4 = Thursday`
- `5 = Friday`
- `6 = Saturday`

**Problem**: If you're sending a string like "Monday" instead of the number `1`, it will fail.

**Solution**: Always send the numeric value (0-6) in the JSON request.

### 2. **TimeSpan Format Issue**
TimeSpan must be in format: `"HH:mm:ss"` (e.g., `"09:00:00"`)

**Problem**: If you send `"9:00"` or `"09:00"` without seconds, it might fail.

**Solution**: Always use full format: `"09:00:00"` for 9 AM, `"17:00:00"` for 5 PM.

### 3. **Database Transaction Issue**
If slot generation fails after adding operating hours, the operating hours might be saved but slots not created.

**Check**: Look at the backend logs for exceptions during `GenerateSlotsFromOperatingHours`.

### 4. **Foreign Key Constraint Issue**
If you get foreign key errors, make sure:
- The clinic exists and belongs to the doctor
- The doctor exists in the database
- The migration has been applied (`dotnet ef database update`)

## Testing Steps

### Step 1: Check Backend is Running
```powershell
# Check if backend is running on port 5018
curl http://localhost:5018/api/health
```

### Step 2: Login and Get Token
```powershell
# Use the test script or HTTP file provided
# Make sure you have a doctor account in the database
```

### Step 3: Test Add Operating Hours
Use the provided test files:
- `Test_OperatingHours_API.http` (for VS Code REST Client)
- `Test_OperatingHours_API.ps1` (for PowerShell)

### Step 4: Check Database
```sql
-- Check if operating hours were added
SELECT * FROM OperatingHours WHERE ClinicId = 1;

-- Check if slots were generated
SELECT COUNT(*) FROM Slots WHERE ClinicId = 1;
SELECT TOP 10 * FROM Slots WHERE ClinicId = 1 ORDER BY Date, StartTime;
```

### Step 5: Check Backend Logs
Look for:
- Any exceptions during slot generation
- Foreign key constraint errors
- TimeSpan parsing errors
- DayOfWeek enum errors

## Expected Behavior

1. **When adding operating hours:**
   - Operating hours record is created
   - Slots are automatically generated (if `isClosed = false`)
   - For Monday 9 AM - 5 PM, should generate ~16 slots per week × 52 weeks = ~832 slots

2. **When updating operating hours:**
   - Old slots (without bookings) are deleted
   - New slots are regenerated
   - Slots with bookings are marked as unavailable

3. **When generating slots manually:**
   - All operating hours for the clinic are processed
   - Slots are generated for the next 52 weeks
   - Returns count of generated slots

## Debugging Endpoint

Add this temporary endpoint to `DoctorController.cs` for debugging:

```csharp
[HttpGet("clinics/{id}/debug-slots")]
public async Task<IActionResult> DebugSlots(int id)
{
    var userId = GetCurrentUserId();
    var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
    if (doctor == null)
    {
        return NotFound("Doctor not found.");
    }

    var clinic = await _context.Clinics
        .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

    if (clinic == null)
    {
        return NotFound("Clinic not found.");
    }

    var operatingHours = await _context.OperatingHours
        .Where(oh => oh.ClinicId == clinic.Id)
        .ToListAsync();

    var slots = await _context.Slots
        .Where(s => s.ClinicId == clinic.Id)
        .ToListAsync();

    return Ok(new
    {
        clinicId = clinic.Id,
        clinicName = clinic.Name,
        operatingHoursCount = operatingHours.Count,
        operatingHours = operatingHours.Select(oh => new
        {
            id = oh.Id,
            dayOfWeek = oh.DayOfWeek.ToString(),
            startTime = oh.StartTime.ToString(),
            endTime = oh.EndTime.ToString(),
            isClosed = oh.IsClosed
        }),
        slotsCount = slots.Count,
        slotsByDate = slots.GroupBy(s => s.Date).Select(g => new
        {
            date = g.Key.ToString("yyyy-MM-dd"),
            count = g.Count()
        })
    });
}
```

## Common Error Messages

### "Doctor not found"
- User is not logged in as a doctor
- Token is invalid or expired
- User doesn't have a Doctor record

### "Clinic not found"
- Clinic ID doesn't exist
- Clinic doesn't belong to the logged-in doctor

### "No operating hours found"
- Clinic has no operating hours
- All operating hours are marked as `isClosed = true`

### Foreign Key Constraint Error
- Migration not applied
- Database schema mismatch
- Check migration status: `dotnet ef migrations list`

