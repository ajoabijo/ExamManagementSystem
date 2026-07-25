# Exam Management System

# 

# A full-stack interview machine-test solution built with Angular 20, ASP.NET Core 8 Web API, Entity Framework Core 8, and SQL Server.

# 

# The application records a student's exam result, supports multiple subjects, calculates the total mark and PASS/FAIL status automatically, saves the result into ExamMaster and ExamDtls, and displays saved records immediately.

# 

# 1\. Assignment requirements implemented

# 

# Student selection using autocomplete

# 

# Student search by name or email

# 

# Selected student field displays the student name only

# 

# Four-digit exam-year textbox

# 

# Subject selection using autocomplete

# 

# Marks validation from 0 to 100

# 

# Whole-number marks only

# 

# Multiple subjects in one exam

# 

# Duplicate-subject prevention

# 

# Automatic total-mark calculation

# 

# Automatic PASS/FAIL calculation

# 

# PASS only when every subject has marks greater than or equal to 25

# 

# Atomic save to ExamMaster and ExamDtls

# 

# Unique StudentID + ExamYear validation

# 

# Unique student-email validation

# 

# Saved-result table updated immediately after saving

# 

# Refresh saved records from the database

# 

# Expandable subject-level result breakdown

# 

# Meaningful HTTP 400, 404, 409, and 500 responses

# 

# Responsive and professional user interface

# 

# 2\. Technology stack

# 

# Layer

# 

# Technology

# 

# Frontend

# 

# Angular 20, TypeScript, Reactive Forms, HttpClient

# 

# Backend

# 

# ASP.NET Core 8 Web API, C#

# 

# Data access

# 

# Entity Framework Core 8

# 

# Database

# 

# Microsoft SQL Server

# 

# API documentation

# 

# Swagger / OpenAPI

# 

# 3\. Project structure

# 

# ExamManagementSystem-Verified/

# ├── Database/

# │   └── SchemaAndData.sql

# │

# ├── Backend/

# │   └── ExamManagementApi/

# │       ├── Controllers/

# │       ├── Data/

# │       ├── Dtos/

# │       ├── Infrastructure/

# │       ├── Models/

# │       ├── Services/

# │       ├── Properties/

# │       ├── Program.cs

# │       ├── appsettings.json

# │       └── ExamManagementApi.csproj

# │

# ├── Frontend/

# │   └── exam-management-ui/

# │       ├── src/app/components/

# │       ├── src/app/models/

# │       ├── src/app/services/

# │       ├── proxy.conf.json

# │       ├── angular.json

# │       └── package.json

# │

# ├── ExamManagementSystem.sln

# ├── README.md

# └── VERIFICATION\_REPORT.md

# 

# The README contains the commands and documentation required to run and test the project. The complete frontend, backend, and SQL source code remains inside the folders shown above.

# 

# 4\. Prerequisites

# 

# Install the following before running the project:

# 

# Visual Studio 2022 or the .NET 8 SDK

# 

# SQL Server or SQL Server Express

# 

# SQL Server Management Studio

# 

# Node.js and npm

# 

# Angular CLI is installed automatically through the project dependencies when npm install or npm ci is executed

# 

# Verify the tools:

# 

# dotnet --version

# node --version

# npm --version

# 

# The backend must report a .NET 8 SDK.

# 

# 5\. Database setup

# 

# 5.1 Execute the database script

# 

# Open SQL Server Management Studio and run:

# 

# Database\\SchemaAndData.sql

# 

# The script:

# 

# Creates ExamManagementDb when it does not exist

# 

# Recreates the four application tables

# 

# Creates primary keys and foreign keys

# 

# Creates unique and check constraints

# 

# Inserts sample students and subjects

# 

# Creates the TR\_ExamDtls\_RecalculateMaster trigger

# 

# Recalculates TotalMark and PassOrFail when exam-detail rows change

# 

