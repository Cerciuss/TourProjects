# 🌍 TourProjects — Travel & Tour Management (C# WinForms)

A desktop tour management application built with **C# Windows Forms**, **Entity Framework 6** and **SQL Server**. It manages tour guides and tour locations, shows LINQ-based statistics, and includes a user registration / login flow with OTP-based password reset.

The solution also contains an **N-tier architecture** practice (Entity, DataAccess, Business and Presentation layers) built with EF Code First.

## 🚀 Features

**User Authentication**
- Sign up and log in with username or e-mail
- Passwords stored as **SHA-256 hashes**
- Duplicate e-mail check on registration
- "Forgot password" flow: 6-digit **OTP sent by e-mail** → verification → password reset

**Tour Management (EF Database First)**
- **Guides:** list, add, update, delete and search by ID
- **Locations:** CRUD for city, country, capacity, price, duration (day/night) and assigned guide (guide picked from a ComboBox)

**Statistics Dashboard (LINQ)**
- Total locations, total and average capacity, number of guides
- Average tour price, most expensive and highest-capacity location
- Last added country, average capacity of locations in Türkiye
- Guide-based and city-based queries (e.g. guide of the Rome tour)

## 🏗️ Project Structure

| Project | Description |
|---|---|
| `CSharpEgitimKampi301.EFProject` | Main WinForms app — auth, guide/location CRUD, statistics (EF Database First, `.edmx`) |
| `CSharpEgitimKampi301.EntityLayer` | Entities: `Category`, `Product`, `Order`, `Customer`, `Admin` |
| `CSharpEgitimKampi301.DataAccessLayer` | `KampContext` (DbContext), generic DAL interfaces, EF Code First migrations |
| `CSharpEgitimKampi301.BusinessLayer` | Business logic layer |
| `CSharpEgitimKampi301.PresentationLayer` | WinForms UI for the N-tier project |

## 🛠️ Built With

- **Language:** C#
- **Framework:** .NET Framework 4.7.2, Windows Forms
- **ORM:** Entity Framework 6 (Database First + Code First)
- **Database:** Microsoft SQL Server
- **Other:** ADO.NET (`SqlClient`), `System.Net.Mail` (SMTP), SHA-256 hashing

## 💻 Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/Cerciuss/TourProjects.git
   ```
2. **Open the solution** `CSharpEgitimKampi301.slnx` in Visual Studio.
3. **Restore NuGet packages** (Right-click the solution → *Restore NuGet Packages*).
4. **Set up the database**
   - Create a SQL Server database named `EgitimKampiEfTravelDb` on `localhost` with the `Guide`, `Location` and `signuploginreset` tables.
   - If your server name differs, update the connection strings in `App.config` and `DatabaseConnection.cs`.
5. **Add your own mail credentials:** open `CSharpEgitimKampi301.EFProject/SendOtp.cs` and replace the `YOUR_...` placeholders (marked with comments) with your own Gmail App Password and SMTP (e.g. Mailtrap) credentials. The OTP / password reset feature will not work until you do this.
6. Set `CSharpEgitimKampi301.EFProject` as the startup project and run (**F5**). The app opens on the Register / Login screen.

## 👤 Developer

**Alperen Çerçi**
- LinkedIn: [alperen-çerçi](https://www.linkedin.com/in/alperen-%C3%A7er%C3%A7i-033157324/)
- E-mail: alperencerci74@gmail.com
