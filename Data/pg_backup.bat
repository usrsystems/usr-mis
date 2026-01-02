@echo off

REM "Set following backup parameters to take backup"
SET db_name=SomaliaUSR
SET db_port=5435
SET PGPASSWORD=@Admin890
SET host_name=localhost
SET user_name=postgres
SET pg_dump_path="C:\Program Files\PostgreSQL\14\bin\pg_dump.exe"  
SET target_backup_path=C:\Files\DatabaseBackups\
SET file_format=c
SET other_pg_dump_flags=--blobs --verbose -c 

REM Fetch Current System Date and set month,day and year variables
for /f "tokens=1-4 delims=/ " %%i in ("%date%") do (
     set dow=%%i
     set month=%%j
     set day=%%k
     set year=%%l
   )
for /f "tokens=1-3 delims=: " %%i in ("%time%") do (
	set hour=%%i
	set min=%%j
	set sec=%%k
)


REM Creating string for backup file name
for /f "delims=" %%i in ('dir "%target_backup_path%" /b/a-d ^| find /v /c "::"') do set count=%%i
set /a count=%count%+1 
set datestr=backup_%year%_%month%_%day%_%hour%_%min%
echo datestr
REM Backup File name
set BACKUP_FILE=%db_name%_%datestr%.backup

REM :> Executing command to backup database
%pg_dump_path% --host=%host_name% -p %db_port% -U %user_name% --format=%file_format%  %other_pg_dump_flags% -f %target_backup_path%%BACKUP_FILE%  %db_name% 