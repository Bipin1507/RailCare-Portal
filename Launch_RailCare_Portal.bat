@echo off
title RailCare - Smart Railway Assistance Portal
echo =========================================================================
echo    RailCare - Smart Train Coach Cleanliness & Maintenance Portal
echo    Your Comfort, Our Responsibility.
echo =========================================================================
echo.
echo Starting RailCare Web Application...
echo.

cd /d "%~dp0RailCare.Web"

echo Starting server on http://localhost:5118 ...
start "" "http://localhost:5118"
dotnet run --launch-profile "http"

pause