# Important: Re-running the script deletes and recreates the four application tables. Existing exam data will be removed. Use it only for setup and machine-test verification.

# 

# 5.2 Tables

# 

# StudentMst

# SubjectMst

# ExamMaster

# ExamDtls

# 

# 5.3 Important database constraints

# 

# Rule

# 

# Database protection

# 

# Student name length 5–250

# 

# Check constraint

# 

# Student email must be unique

# 

# Unique index

# 

# Subject name must not be blank

# 

# Check constraint

# 

# Subject name must be unique

# 

# Unique index

# 

# Exam year must be 1900–2100

# 

# Check constraint

# 

# Student and exam year must be unique

# 

# Unique constraint

# 

# Marks must be 0–100

# 

# Check constraint

# 

# Subject cannot be repeated in one exam

# 

# Unique constraint

# 

# PASS/FAIL must contain a valid value

# 

# Check constraint

# 

# 5.4 Verify the database

# 

# USE ExamManagementDb;

# 

# SELECT \*

# FROM dbo.StudentMst

# ORDER BY StudentName;

# 

# SELECT \*

# FROM dbo.SubjectMst

# ORDER BY SubjectName;

# 

# SELECT \*

# FROM dbo.ExamMaster

# ORDER BY MasterID DESC;

# 

# SELECT \*

# FROM dbo.ExamDtls

# ORDER BY DtlsID DESC;

# 

# To view master and subject details together:

# 

# USE ExamManagementDb;

# 

# SELECT

# &#x20;   em.MasterID,

# &#x20;   sm.StudentName,

# &#x20;   sm.Mail,

# &#x20;   em.ExamYear,

# &#x20;   sub.SubjectName,

# &#x20;   ed.Marks,

# &#x20;   em.TotalMark,

# &#x20;   em.PassOrFail,

# &#x20;   em.CreateTime

# FROM dbo.ExamMaster em

# INNER JOIN dbo.StudentMst sm

# &#x20;   ON sm.StudentID = em.StudentID

# INNER JOIN dbo.ExamDtls ed

# &#x20;   ON ed.MasterID = em.MasterID

# INNER JOIN dbo.SubjectMst sub

# &#x20;   ON sub.SubjectID = ed.SubjectID

# ORDER BY em.MasterID DESC, sub.SubjectName;

# 

# 6\. Backend configuration

# 

# Open:

# 

# Backend\\ExamManagementApi\\appsettings.json

# 

# SQL Server Express

# 

# "DefaultConnection": "Server=.\\\\SQLEXPRESS;Database=ExamManagementDb;Trusted\_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"

# 

# Default SQL Server instance

# 

# "DefaultConnection": "Server=.;Database=ExamManagementDb;Trusted\_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"

# 

# Named computer and SQL instance

# 

# Example:

# 

# "DefaultConnection": "Server=YOUR-PC-NAME\\\\SQLEXPRESS;Database=ExamManagementDb;Trusted\_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"

# 

# Do not change the database name unless the SQL script and connection string are changed together.

# 

# 7\. Run the ASP.NET Core API

# 

# Recommended command from the project root

# 

# Open PowerShell in the main project folder and run:

# 

# dotnet restore .\\Backend\\ExamManagementApi\\ExamManagementApi.csproj

# dotnet build .\\Backend\\ExamManagementApi\\ExamManagementApi.csproj

# dotnet run --project .\\Backend\\ExamManagementApi\\ExamManagementApi.csproj --launch-profile https

# 

# This command avoids the following error:

# 

# Couldn't find a project to run.

# 

# Alternative command from the backend folder

# 

# cd .\\Backend\\ExamManagementApi

# dotnet restore

# dotnet build

# dotnet run --launch-profile https

# 

# Backend URLs:

# 

# HTTPS API: https://localhost:7001

# HTTP API:  http://localhost:5001

# Swagger:   https://localhost:7001/swagger

# 

