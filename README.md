# CRM

A customer relationship management web app for tracking members, memberships, contacts and sales opportunities. It was built as a team project at Niagara College by a team of five, which I led, and pitched to CAA.

## What it does

- Keeps a record of members and their memberships
- Tracks contacts and the history of each relationship
- Manages sales opportunities from first contact to close
- Exports data as Excel and PDF reports
- Lets users archive old records and filter them later
- Gives each user a login with a role that controls what they can see and do

## Tech stack

- **Backend:** C#, ASP.NET Core MVC
- **Data:** Entity Framework Core, SQLite
- **Auth:** ASP.NET Identity (role-based access)
- **Reports:** EPPlus (Excel), PDF export

## My role

I led a team of five. That meant splitting the work, keeping everyone on track, and merging the team's work through pull requests.

My own code:

- The **opportunities page**, for tracking sales opportunities
- The **Excel and PDF report exports**
- The **archive filters**
- **Role-based logins** with ASP.NET Identity

## What I learned

- How to lead a small development team: planning the work, reviewing pull requests, and resolving merge conflicts
- How to structure an MVC app and model data with Entity Framework Core
- How to add authentication and roles to a web app
- How to turn database records into reports people can use outside the app

## Run it locally

You need the [.NET SDK](https://dotnet.microsoft.com/download).

1. Clone the repository.
2. Restore the packages: `dotnet restore`
3. Create the database: `dotnet ef database update`
4. Start the app: `dotnet run`
