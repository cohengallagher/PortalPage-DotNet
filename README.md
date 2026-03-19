# Portal Page

A simple ASP.NET Core MVC Portal web application that displays a curated list of useful links. Each portal item has a **Name**, **Description**, and **URL**. The app uses EF Core with SQL Server LocalDB for persistence.

## Project Structure

- **PortalPage.sln** – Solution file
- **PortalPage/** – MVC project
  - **Controllers/** – `HomeController`, `PortalLinksController`
  - **Models/** – `PortalLink` entity, `PortalPageContext` (EF Core DbContext)
  - **Views/** – Razor views for Home and PortalLinks (Index, Create, Edit, Delete)
  - **Migrations/** – EF Core migrations for the PortalLinks table
  - **wwwroot/** – Static files (CSS, JS)
  - **Program.cs** – App configuration and pipeline
  - **appsettings.json** – Connection string and logging

## How to Run

1. Open **PortalPage.sln** in Visual Studio.
2. Ensure **SQL Server LocalDB** is installed (default with Visual Studio).
3. Apply the database migration:
  - **Package Manager Console:** `Update-Database`
4. Set **PortalPage** as the startup project and run.
5. Open the URL shown (e.g. [https://localhost:7212](https://localhost:7212)). Use **Portal Links** in the navbar to list, add, edit, and delete links.

## Manual Test Cases


| #   | Test                 | Steps                                                                            | Expected Result                                                                                                |
| --- | -------------------- | -------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| 1   | List loads from DB   | Run app, click **Portal Links**                                                  | Page shows seeded links (e.g. NECC, Canvas, Microsoft Learn) in cards with Name, Description, and “Open link”. |
| 2   | Add new link         | Portal Links → **Add New Portal Link** → enter Name, Description, URL → **Save** | Redirect to list with message “X was added.” New link appears in the list.                                     |
| 3   | Open link in new tab | On Portal Links, click **Open link** on any row                                  | URL opens in a new browser tab.                                                                                |
| 4   | Edit existing link   | Portal Links → **Edit** on a link → change fields → **Save**                     | Message “X was updated.” List shows updated data.                                                              |
| 5   | Delete link          | Portal Links → **Delete** on a link → **Delete** on confirmation page            | Message “X was deleted.” Link no longer appears; list reflects DB.                                             |


## Debugging Notes

1. **Breakpoint in PortalLinksController.Index:** I set a breakpoint on the line that calls `Context.PortalLinks.OrderBy(...)`. I then ran the app and opened the Portal Links. When the breakpoint hits, I inspected `Context.PortalLinks` and confirmed the query ran and returned the seeded list from the database.
2. **Model binding on Create/Edit:** I set breakpoints in `Create(PortalLink link)` and `Edit(PortalLink link)` and submitted the form. I stepped through and verified the `link` parameter is matched with the correct Name, Description, and Url from the form, and that `Context.SaveChanges()` is called so changes persisted.

## Technical Stack

- ASP.NET Core 8.0 MVC
- Razor Views
- Entity Framework Core 8.0 + SQL Server (LocalDB)
- Bootstrap 5.3 (CDN) for responsive UI

