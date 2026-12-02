[README.md](https://github.com/user-attachments/files/35768151/README.md)
# Care Clinic – Clinic Management System (CS312)

Windows Forms (.NET Framework 4.7.2) application connected to SQL Server with ADO.NET (`Microsoft.Data.SqlClient`).

## How to run

1. **Create the database**: open `Database/CareClinicDB.sql` in SSMS or in Visual Studio (View → SQL Server Object Explorer → `(localdb)\MSSQLLocalDB` → New Query) and run the whole script. It creates `CareClinicDB`, the tables and sample data.
2. **Connection string**: it is in `WindowsFormsApp1/DbHelper.cs`. The default is LocalDB:
   `Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CareClinicDB;Integrated Security=True;TrustServerCertificate=True`
   For SQL Server Express change `Data Source` to `.\SQLEXPRESS`.
3. Open the solution in Visual Studio. The NuGet package `Microsoft.Data.SqlClient` is restored on build.
4. Run, then log in with **Martina Nabil / 12345 / Doctor**.

## Database design

| Table | Key columns | Relationships |
|---|---|---|
| Users | `UserID` PK, `Username` UNIQUE | – |
| Patients | `PatientID` PK, `Phone` UNIQUE | – |
| Appointments | `AppointmentID` PK, UNIQUE(`AppDate`,`AppTime`) | `PatientID` FK → Patients |
| Bills | `BillID` PK | `PatientID` FK → Patients |

CHECK constraints: Age 0–120, Status in (Scheduled, Done, Cancelled), Amount > 0, Role in (Doctor, Receptionist).

## Where each requirement is implemented

| Requirement | Where |
|---|---|
| Connection string, `SqlConnection`, `using`, `SqlCommand` | `DbHelper.cs` |
| `SqlDataReader` / `ExecuteReader` | `Dashboard.LoadTodaySchedule`, `charts.LoadChartData` |
| `ExecuteScalar` (COUNT / SUM) + NULL handling | `Dashboard.LoadStatistics`, `loginform`, `DbHelper.FindPatientId` |
| CRUD with `ExecuteNonQuery` + affected rows | `patients.cs`, `Appointments.cs`, `Billing.cs` |
| Parameterized SQL | every query (`@Name`, `@ID`, `@Search`, `@Status`, ...) |
| Search | search box on Patients, Appointments, Billing (SQL `LIKE @Search`) |
| Filtering | Patients: age group · Appointments: status · Billing: paid / unpaid |
| `DataTable` + `SqlDataAdapter.Fill` | `DbHelper.GetTable` |
| Data binding (`BindingSource`) + DataGridView | Patients, Appointments, Billing |
| Select → edit → update → refresh | `CellClick` loads values; Update uses the primary key; grid reloads after every change |
| Input validation | `ValidateInputs` in each form |
| `SqlException` handling | `DbHelper.ShowError` (duplicate, FK/CHECK, missing DB, connection...) |
| Transactions | **Billing → Add**: insert bill + mark appointment Done (rollback if no scheduled appointment). **Patients → Delete**: delete bills + appointments + patient |
| Reports / charts | Dashboard cards (counts & sums) and Statistics chart, all from the database |

## Testing the transaction

* **Commit**: in Billing add a bill for `Mona Said` / `Root Canal` / `1500` / `No` → bill saved and her appointment becomes *Done*.
* **Rollback**: add a bill for `Mona Said` / `Root Canal` again → no scheduled appointment remains, the transaction rolls back and the bill is **not** saved.
