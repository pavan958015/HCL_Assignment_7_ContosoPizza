# 🍕 ContosoPizza — ASP.NET Core Web API

A RESTful Web API for managing pizza records, built with **ASP.NET Core 11**. The API supports CRUD operations using an in-memory collection; data exists only while the application is running and resets when it restarts.

## 📌 Project Overview

ContosoPizza demonstrates how to build a Web API using ASP.NET Core. Pizza records are kept in process memory, so no database server or setup is required.

## 🚀 Features

- RESTful API endpoints for pizza management.
- Create, read, update, and delete pizza records.
- In-memory storage, reset on application restart.
- OpenAPI endpoint documentation in development.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Programming language |
| ASP.NET Core 11 | Web API framework |
| Visual Studio | Development environment |
| Git and GitHub | Version control and hosting |

## 📂 Project Structure

```text
ContosoPizza/
├── Controllers/
│   └── PizzaController.cs
├── models/
│   └── Pizza.cs
├── Properties/
├── Services/
│   └── PizzaServices.cs
├── .gitignore
├── appsettings.json
├── ContosoPizza.csproj
├── ContosoPizza.http
├── Program.cs
└── README.md
```

## ⚙️ Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio](https://visualstudio.microsoft.com/) or Visual Studio Code

## 📥 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/pavan958015/HCL_Assignment_7_ContosoPizza.git
cd ContosoPizza
```

### 2. Restore dependencies and run the application

```bash
dotnet restore
dotnet run
```

No database setup is needed. The API starts with two sample pizzas, and changes remain available only until the process stops.

Build separately with `dotnet build`.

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

**Note:** These examples modify the in-memory collection. Changes are lost when the application stops.

## 🍕 Pizza Data

The `Pizza` model represents a pizza with an integer ID, an optional name, and a gluten-free flag. `PizzaService` keeps the collection in memory for the lifetime of the running application and seeds it with sample pizzas at startup. No data is written to disk.

## 🎯 Learning Outcomes

Through this project, I practised:

- Creating RESTful APIs using ASP.NET Core.
- Implementing CRUD operations.
- Managing runtime-only in-memory data.
- Configuring dependency injection.
- Testing API endpoints using HTTP requests.
- Using Git and GitHub for version control.

## 👨‍💻 Author

**Your Name**

- GitHub: [pavan958015](https://github.com/pavan958015)

## 📄 License

This project was developed for learning and training purposes. Add a license if you intend to distribute it under specific terms.
