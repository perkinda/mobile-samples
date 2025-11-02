Congregation Visit Tracker
==========================

A mobile application for tracking visits to congregation families by Elders and Deacons.

## Overview

This application helps church leaders (Elders and Deacons) track their visits to congregation members. It provides a simple way to record visit details including:

- Date of the visit
- Family name
- Family members present during the visit
- Which Elder(s) and/or Deacon(s) were on the visit
- Purpose of the visit
- Additional notes

## Features

- **Visit Management**: Create, view, edit, and delete visit records
- **Staff Tracking**: Track which Elders and Deacons participated in each visit
- **Family History**: View all visits to a specific family
- **Date Range Filtering**: Search for visits within a specific date range
- **Role-Based Queries**: Find all visits conducted by Elders or Deacons
- **SQLite Database**: All data is stored locally using SQLite for offline access

## Data Model

### Visit
The main entity representing a visit to a family:
- **ID**: Unique identifier
- **VisitDate**: When the visit occurred
- **FamilyName**: Name of the family visited
- **FamilyMembersPresent**: Names of family members who were present
- **Purpose**: The purpose or reason for the visit
- **Notes**: Additional notes about the visit

### VisitStaff
Represents staff members who participated in a visit:
- **ID**: Unique identifier
- **VisitID**: Reference to the visit
- **StaffName**: Name of the Elder or Deacon
- **Role**: Either "Elder" or "Deacon"

## Architecture

The application follows a layered architecture pattern:

- **Business Logic (BL)**: Contains entity models (Visit, VisitStaff)
- **Data Layer (DL)**: SQLite database implementation
- **Data Access Layer (DAL)**: Manages database connections and operations
- **Business Logic Managers**: High-level business operations

## Usage Example

```csharp
using CongregationVisitTracker.BL;
using CongregationVisitTracker.BL.Managers;

// Create a new visit
var visit = new Visit
{
    VisitDate = DateTime.Now,
    FamilyName = "Smith Family",
    FamilyMembersPresent = "John Smith, Mary Smith",
    Purpose = "Encouragement and prayer",
    Notes = "Family doing well, discussed upcoming church events"
};

int visitId = VisitManager.SaveVisit(visit);

// Add staff members to the visit
var staff1 = new VisitStaff
{
    VisitID = visitId,
    StaffName = "Pastor Johnson",
    Role = "Elder"
};

var staff2 = new VisitStaff
{
    VisitID = visitId,
    StaffName = "Deacon Williams",
    Role = "Deacon"
};

VisitManager.SaveVisitStaff(staff1);
VisitManager.SaveVisitStaff(staff2);

// Retrieve all visits
var allVisits = VisitManager.GetVisits();

// Get visits for a specific family
var smithVisits = VisitManager.GetVisitsByFamily("Smith Family");

// Get all staff for a visit
var visitStaff = VisitManager.GetVisitStaffByVisit(visitId);
```

## Core Library

This repository contains the core library (`CongregationVisitTracker.Core`) which can be shared across iOS, Android, and other platforms. The core library includes:

- Data models
- Database implementation
- Business logic
- No platform-specific dependencies (except for basic .NET framework)

## Platform Implementation

To create platform-specific applications (iOS, Android, etc.), you would:

1. Create a new platform-specific project
2. Reference the `CongregationVisitTracker.Core` library
3. Implement the UI using platform-specific frameworks
4. Use the managers to perform CRUD operations

## Database Location

The SQLite database is stored in the user's personal folder:
- Path: `Environment.SpecialFolder.Personal/CongregationVisits.db3`

## License

Apache License 2.0 - See the main repository LICENSE file for details.

## Notes

- This is a sample application demonstrating cross-platform mobile development with shared core libraries
- Elders and Deacons can visit families together or separately
- Multiple staff members can be associated with a single visit
- All data is stored locally for privacy and offline access
