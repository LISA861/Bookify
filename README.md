\# Bookify — Appointment Management System for SMEs



\## Setup Instructions



1\. Clone this repository

2\. Open `Bookify.sln` in Visual Studio

3\. Create a SQL Server database named `BookifyDB`

4\. Create an `appsettings.Development.json` file with your connection string:

```json

&#x20;  {

&#x20;    "ConnectionStrings": {

&#x20;      "DefaultConnection": "Server=YOUR\_SERVER;Database=BookifyDB;Trusted\_Connection=True;TrustServerCertificate=True;"

&#x20;    }

&#x20;  }

```

5\. Run `dotnet ef database update` to apply migrations

6\. Run the seed script in `Database/bookify\_seed.sql` to populate sample data

7\. Run the project (F5 in Visual Studio)

