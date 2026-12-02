# 🍕 ContosoPizza — ASP.NET Core Web API

A RESTful Web API for managing pizza records, built with **ASP.NET Core 11, Entity Framework Core 11, and MySQL 8.0**. The API supports CRUD operations and stores pizza data persistently in a MySQL database.

## 📌 Project Overview

ContosoPizza demonstrates how to build a Web API using ASP.NET Core and integrate it with a relational database using Entity Framework Core (EF Core).

The project initially used an in-memory collection and was then updated to use MySQL through EF Core. Pizza records are now stored in the database and remain available after the application restarts.

## 🚀 Features

- RESTful API endpoints for pizza management.
- Create, read, update, and delete pizza records.
- MySQL database integration using Entity Framework Core.
- Asynchronous database operations.
- Database schema management through EF Core migrations.
- Dependency injection for `PizzaDbContext`.
- Configuration management using .NET User Secrets.
- OpenAPI endpoint documentation in development.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Programming language |
| ASP.NET Core 11 | Web API framework |
| Entity Framework Core 11 | Object-relational mapping (ORM) |
| MySQL 8.0 | Relational database |
| Oracle MySQL EF Core Provider | MySQL database connectivity |
| EF Core Migrations | Database schema management |
| .NET User Secrets | Local development secrets |
| Visual Studio | Development environment |
| Git and GitHub | Version control and hosting |

## 📂 Project Structure

```text
ContosoPizza/
├── Controllers/
│   └── PizzaController.cs
├── Data/
│   └── PizzaDbContext.cs
├── Migrations/
│   ├── <migration files>
│   └── <model snapshot>
├── Models/
│   └── Pizza.cs
├── Properties/
├── Services/
│   └── PizzaService.cs
├── .gitignore
├── appsettings.json
├── ContosoPizza.csproj
├── ContosoPizza.http
├── Program.cs
└── README.md
```

*Note: `PizzaService.cs` may remain in the project from the original in-memory implementation; the EF Core controller uses `PizzaDbContext` for database operations.*

## ⚙️ Prerequisites

Before running the project, install:

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- [MySQL Server 8.0 or later](https://dev.mysql.com/downloads/mysql/)
- [Visual Studio](https://visualstudio.microsoft.com/) or Visual Studio Code
- Git

## 📥 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/pavan958015/HCL_Assignment_7_ContosoPizza.git
cd ContosoPizza
```

Replace `pavan958015` with your GitHub username.

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Create the MySQL database

Open MySQL Workbench and execute:

```sql
CREATE DATABASE ContosoPizza;
```

The database must be accessible using the credentials configured for your local environment.

### 4. Configure the connection string securely

Initialize .NET User Secrets if they have not already been initialized:

```bash
dotnet user-secrets init
```

Store your local MySQL connection string:

```bash
dotnet user-secrets set "ConnectionStrings:PizzaDb" "server=localhost;port=3306;database=ContosoPizza;user=root;password=YOUR_MYSQL_PASSWORD;"
```

Replace `YOUR_MYSQL_PASSWORD` with your own MySQL password.

**Security:** Never commit database passwords, connection strings containing credentials, or `secrets.json` to GitHub.

The application reads the connection string through `builder.Configuration.GetConnectionString("PizzaDb")`.

### 5. Apply database migrations

If the EF Core command-line tool is not installed, install the version matching the project:

```bash
dotnet tool install --global dotnet-ef --version 11.0.0
```

If it is already installed, check its version first.

Apply the existing migrations:

```bash
dotnet ef database update
```

This creates or updates the database schema, including the `Pizzas` table.

If no migration exists, create one first:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 6. Build and run the application

Build:

```bash
dotnet build
```

Run:

```bash
dotnet run
```

Use the localhost URL and port printed in the terminal. The example requests below use `http://localhost:5087`; your port may differ.

## 🔗 API Endpoints

The base route is `/pizza`.

| Method | Endpoint | Description | Expected success status |
|---|---|---|---|
| GET | `/pizza` | Retrieve all pizzas | `200 OK` |
| GET | `/pizza/{id}` | Retrieve a pizza by ID | `200 OK` |
| POST | `/pizza` | Create a pizza | `201 Created` |
| PUT | `/pizza/{id}` | Update an existing pizza | `204 No Content` |
| DELETE | `/pizza/{id}` | Delete a pizza | `204 No Content` |

The API can also return `400 Bad Request` for invalid input or an ID mismatch, and `404 Not Found` when a pizza does not exist.

## 🧪 Testing the API

You can test the endpoints using `ContosoPizza.http` in Visual Studio or another REST client.

### 1. Get all pizzas

```http
GET http://localhost:5087/pizza
```

### 2. Get a pizza by ID

```http
GET http://localhost:5087/pizza/1
```

### 3. Create a pizza

```http
POST http://localhost:5087/pizza
Content-Type: application/json

{
  "name": "Classic Italian",
  "isGlutenFree": false
}
```

The API returns the created pizza with its generated ID.

### 4. Update a pizza

Replace `1` with the ID of the pizza you want to update.

```http
PUT http://localhost:5087/pizza/1
Content-Type: application/json

{
  "id": 1,
  "name": "Margherita",
  "isGlutenFree": true
}
```

### 5. Delete a pizza

```http
DELETE http://localhost:5087/pizza/1
```

**Note:** These examples modify real database records. Use IDs that exist in your local database.

## 🗄️ Database Design

### Pizza Entity

The `Pizza` model represents a pizza record.

| Property | Type | Description |
|---|---|---|
| `Id` | `int` | Unique identifier |
| `Name` | `string?` | Pizza name |
| `IsGlutenFree` | `bool` | Indicates whether the pizza is gluten-free |

The `PizzaDbContext` class exposes the `Pizzas` collection through a `DbSet<Pizza>`. EF Core translates queries into database operations and persists changes through `SaveChangesAsync()`.

## 🔄 How Entity Framework Core Works in This Project

1. The client sends an HTTP request to `PizzaController`.
2. ASP.NET Core injects `PizzaDbContext` through dependency injection.
3. EF Core translates database queries into SQL for MySQL.
4. The controller returns an HTTP response.
5. Changes are saved to MySQL using `SaveChangesAsync()`.

This replaces the original in-memory list with persistent database storage.

## 🔐 Security Considerations

- Store local database credentials in .NET User Secrets.
- Do not commit passwords or sensitive connection strings.
- Keep development-only configuration files out of source control when they contain secrets.
- Use environment-specific configuration and appropriate secret management for deployment.
- Use a dedicated database account with limited permissions instead of a database administrator account in production.

## 🎯 Learning Outcomes

Through this project, I practised:

- Creating RESTful APIs using ASP.NET Core.
- Implementing CRUD operations.
- Integrating MySQL with Entity Framework Core.
- Configuring dependency injection.
- Creating and applying EF Core migrations.
- Performing asynchronous database operations.
- Managing configuration and local development secrets.
- Testing API endpoints using HTTP requests.
- Using Git and GitHub for version control.

## 👨‍💻 Author

**Your Name**

- GitHub: [YOUR_USERNAME](https://github.com/pavan958015)

## 📄 License

This project was developed for learning and training purposes. Add a license if you intend to distribute it under specific terms.
