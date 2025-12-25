# PowerShell script to test Operating Hours and Slot Generation APIs
# Make sure the backend is running on http://localhost:5018

$baseUrl = "http://localhost:5018"
$doctorEmail = "doctor@example.com"
$doctorPassword = "Doctor123!"

Write-Host "=== Testing Operating Hours and Slot Generation APIs ===" -ForegroundColor Cyan

# Step 1: Login as Doctor
Write-Host "`n1. Logging in as doctor..." -ForegroundColor Yellow
$loginBody = @{
    email = $doctorEmail
    password = $doctorPassword
} | ConvertTo-Json

try {
    $loginResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" `
        -Method POST `
        -ContentType "application/json" `
        -Body $loginBody
    
    $token = $loginResponse.token
    Write-Host "✓ Login successful! Token received." -ForegroundColor Green
    Write-Host "  User: $($loginResponse.user.email)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Login failed!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.ErrorDetails.Message) {
        Write-Host "  Details: $($_.ErrorDetails.Message)" -ForegroundColor Red
    }
    exit 1
}

$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}

# Step 2: Get My Clinics
Write-Host "`n2. Getting doctor's clinics..." -ForegroundColor Yellow
try {
    $clinics = Invoke-RestMethod -Uri "$baseUrl/api/doctor/clinics" `
        -Method GET `
        -Headers $headers
    
    if ($clinics.Count -eq 0) {
        Write-Host "✗ No clinics found. Please create a clinic first." -ForegroundColor Red
        exit 1
    }
    
    $clinicId = $clinics[0].id
    Write-Host "✓ Found $($clinics.Count) clinic(s)" -ForegroundColor Green
    Write-Host "  Using Clinic ID: $clinicId" -ForegroundColor Gray
    Write-Host "  Clinic Name: $($clinics[0].name)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Failed to get clinics!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Step 3: Add Operating Hours for Monday (9 AM - 5 PM)
Write-Host "`n3. Adding operating hours for Monday (9 AM - 5 PM)..." -ForegroundColor Yellow
$mondayHours = @{
    dayOfWeek = 1  # Monday
    startTime = "09:00:00"
    endTime = "17:00:00"
    isClosed = $false
} | ConvertTo-Json

try {
    $mondayResponse = Invoke-RestMethod -Uri "$baseUrl/api/doctor/clinics/$clinicId/operating-hours" `
        -Method POST `
        -Headers $headers `
        -Body $mondayHours
    
    $mondayHoursId = $mondayResponse.id
    Write-Host "✓ Monday operating hours added successfully!" -ForegroundColor Green
    Write-Host "  Hours ID: $mondayHoursId" -ForegroundColor Gray
    Write-Host "  Message: $($mondayResponse.message)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Failed to add Monday operating hours!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.ErrorDetails.Message) {
        Write-Host "  Details: $($_.ErrorDetails.Message)" -ForegroundColor Red
    }
}

# Step 4: Add Operating Hours for Wednesday (9 AM - 4 PM)
Write-Host "`n4. Adding operating hours for Wednesday (9 AM - 4 PM)..." -ForegroundColor Yellow
$wednesdayHours = @{
    dayOfWeek = 3  # Wednesday
    startTime = "09:00:00"
    endTime = "16:00:00"
    isClosed = $false
} | ConvertTo-Json

try {
    $wednesdayResponse = Invoke-RestMethod -Uri "$baseUrl/api/doctor/clinics/$clinicId/operating-hours" `
        -Method POST `
        -Headers $headers `
        -Body $wednesdayHours
    
    $wednesdayHoursId = $wednesdayResponse.id
    Write-Host "✓ Wednesday operating hours added successfully!" -ForegroundColor Green
    Write-Host "  Hours ID: $wednesdayHoursId" -ForegroundColor Gray
    Write-Host "  Message: $($wednesdayResponse.message)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Failed to add Wednesday operating hours!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.ErrorDetails.Message) {
        Write-Host "  Details: $($_.ErrorDetails.Message)" -ForegroundColor Red
    }
}

# Step 5: Get Clinic Details to verify
Write-Host "`n5. Getting clinic details..." -ForegroundColor Yellow
try {
    $clinicDetails = Invoke-RestMethod -Uri "$baseUrl/api/doctor/clinics/$clinicId" `
        -Method GET `
        -Headers $headers
    
    Write-Host "✓ Clinic details retrieved!" -ForegroundColor Green
    Write-Host "  Operating Hours Count: $($clinicDetails.operatingHours.Count)" -ForegroundColor Gray
    foreach ($oh in $clinicDetails.operatingHours) {
        $dayName = [System.DayOfWeek]$oh.dayOfWeek
        Write-Host "    - $dayName : $($oh.startTime) to $($oh.endTime) (Closed: $($oh.isClosed))" -ForegroundColor Gray
    }
} catch {
    Write-Host "✗ Failed to get clinic details!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
}

# Step 6: Generate Slots Manually
Write-Host "`n6. Generating slots for all operating hours..." -ForegroundColor Yellow
try {
    $generateResponse = Invoke-RestMethod -Uri "$baseUrl/api/doctor/clinics/$clinicId/generate-slots" `
        -Method POST `
        -Headers $headers
    
    Write-Host "✓ Slots generated successfully!" -ForegroundColor Green
    Write-Host "  Message: $($generateResponse.message)" -ForegroundColor Gray
    Write-Host "  Total Slots Generated: $($generateResponse.totalSlotsGenerated)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Failed to generate slots!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.ErrorDetails.Message) {
        Write-Host "  Details: $($_.ErrorDetails.Message)" -ForegroundColor Red
    }
}

# Step 7: Debug Slots (check what was generated)
Write-Host "`n7. Debugging slots and operating hours..." -ForegroundColor Yellow
try {
    $debugResponse = Invoke-RestMethod -Uri "$baseUrl/api/doctor/clinics/$clinicId/debug-slots" `
        -Method GET `
        -Headers $headers
    
    Write-Host "✓ Debug information retrieved!" -ForegroundColor Green
    Write-Host "  Operating Hours: $($debugResponse.operatingHoursCount)" -ForegroundColor Gray
    Write-Host "  Total Slots: $($debugResponse.slotsCount)" -ForegroundColor Gray
    Write-Host "`n  Operating Hours Details:" -ForegroundColor Cyan
    foreach ($oh in $debugResponse.operatingHours) {
        Write-Host "    - $($oh.dayOfWeek) ($($oh.dayOfWeekInt)): $($oh.startTime) to $($oh.endTime) (Closed: $($oh.isClosed))" -ForegroundColor Gray
    }
    if ($debugResponse.slotsByDate.Count -gt 0) {
        Write-Host "`n  Slots by Date (first 5 dates):" -ForegroundColor Cyan
        $debugResponse.slotsByDate | Select-Object -First 5 | ForEach-Object {
            Write-Host "    - $($_.date) ($($_.dayOfWeek)): $($_.count) slots" -ForegroundColor Gray
        }
    }
} catch {
    Write-Host "✗ Failed to get debug information!" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.ErrorDetails.Message) {
        Write-Host "  Details: $($_.ErrorDetails.Message)" -ForegroundColor Red
    }
}

Write-Host "`n=== Test Complete ===" -ForegroundColor Cyan
Write-Host "`nNext Steps:" -ForegroundColor Yellow
Write-Host "1. Check the database Slots table to verify slots were created" -ForegroundColor White
Write-Host "2. Use a patient account to test booking with these slots" -ForegroundColor White
Write-Host "3. Check backend logs for any errors during slot generation" -ForegroundColor White

