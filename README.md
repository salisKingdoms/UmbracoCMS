# 🚀 Umbraco CMS + Product API

A small portfolio project I built to learn and practice **Umbraco CMS with ASP.NET Core**.

The project shows how Umbraco can be used for website content while product data is managed by a separate REST API.

<img width="959" alt="image" src="https://github.com/user-attachments/assets/59518e96-7fbb-4e04-9d64-bf0fb51d2e49">


---

## 🏗️ Architecture

```text
                         ┌─────────────────────┐
                         │       Browser       │
                         └──────────┬──────────┘
                                    │
                                    ▼
                         ┌─────────────────────┐
                         │     Umbraco CMS     │
                         │    ASP.NET Core     │
                         └──────────┬──────────┘
                                    │
                     ┌──────────────┴──────────────┐
                     │                             │
                     ▼                             ▼
              📝 CMS Content                 🛒 Product API
              - Title                       - Products
              - Intro                       - Product Detail
              - Hero Image                  - CRUD
                                                    │
                                                    ▼
                                               🐘 PostgreSQL
                     │
                     ▼
                 🎨 Razor Views
```

---

## 🛠️ Technologies

* 💻 C# / .NET 10
* ⚡ ASP.NET Core
* 📝 Umbraco CMS
* 🎨 Razor Views
* 🧩 Bootstrap
* 🔌 REST API
* 🐘 PostgreSQL
* 🗃️ Entity Framework Core
* 🪶 SQLite for local Umbraco development

---

## 📁 Project Structure

```text
UMBRACO_CMS/
│
├── product-api/
│   └── ProductApi/
│       ├── Controllers/
│       ├── Services/
│       ├── Models/
│       └── Program.cs
│
├── umbraco-web/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Views/
│   └── Program.cs
│
└── .gitignore
```

---

## 📝 Umbraco CMS

Umbraco is used to manage website content such as:

* Page title
* Intro text
* Hero image
* Content pages
* Media

For local development, Umbraco uses SQLite.

The Umbraco database is separate from the product database.

---

## 🛒 Product API

The Product API is a separate ASP.NET Core application.

It handles product data and stores it in PostgreSQL.

### 🔗 API Endpoints

```http
GET    /api/Products
GET    /api/Products/{id}
POST   /api/Products
PUT    /api/Products/{id}
DELETE /api/Products/{id}
```

Example product:

```json
{
  "id": "76aa2f90-44fd-4c20-9305-b1a9ddc1c5d7",
  "name": "Mechanical Keyboard",
  "sku": "KB-001",
  "description": "75% mechanical keyboard",
  "price": 129.99
}
```

---

## 🔌 Umbraco + Product API

The Products page gets content from Umbraco and product data from the Product API.

```text
📝 Umbraco
├── Title
├── Intro
└── Hero Image

        +

🛒 Product API
└── Product List
```

The Razor View handles the UI, while `ProductService` handles the API calls.

```text
🎨 Razor View
      │
      ▼
🎮 Controller
      │
      ▼
⚙️ ProductService
      │
      ▼
🔌 Product API
      │
      ▼
🐘 PostgreSQL
```

---

## 🛡️ Error Handling

The application also handles API errors.

If the Product API is down:

```text
📝 Umbraco CMS
      │
      ▼
⚙️ ProductService
      │
      ▼
🔌 Product API ❌
      │
      ▼
💬 Fallback message
```

The CMS page can still load and show a message instead of breaking the whole page.

---

## 🔎 Product Detail

Product details are loaded using the product ID from the URL.

```text
/products-page/{productId}
```

Example:

```text
/products-page/76aa2f90-44fd-4c20-9305-b1a9ddc1c5d7
```

The ID is then used to call:

```http
GET /api/Products/{id}
```

Product data stays in PostgreSQL and is not duplicated in Umbraco.

---

## 🧠 What I Learned

While building this project, I practiced:

* Setting up Umbraco CMS
* Creating Document Types
* Managing content and media
* Building Razor Views
* Creating ASP.NET Core controllers
* Building REST APIs
* Connecting Umbraco with an external API
* Using PostgreSQL
* Using a service layer
* Using ViewModels
* Handling API errors
* Building dynamic product detail pages

---

## 🚧 Current Status

This is an ongoing learning and portfolio project.

So far, I have built the basic integration between:

```text
📝 Umbraco CMS
      ↓
⚡ ASP.NET Core
      ↓
🔌 Product API
      ↓
🐘 PostgreSQL
```

I plan to add more features as I continue learning.

---

## 🔮 Future Improvements

* ⚡ Caching
* 📄 Pagination
* 🔍 Search and filtering
* 🏷️ Product categories
* 🔐 Authentication
* 🧪 Automated tests
* 🔗 SEO-friendly URLs
* 🐳 Docker

---

### 👨‍💻 Built for learning, practice, and having fun with Umbraco.

Built with **C#, ASP.NET Core, Umbraco CMS, REST API, PostgreSQL, and Bootstrap**.
