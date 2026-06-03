# Introduction 
Task Assignment: This project is about creating a task list. It is a simple web application that allows users to create, read, and delete to do items. The application is built using ASP.NET Core and Angular.

# Getting Started
1.	Change directory to `TaskAssignment.Api` and run `dotnet run` to execute API.
2.	Change directory to `ClientApp` and run `npm install` and `ng serve` to start client app.

# Assumptions
1. Authentication, authorization, concurrency, and audit requirements are out of scope.
2. A single API instance and single-user workflow are acceptable.

# Design Decisions
1. The solution uses a layered structure: Domain, Application, API, Infrastructure, Tests, plus an Angular client.
2. In-memory persistence was chosen for speed and simplicity.
3. The ClientApp uses standalone components and signals rather then using statement.

# Improvements
1. Replace in-memory repository with real persistence like EF Core SQL Server or EF Core SQLite.
2. Expand test coverage.
3. Add production level concerns like authentication, problem responses, migrations and pagination/filtering/search

# Third party packages
1. RxJS
2. TailWind CSS
3. daisyUI