# Trust the HTTPS development certificate when required:

# 

# dotnet dev-certs https --trust

# 

# The following message is informational and is not an application error:

# 

# Workload updates are available. Run `dotnet workload list` for more information.

# 

# 8\. Run the Angular frontend

# 

# Open a second PowerShell window from the project root:

# 

# cd .\\Frontend\\exam-management-ui

# npm install

# npm run build

# npm start

# 

# When package-lock.json is unchanged, this command can be used for a clean dependency installation:

# 

# npm ci

# 

# Frontend URL:

# 

# http://localhost:4200

# 

# The Angular development proxy forwards /api requests to:

# 

# https://localhost:7001

# 

# The proxy configuration is located at:

# 

# Frontend\\exam-management-ui\\proxy.conf.json

# 

# The API should be running before testing the Angular application.

# 

# 9\. Application workflow

# 

# Start typing a student name.

# 

# Select the student from the autocomplete list.

# 

# Enter a valid four-digit exam year.

# 

# Start typing a subject name.

# 

# Select a subject.

# 

# Enter marks between 0 and 100.

# 

# Click Add Subject.

# 

# Repeat the process to add multiple subjects.

# 

# Confirm the subject count, total mark, and PASS/FAIL preview.

# 

# Click Save Exam Result.

# 

# Confirm that the saved record appears immediately.

# 

# Click View to inspect subject details.

# 

# Click Refresh to reload records from SQL Server.

# 

# Student autocomplete display

# 

# The dropdown shows both the name and email because two students can have the same or similar names. After selection, the input displays only the student's name. This is intentional and professional autocomplete behaviour.

# 

# 10\. API endpoints

# 

# Method

# 

# Endpoint

# 

# Purpose

# 

# GET

# 

# /api/students?search=

# 

# Search students by name or email

# 

# GET

# 

# /api/subjects?search=

# 

# Search subjects by name

# 

# GET

# 

# /api/exams

# 

# Get all saved exam results

# 

# GET

# 

# /api/exams/{masterId}

# 

# Get one exam result

# 

# POST

# 

# /api/exams

# 

# Save an exam result

# 

# Example POST request

# 

# {

# &#x20; "studentId": 1,

# &#x20; "examYear": 2026,

# &#x20; "subjects": \[

# &#x20;   {

# &#x20;     "subjectId": 1,

# &#x20;     "marks": 78

# &#x20;   },

# &#x20;   {

# &#x20;     "subjectId": 2,

# &#x20;     "marks": 64

# &#x20;   },

# &#x20;   {

# &#x20;     "subjectId": 3,

# &#x20;     "marks": 91

# &#x20;   }

# &#x20; ]

# }

# 

# The client does not send totalMark or passOrFail. The backend calculates both values to prevent client-side manipulation.

# 

# PowerShell API test

# 

# $body = @{

# &#x20;   studentId = 1

# &#x20;   examYear = 2026

# &#x20;   subjects = @(

# &#x20;       @{ subjectId = 1; marks = 78 },

# &#x20;       @{ subjectId = 2; marks = 64 },

# &#x20;       @{ subjectId = 3; marks = 91 }

# &#x20;   )

# } | ConvertTo-Json -Depth 5

# 

# Invoke-RestMethod `

# &#x20;   -Method Post `

# &#x20;   -Uri "https://localhost:7001/api/exams" `

# &#x20;   -ContentType "application/json" `

# &#x20;   -Body $body `

# &#x20;   -SkipCertificateCheck

# 

# \-SkipCertificateCheck is supported in modern PowerShell. Swagger can be used instead when the installed PowerShell version does not support it.

# 

# 11\. Validation and business logic

# 

# Frontend validation

# 

# Student is required

# 

# Student must be selected from the autocomplete result

# 

# Exam year is required

# 

# Exam year must be a valid four-digit year

# 

# Subject is required

# 

# Subject must be selected from autocomplete

