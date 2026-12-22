# ☕ Tahmeesa (تحميصة) — Coffee Roasters & Cafe

An ASP.NET Core MVC web application for a specialty coffee roastery and street cafe, built with **ASP.NET Core Identity**, **Role-Based Access Control (Admin & User)**, **Entity Framework Core**, and **SQL Server**.

## ✨ Key Features
- **Authentication & Authorization:** Registration, Login, Logout, and hashed passwords using ASP.NET Core Identity.
- **Role-Based Access Control (RBAC):**
  - **Admin Role (Seeded):** Full CRUD on Products (Coffee Beans & Drinks), AJAX instant deletion, dashboard KPIs, and full order management.
  - **User Role (Default on Register):** Read-only access to the menu, plus full CRUD on their own orders (Create, View, Edit quantity/notes, and Return/Cancel with automatic stock restoration).
- **Role-Tailored Homepage:** Dynamic homepage layout and statistics based on `User.IsInRole("Admin")`.
- **JavaScript Interactivity:**
  - Client-side form validation and real-time order total calculation.
  - Instant menu filtering and live search without page refresh.
  - AJAX product deletion (Admin) and order return/cancellation (User) using Fetch API.
- **UI Design:** Custom dark-coffee RTL responsive theme (`CSS` + Google Fonts).

## 🛠️ Tech Stack
- ASP.NET Core MVC (.NET 9)
- ASP.NET Core Identity
- Entity Framework Core (Code-First) & SQL Server
- HTML5, Custom CSS3, Vanilla JavaScript (Fetch API)

## 🚀 How to Run Locally
1. Clone the repository:
   ```bash
   git clone [https://github.com/zeyad-farouk/Tahmeesa.git](https://github.com/zeyad-farouk/Tahmeesa.git)
   ```
2. Open `Tahmeesa.sln` in **Visual Studio 2022**.
3. Update the `DefaultConnection` server name in `appsettings.json` to match your local SQL Server instance.
4. Open **Package Manager Console** and run:
   ```powershell
   Update-Database
   ```
5. Press **F5** to run the app (roles, default Admin account, and starter products are seeded automatically on first launch).

## 🔑 Default Admin Account
- **Email:** `admin@tahmeesa.com`
- **Password:** `zoz1855`

## 👥 Team
- Zeyad Farouk
- Beshoy Gerges