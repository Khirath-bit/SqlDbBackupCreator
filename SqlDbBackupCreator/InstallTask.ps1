# Parameters
$taskName = "Database Backup"
$exePath  = $PSScriptRoot + "C:\Path\To\DailyJob.exe"   # Change this to your published EXE
$startTime = "03:00"                    # Run time (HH:mm, 24h format)
$arguments  = "run"

# Define the action (what to run)
$action = New-ScheduledTaskAction -Execute $exePath -Argument $arguments

# Define the trigger (when to run — daily at specific time)
$trigger = New-ScheduledTaskTrigger -Daily -At $startTime

# Define the principal (run as the current user, with highest privileges)
$principal = New-ScheduledTaskPrincipal -UserId $env:UserName -LogonType Interactive -RunLevel Highest

# Register the task
Register-ScheduledTask -TaskName $taskName -Action $action -Trigger $trigger -Principal $principal -Force

Write-Host "Task '$taskName' created to run $exePath daily at $startTime"