# 

# Marks are required

# 

# Marks must be a whole number

# 

# Marks must be between 0 and 100

# 

# At least one subject must be added before saving

# 

# The same subject cannot be added twice

# 

# Backend validation

# 

# Student ID must exist

# 

# Subject IDs must exist

# 

# At least one subject is required

# 

# Duplicate subjects are rejected

# 

# Marks must be between 0 and 100

# 

# StudentID and ExamYear combination must be unique

# 

# Total mark is calculated on the server

# 

# PASS/FAIL is calculated on the server

# 

# The master and detail rows are saved in one transaction

# 

# PASS/FAIL rule

# 

# PASS: Every subject has marks greater than or equal to 25

# FAIL: At least one subject has marks below 25

# 

# Examples:

# 

# 78, 64, 91 → PASS

# 80, 25      → PASS

# 80, 24      → FAIL

# 0, 100      → FAIL

# 

# 12\. Recommended test cases

# 

# PASS test

# 

# Student: Abijo Mathew

# Exam year: 2026

# Mathematics: 78

# English: 64

# Computer Science: 91

# 

# Expected:

# 

# Subject count: 3

# Total mark: 233

# Result: PASS

# 

# FAIL test

# 

# Use another student or exam year:

# 

# Physics: 80

# Chemistry: 24

# 

# Expected:

# 

# Result: FAIL

# 

# Validation tests

# 

# Save without selecting a student.

# 

# Type a student name without selecting the autocomplete option.

# 

# Enter a year below 1900 or above 2100.

# 

# Enter marks below 0.

# 

# Enter marks above 100.

# 

# Enter decimal marks.

# 

# Add the same subject twice.

# 

# Save without adding any subject.

# 

# Save the same student and exam year twice.

# 

# Save marks equal to 0.

# 

# Save marks equal to 100.

# 

# Stop the API and verify that the frontend displays a connection error.

# 

# Restart the API and use Refresh to reload saved records.

# 

# 13\. HTTP response behaviour

# 

# Status

# 

# Meaning

# 

# 200 OK

# 

# Data loaded successfully

# 

# 201 Created

# 

# Exam saved successfully

# 

# 400 Bad Request

# 

# Invalid request or validation failure

# 

# 404 Not Found

# 

# Student, subject, or exam record does not exist

# 

# 409 Conflict

# 

# Duplicate student and exam-year combination

# 

# 500 Internal Server Error

# 

# Unexpected server or database error

# 

# Errors are returned using structured ProblemDetails or ValidationProblemDetails responses.

# 

# 14\. Important implementation decisions

# 

# ExamCreateDto accepts only student, year, subjects, and marks.

# 

# TotalMark and PassOrFail cannot be submitted by Angular.

# 

# The API calculates total and status before saving.

# 

# SQL Server also recalculates total and status through a trigger.

# 

# EF Core uses a database transaction for master/detail saving.

# 

# UseSqlOutputClause(false) is configured for ExamDtls because the table has an enabled trigger.

# 

# Unique constraints protect the database even if a request bypasses Angular validation.

# 

# The POST endpoint returns the complete saved record.

# 

# Angular inserts the returned record into the saved-results table immediately.

# 

# The Refresh button reloads persisted data from GET /api/exams.

# 

# 15\. Common troubleshooting

# 

# Error: Couldn't find a project to run

# 

# Run from the project root:

# 

# dotnet run --project .\\Backend\\ExamManagementApi\\ExamManagementApi.csproj --launch-profile https

# 

# SQL Server connection error

# 

# Confirm:

# 

# SQL Server service is running

# 

# The instance name in appsettings.json is correct

# 

# ExamManagementDb exists

# 

# Windows authentication is available

# 

# TrustServerCertificate=True is present for local development

# 

# Common instance values:

# 

# Server=.

# Server=.\\SQLEXPRESS

# Server=YOUR-PC-NAME\\SQLEXPRESS

