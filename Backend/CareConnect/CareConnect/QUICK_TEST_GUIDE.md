# Quick Test Guide - Operating Hours & Slot Generation

## 🚀 Quick Start

### Option 1: PowerShell Script (Easiest)
```powershell
cd "Backend/CareConnect/CareConnect"
.\Test_OperatingHours_API.ps1
```

**Before running:**
- Update `$doctorEmail` and `$doctorPassword` in the script with your doctor credentials
- Make sure backend is running on `http://localhost:5018`

### Option 2: HTTP File (VS Code REST Client)
1. Install "REST Client" extension in VS Code
2. Open `Test_OperatingHours_API.http`
3. Update `@token` after logging in
4. Update `@clinicId` after getting clinics
5. Click "Send Request" above each request

### Option 3: Manual Testing with curl/PowerShell

#### 1. Login
```powershell
$loginBody = @{ email = "doctor@example.com"; password = "Doctor123!" } | ConvertTo-Json
$response = Invoke-RestMethod -Uri "http://localhost:5018/api/auth/login" -Method POST -ContentType "application/json" -Body $loginBody
$token = $response.token
```

#### 2. Get Clinics
```powershell
$headers = @{ "Authorization" = "Bearer $token" }
$clinics = Invoke-RestMethod -Uri "http://localhost:5018/api/doctor/clinics" -Method GET -Headers $headers
$clinicId = $clinics[0].id
```

#### 3. Add Operating Hours
```powershell
$hoursBody = @{
    dayOfWeek = 1  # Monday
    startTime = "09:00:00"
    endTime = "17:00:00"
    isClosed = $false
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5018/api/doctor/clinics/$clinicId/operating-hours" `
    -Method POST -Headers $headers -Body $hoursBody
```

#### 4. Generate Slots
```powershell
Invoke-RestMethod -Uri "http://localhost:5018/api/doctor/clinics/$clinicId/generate-slots" `
    -Method POST -Headers $headers
```

#### 5. Debug (Check Results)
```powershell
$debug = Invoke-RestMethod -Uri "http://localhost:5018/api/doctor/clinics/$clinicId/debug-slots" `
    -Method GET -Headers $headers
$debug | ConvertTo-Json -Depth 10
```

## 📋 Expected Results

### After Adding Operating Hours:
- ✅ Operating hours record created in database
- ✅ Slots automatically generated (if `isClosed = false`)
- ✅ For Monday 9 AM - 5 PM: ~832 slots (16 slots/week × 52 weeks)

### After Generating Slots:
- ✅ Response: `{ message: "...", totalSlotsGenerated: 832 }`
- ✅ Slots visible in database `Slots` table
- ✅ Debug endpoint shows slot count

## 🔍 Troubleshooting

### Issue: "Doctor not found"
**Solution:** Make sure you're logged in as a doctor account, not patient/admin.

### Issue: "Clinic not found"
**Solution:** Create a clinic first using `POST /api/doctor/clinics`

### Issue: "No operating hours found"
**Solution:** Add operating hours first using `POST /api/doctor/clinics/{id}/operating-hours`

### Issue: Slots not generated
**Check:**
1. Backend logs for exceptions
2. Database `Slots` table directly
3. Use debug endpoint: `GET /api/doctor/clinics/{id}/debug-slots`
4. Verify operating hours `IsClosed = false`

### Issue: Foreign Key Constraint Error
**Solution:** 
```powershell
cd "Backend/CareConnect/CareConnect"
dotnet ef database update
```

## 📊 DayOfWeek Reference

| Day | Value | Example JSON |
|-----|-------|--------------|
| Sunday | 0 | `"dayOfWeek": 0` |
| Monday | 1 | `"dayOfWeek": 1` |
| Tuesday | 2 | `"dayOfWeek": 2` |
| Wednesday | 3 | `"dayOfWeek": 3` |
| Thursday | 4 | `"dayOfWeek": 4` |
| Friday | 5 | `"dayOfWeek": 5` |
| Saturday | 6 | `"dayOfWeek": 6` |

## ⏰ TimeSpan Format

Always use: `"HH:mm:ss"`

- ✅ `"09:00:00"` (9 AM)
- ✅ `"17:00:00"` (5 PM)
- ✅ `"13:30:00"` (1:30 PM)
- ❌ `"9:00"` (missing seconds)
- ❌ `"09:00"` (missing seconds)

## 🗄️ Database Verification

```sql
-- Check operating hours
SELECT * FROM OperatingHours WHERE ClinicId = 1;

-- Check slots count
SELECT COUNT(*) FROM Slots WHERE ClinicId = 1;

-- Check slots by date
SELECT Date, COUNT(*) as SlotCount 
FROM Slots 
WHERE ClinicId = 1 
GROUP BY Date 
ORDER BY Date;

-- Check first 10 slots
SELECT TOP 10 * FROM Slots WHERE ClinicId = 1 ORDER BY Date, StartTime;
```

