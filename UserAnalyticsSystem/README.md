# UserAnalyticsSystem

## How to Run the Project

1. **Configure SQL Server**
   - Ensure SQL Server is running locally or update the connection string in `appsettings.json`.

2. **Apply Migrations**
   - Open a terminal in the `UserAnalyticsSystem` project directory.
   - Run:
     ```sh
     dotnet ef migrations add InitialCreate
     dotnet ef database update
     ```
   - (If `dotnet-ef` is not installed, run `dotnet tool install --global dotnet-ef`)

3. **Run the API**
   - In the project directory, run:
     ```sh
     dotnet run
     ```
   - The API will be available at `https://localhost:5001` (or as shown in the console).

4. **Swagger UI**
   - Open [https://localhost:5001/swagger](https://localhost:5001/swagger) in your browser for API docs and testing.

---

## Example API Requests

### Track Event
```sh
curl -X POST "https://localhost:5001/api/events" -H "Content-Type: application/json" -d '{"userId":"user1","eventType":"click","page":"/home"}'
```

### Get Events (Paginated)
```sh
curl "https://localhost:5001/api/events?pageNumber=1&pageSize=10"
```

### Get Total Events Today
```sh
curl "https://localhost:5001/api/analytics/total-events-today"
```

### Get Active Users Today
```sh
curl "https://localhost:5001/api/analytics/active-users-today"
```

### Get Top Pages
```sh
curl "https://localhost:5001/api/analytics/top-pages"
```

---

## Project Structure
- **Controllers/**: API endpoints
- **Services/**: Business logic
- **Repositories/**: Data access
- **Models/**: Entities, DTOs, AutoMapper profile
- **Data/**: DbContext

---

## Notes
- All database calls are async.
- Error handling and logging are included.
- Pagination is supported for event listing.
- Index is created on the `Timestamp` column for performance.
