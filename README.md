# ASP.NET Core MVC Machine Test

This project is developed as part of the ASP.NET MVC Machine Test.  
It implements **Category** and **Product** management with CRUD operations and server-side pagination.  

---

## ✅ Features Implemented
1. **Category Master**  
   - Create, Read, Update, Delete operations  

2. **Product Master**  
   - Create, Read, Update, Delete operations  
   - Each product belongs to a category (foreign key relation)  

3. **Product List View**  
   - Displays the following columns:  
     - ProductId  
     - ProductName  
     - CategoryId  
     - CategoryName  

4. **Server-Side Pagination**  
   - Records are fetched from the database according to the page size.  
   - Example: if page size = 10 and user is on page 9, then records 90–100 are fetched.  

---

## 🛠️ Technologies Used
- ASP.NET Core MVC (.NET 6 / .NET 7 / .NET 8)  
- Entity Framework Core (Code First)  
- SQL Server  
- Bootstrap (for UI)  

---

## ⚡ Setup Instructions

1. **Clone the repository**
   ```bash
   git clone https://github.com/apurvatupdauru/Asp.Net-Core-MachineTestMvc.git
