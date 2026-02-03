## Vehicle Management Console (C#)

This is a menu-based console application implementing the **Star Protect Vehicle** case study in C#.

### Features

- **Role selection**: Admin login, Underwriter login.
- **Admin**:
  - Register / create underwriter (with auto-generated Id and password rules).
  - Search underwriter by Id.
  - Update underwriter password.
  - Delete underwriter by Id.
  - View all underwriters.
  - View all Vehicles for a specific underwriter Id.
- **Underwriter**:
  - Login using Id and password.
  - Create new Vehicle Insurance.
  - Renew policy.
  - Change policy type from Full Insurance to ThirdParty.
  - View policies (all / by vehicle Id / by policy Id).

### Data Storage

- In-memory data is stored in `ArrayList` collections.
- On exit, all data (admins, underwriters, policies) is persisted to `data.json` in the application folder.
- On startup:
  - One default **Admin** is always present (`UserId: admin`, `Password: Admin@123`).
  - At least **2–3 Underwriters** are pre-configured and will always exist.

### How to Run

1. Open a terminal in the `VehicleManagementConsole` folder:
   - `cd "d:\CASE STUDY\VehicleManagementConsole"`
2. Build and run with the .NET SDK:
   - `dotnet run`

