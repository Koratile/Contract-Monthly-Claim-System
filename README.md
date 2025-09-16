# prog6212-part1-MachogaKhumo
# Lecturer Claims Management System (ASP.NET Core MVC)

## 📌 Project Overview
This project is a prototype **Lecturer Claims Management System** developed in **ASP.NET Core MVC**.  
It provides lecturers with a professional and user-friendly **portal** to manage their claims, track statuses, and upload supporting documents.  

The system is **non-functional** (no database connectivity) and is intended to serve as a **prototype/demo** for academic purposes.  
Dummy data is used to showcase the **GUI design, usability, and workflow**.

---

## 🎯 Features & Functionality (GUI Walkthrough)

### 👨‍🏫 Lecturer Portal
- **Dashboard**  
  - Displays lecturer information.  
  - Quick navigation via **cards**: Submit Claim, View Claim History, Upload Documents, Track Claim Status.  
  - Provides a professional, centralized landing page after login.  

- **Submit Claim**  
  - Form-based interface to capture claim details (e.g., hours worked, rate, total).  
  - Option to attach supporting documents (non-functional, for demo only).  

- **Claim History**  
  - Displays previously submitted claims using dummy data.  
  - Includes claim ID, submission date, amount, and **status (Pending, Approved, Rejected)**.  

- **Upload Documents**  
  - Dedicated tab for uploading supporting documents.  
  - Allows lecturers to manage files separately from the claim form.  
  - Non-functional, designed for prototype demonstration only.  

- **Track Claim Status**  
  - Provides a **status view** for claims.  
  - Statuses are dummy-generated to illustrate how lecturers would follow progress.  

---

## ⚙️ Technical Details

- **Framework:** ASP.NET Core MVC (C#)  
- **IDE:** Visual Studio 2022  
- **Frontend:** Razor Views + Bootstrap 5  
- **Backend:** In-memory dummy data (no database connection)  
- **Version Control:** GitHub (commits reflect incremental development)  

---

## 🚀 Setup & Run Instructions

1. Clone the repository:
   ```bash
   git clone https://github.com/IIEMSA/prog6212-part1-MachogaKhumo.git
````

2. Open the solution in **Visual Studio 2022**.
3. Build the solution (`Ctrl+Shift+B`).
4. Run the project using **IIS Express** or `dotnet run`.
5. The web application will launch in your browser.

---

## 📄 Documentation (in Repository)

The repository also contains the **Word document report** which includes:

* **Design Choices & Structure** (rationale for MVC, dummy data, and GUI layout).
* **Assumptions & Constraints** (non-functional, in-memory prototype).
* **UML Class Diagram** (database design representation).
* **Project Plan** (tasks, dependencies, and Gantt-style timeline).
* **GUI Screenshots** (Dashboard, Submit Claim, Upload Documents, Claim Status).

This document complements the code and provides the academic write-up required for assessment.

---

## 🎓 Notes

* This is a **prototype project** built for academic assessment (POE).
* Dummy data is used to demonstrate features — no persistent storage is implemented.
* The focus is on **GUI design, user experience, and demonstrating workflows**.
