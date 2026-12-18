# Event_System
A server-rendered ASP.NET Core MVC (.NET 9) web app for publishing events and registering attendees. Visitors browse upcoming events, view the details, sign up with validated input, and get a confirmation page listing everyone registered. Capacity is tracked per event, so the Register button disappears and the spot counter switches to Full once an event sells out.

Built with Entity Framework Core (Code First) on SQL Server LocalDB, using the repository pattern to keep data access out of the controllers.
<img width="1355" height="715" alt="image" src="https://github.com/user-attachments/assets/034a84be-e46c-4925-8ff2-883b1480699e" />
<img width="1338" height="704" alt="image" src="https://github.com/user-attachments/assets/28d64c1f-69ac-4d62-8860-4229a80abd9c" />
<img width="1348" height="706" alt="image" src="https://github.com/user-attachments/assets/157825df-872e-4e4d-88cc-3af453a2bf3a" />
<img width="1353" height="700" alt="image" src="https://github.com/user-attachments/assets/7c955728-019d-4a38-8619-a9f42298fe95" />
Features
Browse events: home page lists all events in chronological order.
Event details: title, description, start and optional end date, location, and live available spots.
Attendee registration: name and email form with server-side and client-side validation (required fields, email format) and anti-forgery protection.
Capacity tracking: each registration updates the event's count; full events show Full and hide the Register button.
Confirmation page: thank-you screen with the event summary and the current list of attendees.
Auto-setup: migrations are applied and three sample events are seeded on first run, so there is nothing to configure by hand.
Error handling: controller actions catch failures and return a friendly error view instead of a stack trace.

Tech stack
Layer	Technology
Framework	ASP.NET Core MVC, .NET 9
Data access	Entity Framework Core 9 (Code First, migrations)
Database	SQL Server (LocalDB)
Pattern	Repository (IEventRepository / EventRepository) with dependency injection
Front end	Razor views and partials, Bootstrap 5.3, Font Awesome 6, jQuery Validation

Architecture
Controllers/     EventController (list, details), AttendeeController (register, confirmation)
Models/          Event, Attendee (one-to-many, cascade delete)
Repositories/    IEventRepository + EventRepository: all queries and saves go through here
Data/            ApplicationDbContext, SeedData (sample events)
Migrations/      EF Core migrations
Views/           Razor views; Shared/_EventDetails partial is reused by Details and Confirmation
wwwroot/         Bootstrap, Font Awesome, jQuery (via LibMan), custom CSS

Controllers depend on the IEventRepository interface, registered in Program.cs, so the data layer can be swapped or mocked without touching the controllers.

Getting started
Prerequisites
.NET 9 SDK
SQL Server LocalDB (installed with Visual Studio, or the SQL Server Express LocalDB installer; Windows)
Run it
bash
git clone https://github.com/LusandaButhelezi/Event_System.git
cd Event_System
dotnet run

Then open http://localhost:5292.

On startup the app creates the database, applies migrations, and seeds three sample events. You do not need to run dotnet ef database update.

If your SQL Server instance is not LocalDB, change ConnectionStrings:DefaultConnection in appsettings.json.

If the front-end libraries are missing from wwwroot/lib, restore them with libman restore (dotnet tool install -g Microsoft.Web.LibraryManager.Cli).

Possible next steps
Block duplicate registrations (same email for the same event) and enforce capacity on the server as well as in the UI.
Admin area to create, edit, and cancel events.
Confirmation emails to attendees.
Unit tests for the repository and controllers.
Author

Lusanda Buthelezi BSc Information Technology (Computer Science and Physics)
