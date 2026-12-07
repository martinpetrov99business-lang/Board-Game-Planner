# Board Game Planner

If you have ever played a board game that takes several sessions to finish, you know the hardest part: getting everyone to show up on the same date. **Board Game Planner** is an ASP.NET Core MVC web application for organising board game nights. Players browse upcoming nights, join them up to the guest limit, share a library of games and review the games they have played. Administrators moderate the content and manage users from a dedicated admin area.

This project was first built for the *ASP.NET Fundamentals* course and extended for *ASP.NET Advanced*.

## Table of Contents

- [Features](#features)
- [Demo Administrator Account](#demo-administrator-account)
- [Technologies](#technologies)
- [Architecture and Layers](#architecture-and-layers)
- [Services](#services)
- [Design Decisions](#design-decisions)
- [Validation](#validation)
- [Security](#security)
- [Seeding](#seeding)
- [Error Handling](#error-handling)
- [Testing](#testing)
- [Getting Started](#getting-started)
- [Known Limitations](#known-limitations)
- [Screenshots](#screenshots)

## Features

**For everyone (no account needed)**
- Browse game nights, games and venues
- Search, filter and page through game nights (by title, venue, upcoming only) and games (by title, complexity, player count)
- Read game reviews and average ratings

**For registered users**
- Register and log in with ASP.NET Core Identity (new accounts receive the `User` role)
- Create game nights with a date, venue, guest limit, notes and a list of games
- Edit and delete only the game nights and games you created
- Join and leave game nights up to the guest limit (done with AJAX on the list and details pages, without a page reload)
- Add games to the shared library
- Review a game once (1 to 5 stars and an optional comment) and delete your own review
- A personal **Profile** page with the nights you created, the nights you joined (upcoming and past) and your reviews

**For administrators (`Administrator` role, Admin area)**
- Dashboard with statistics
- Venues: create, edit and delete (deleting a venue that has game nights is blocked)
- Games: edit any game, delete unused games
- Game nights: view and delete any game night
- Users: promote and demote administrators, with safeguards (see [Services](#services))

## Demo Administrator Account

The application creates a demo administrator on first start.

| | |
|---|---|
| **Email** | `admin@boardgameplanner.com` |
| **Password** | `Admin123!` |
| **Role** | Administrator |

The values come from the `AdminUser` section of `Board Game Planner/appsettings.json`. These credentials are for local development and demonstration only.

## Technologies

- .NET 10, ASP.NET Core MVC with Areas
- Entity Framework Core 10 (code first, migrations) with SQL Server
- ASP.NET Core Identity with roles
- Razor views, partial views, layouts and sections; Bootstrap; vanilla JavaScript (`fetch`) for AJAX
- xUnit and the EF Core InMemory provider for unit tests

## Architecture and Layers

The solution has six projects and a test project:

| Project | Responsibility |
|---|---|
| `Board Game Planner` | MVC controllers, Razor views, the `Admin` area, startup (`Program.cs`) |
| `BoardGamePlanner.Services.Core` | Business logic: services and their interfaces (`Contracts`) |
| `BoardGamePlanner.Data` | `ApplicationDbContext`, Fluent API configuration, migrations, seeders |
| `BoardGamePlanner.Data.Models` | Entity classes |
| `BoardGamePlanner.ViewModels` | View models, query models, paging model, custom validation |
| `BoardGamePlanner.Common` | Shared constants (validation limits, role names, paging) and enums |
| `BoardGamePlanner.Services.Tests` | Unit tests |

Controllers depend only on service interfaces and view models. Entities never reach the views.

**Entities:** `Venue`, `Game`, `GameNight`, `GameNightGame` (games planned for a night), `GameNightSignup` (users who joined) and `GameReview`, plus the Identity tables.

**Controllers:** `Home`, `GameNights`, `Games`, `Venues`, `Reviews`, `Profile`, and in the `Admin` area `Home`, `Games`, `GameNights`, `Venues` and `Users`, all inheriting `BaseAdminController` (`[Authorize(Roles = "Administrator")]`).

## Services

| Service | What it does |
|---|---|
| `GameNightService` | CRUD, search/filter/paging, join and leave, venue-capacity and game-fit rules |
| `GameService` | CRUD, search/filter/paging, creator and in-use checks, duplicate title check |
| `VenueService` | CRUD, duplicate name check, delete blocked while a venue has game nights, capacity cannot drop below an existing night's guest limit |
| `ReviewService` | One review per user per game, ratings validated, delete by author or admin, average rating |
| `ProfileService` | Builds the profile page (created nights, upcoming and past joined nights, reviews) |
| `AdminDashboardService` | Counts for the admin dashboard |
| `AdminGameService` | Edit any game; delete only if no game night uses it |
| `AdminGameNightService` | List all nights; delete reuses `GameNightService.DeleteAsync` |
| `AdminUserService` | Promote and demote administrators. A user cannot demote themselves, the seeded administrator cannot be demoted, and the last administrator cannot be demoted |
| `IdentitySeeder`, `GameSeeder`, `GameNightSeeder` | Startup seeding (see [Seeding](#seeding)) |

## Design Decisions

- **No repository layer.** Services use `ApplicationDbContext` directly. `DbContext` already implements the repository and unit-of-work patterns, and keeping one layer less made the services easy to read and to test with the EF Core InMemory provider.
- **Admin moderation lives in the Admin area**, with separate controllers and services. The public controllers stay strictly owner-only, so the ownership rules are not mixed with the admin override.
- **Delete rules are enforced in services**, so they hold no matter which controller calls them: a game used by a game night and a venue with game nights cannot be deleted, because their foreign keys use `Restrict`. A game night's signups and games are removed with it (`Cascade`).
- **Users are never deleted.** Games and game nights reference their creator with `Restrict`, so user management is limited to roles.
- **Paged results** use a reusable `PagedResult<T>` and a shared `_Pager` partial that keeps the active filters in every link. Filters and counting happen in the database query before `Skip` and `Take`.
- **AJAX with a fallback.** Join and Leave return JSON when called with `fetch`, and redirect as before for a normal form post, so the app still works without JavaScript.

## Validation

Validation exists at three levels.

**Client side:** the Razor forms use the validation scripts, so required fields, lengths and ranges are checked in the browser.

**Server side:**
- Data annotations on the view models (required, length, range), with limits kept in `ValidationConstants`
- A custom `FutureDateAttribute`: a game night must be in the future
- Service checks added to `ModelState`:
  - max guests cannot exceed the venue's capacity
  - selected games cannot need more players than the max guests
  - max guests cannot be reduced below the number of people already signed up
  - a game's minimum players cannot exceed its maximum
  - game titles and venue names must be unique
  - a user can review a game only once
- Owner checks: only the creator can edit or delete their game nights and games

**Database level:**
- Unique indexes on `Venue.Name`, `Game.Title` and `(GameId, UserId)` on `GameReview`
- Check constraints: venue capacity above zero, a game's min players not above its max players, review rating between 1 and 5
- Composite keys on the join tables, so duplicate signups are impossible
- A `RowVersion` (timestamp) column on `GameNight`. Joining forces an update of the night, so two users taking the last seat at the same moment cause a concurrency conflict, which the service handles by refusing the second join

## Security

- **CSRF:** a global `AutoValidateAntiforgeryToken` filter validates every unsafe request, in addition to explicit `[ValidateAntiForgeryToken]` attributes. The AJAX calls send the antiforgery token from the form.
- **Authentication and authorization:** ASP.NET Core Identity, class-level `[Authorize]` on user controllers, `[AllowAnonymous]` on public actions, and `[Authorize(Roles = "Administrator")]` on the whole Admin area.
- **Parameter tampering:** ids from the request are always re-checked on the server (existence and ownership), never trusted.
- **SQL injection:** all data access goes through EF Core with parameterised queries.
- **XSS:** Razor encodes output, and the AJAX script writes messages with `textContent`.
- **Secrets:** the only credentials in the repository are the documented demo administrator account.

## Seeding

On startup the application applies the migrations and seeds data, so a fresh clone works with an empty database.

- 4 venues and 7 games (Fluent API `HasData`)
- The `Administrator` and `User` roles
- The demo administrator account from configuration
- The seeded games are assigned to the administrator, who can edit them and delete them when they are not used by any game night
- 7 sample game nights (5 upcoming and 2 past) created by the administrator, only if the database has no game nights yet
- Existing accounts without a role receive the `User` role

## Error Handling

- A custom **404** page for unknown URLs and missing records
- A custom **500** page for unhandled exceptions (shown in every environment, with a request id)
- `Forbid()` redirects to the Identity access denied page
- Services return `false` or an error message instead of throwing for expected failures, and controllers turn them into friendly messages

## Testing

The `BoardGamePlanner.Services.Tests` project contains xUnit unit tests that run against the EF Core InMemory provider, with a fresh database per test. They cover the business logic of the services:

- **Venues:** create, duplicate names, delete refused while in use
- **Games and admin games:** creator and in-use checks, search, complexity and player-count filters, admin edit and delete rules
- **Game nights:** search, venue and upcoming filters, paging and page clamping, joining, deleting a night with its signups and games
- **Reviews:** valid review, duplicate review, delete by author and by admin, delete refused for another user
- **Admin users:** promote and demote rules, including the self, seeded and last administrator safeguards
- **Profile:** created and joined lists, upcoming and past nights
- **Error pages:** the 404 and 500 actions

Run them with:

```
dotnet test
```

## Getting Started

**Requirements:** .NET 10 SDK and SQL Server (LocalDB or a full instance).

1. Clone the repository.
2. Make sure SQL Server is running.
3. Check the connection string in `Board Game Planner/appsettings.json`. It uses `Server=.`; change it to `.\SQLEXPRESS` or `(localdb)\MSSQLLocalDB` if that matches your setup.
4. Run the app:
   ```
   dotnet run --project "Board Game Planner"
   ```
5. Open the address shown in the console. The database is created, migrated and seeded automatically. Log in as the demo administrator (see above) or register a new account.

## Known Limitations

- Users cannot be deleted from the admin area, because their games and game nights must keep an owner.
- Join and Leave update the page in place, but other users' views of the same night are not refreshed until they reload.

## Screenshots

### Administrator Dashboard

![Image Alt](https://github.com/martinpetrov99business-lang/Board-Game-Planner/blob/master/Screenshots/Screenshot%20-%20Dashboard.png?raw=true)

### Error 500 Page

![Image Alt](https://github.com/martinpetrov99business-lang/Board-Game-Planner/blob/master/Screenshots/Screenshot%20-%20Error%20500.png?raw=true)