# 

# Swagger does not open

# 

# Open it manually:

# 

# https://localhost:7001/swagger

# 

# Then run:

# 

# dotnet dev-certs https --trust

# 

# Angular shows API connection error

# 

# Confirm:

# 

# The API terminal is still running

# 

# The API is listening on https://localhost:7001

# 

# proxy.conf.json targets https://localhost:7001

# 

# Angular was restarted after a proxy change

# 

# Saved records do not appear

# 

# Check Swagger:

# 

# GET https://localhost:7001/api/exams

# 

# Check SQL Server:

# 

# USE ExamManagementDb;

# SELECT \* FROM dbo.ExamMaster;

# SELECT \* FROM dbo.ExamDtls;

# 

# Duplicate exam error

# 

# A student can have only one result for a specific exam year. Use another student or another year for the next test.

# 

# Clean Angular dependencies

# 

# cd .\\Frontend\\exam-management-ui

# Remove-Item -Recurse -Force node\_modules

# npm ci

# 

# Clean backend build files

# 

# dotnet clean .\\Backend\\ExamManagementApi\\ExamManagementApi.csproj

# dotnet build .\\Backend\\ExamManagementApi\\ExamManagementApi.csproj

# 

# 16\. Build verification before submission

# 

# Run from the project root:

# 

# dotnet restore .\\Backend\\ExamManagementApi\\ExamManagementApi.csproj

# dotnet build .\\Backend\\ExamManagementApi\\ExamManagementApi.csproj --configuration Release

# 

# Then:

# 

# cd .\\Frontend\\exam-management-ui

# npm ci

# npm run build

# 

# Confirm there are no compile errors.

# 

# 17\. Submission checklist

# 

# SQL script executes successfully

# 

# Database and sample data are created

# 

# Correct SQL Server connection string is configured

# 

# dotnet build completes successfully

# 

# Swagger opens successfully

# 

# Student autocomplete works

# 

# Subject autocomplete works

# 

# Add Subject works

# 

# Remove works

# 

# Clear Form works

# 

# Save Exam Result works

# 

# Refresh works

# 

# View and Hide work

# 

# PASS calculation is correct

# 

# FAIL calculation is correct

# 

# Duplicate subject is blocked

# 

# Duplicate student and year are blocked

# 

# Marks 0 and 100 are accepted

# 

# Invalid marks are rejected

# 

# Saved record appears immediately

# 

# Saved records reload from SQL Server

# 

# npm run build completes successfully

# 

# Generated folders are removed from the submission ZIP

# 

# Do not include these generated folders:

# 

# node\_modules

# bin

# obj

# dist

# .angular

# .vs

# 

# 18\. Clean submission ZIP command

# 

# From the project root, generated folders can be removed before creating the final ZIP:

# 

# Get-ChildItem -Path . -Directory -Recurse -Force |

# Where-Object { $\_.Name -in @('node\_modules', 'bin', 'obj', 'dist', '.angular', '.vs') } |

# Remove-Item -Recurse -Force

# 

# Then create a ZIP using File Explorer or PowerShell.

# 

# Example:

# 

# Compress-Archive `

# &#x20;   -Path .\\Database, .\\Backend, .\\Frontend, .\\ExamManagementSystem.sln, .\\README.md `

# &#x20;   -DestinationPath .\\ExamManagementSystem-Submission.zip `

# &#x20;   -Force

# 

# 19\. Final expected result

# 

# The interviewer should be able to:

# 

# Execute one SQL script.

# 

# Update one connection string when required.

# 

# Start the API using the documented command.

# 

# Start Angular using the documented command.

# 

# Record a result with multiple subjects.

# 

# See the total and PASS/FAIL status calculated automatically.

# 

# Save the result into ExamMaster and ExamDtls.

# 

# View the saved record immediately and after refreshing.

# 

# Receive meaningful validation and duplicate-record messages.

