
## Lecturer Claims Management System

### (ASP.NET Core MVC — Part 2)

## 📌 Project Overview

The **Lecturer Claims Management System** is a digital platform designed to streamline the **submission, verification, and approval** of monthly claims for part-time lecturers.
This project builds upon the **prototype from Part 1** by introducing a **functional backend**, **database integration**, **user roles**, and **unit testing** for reliability.

The system supports three user roles — **Lecturer**, **Programme Coordinator**, and **Academic Manager** — each responsible for different stages of the claim lifecycle.

---

## 🎯 System Features (User-Centered)

### 👨‍🏫 Lecturer Interface

* **Claim Submission Form**
  Lecturers can submit new claims by entering teaching hours, hourly rate, and claim details.
  Supporting documents (PDF) can be uploaded through an interactive form.
* **Claim Tracking Dashboard**
  Displays claim history with real-time status updates — *Pending, Verified,* or *Approved*.
* **Document Uploads**
  Secure section for adding or viewing attached claim files.

---

### 🧾 Programme Coordinator Interface

* **Verification Panel**
  Displays pending lecturer claims requiring review.
* **Claim Review & Decision**
  Coordinators can **verify** or **reject** submitted claims.
* **Document Access**
  Claims include direct access to attached PDFs for review before decision-making.

---

### 🎓 Academic Manager Interface

* **Approval Overview**
  Shows claims verified by coordinators awaiting managerial approval.
* **Approval Actions**
  Allows managers to finalize claims, marking them as officially approved for payment processing.
* **Summary Reporting**
  Provides a summarized list of total claims processed within a specific period.

---

## 🧩 Enhancements from Part 1 to Part 2

| Category                | Part 1                   | Part 2 Update                                                           |
| ----------------------- | ------------------------ | ----------------------------------------------------------------------- |
| **Data Handling**       | Dummy in-memory data     | Real database connection using **SQLite**                               |
| **Functionality**       | Static GUI prototype     | Fully functional role-based claim workflow                              |
| **Users**               | Single lecturer mockup   | Three users: Lecturer, Programme Coordinator, Academic Manager          |
| **Persistence**         | None                     | Claims, Users, and Documents stored in database                         |
| **Document Management** | Demo upload UI           | Real file storage using absolute path referencing (`Path.Contains()`)   |
| **Testing**             | None                     | Added **Unit Tests** project to validate business logic and controllers |
| **Design Plan**         | Basic estimated timeline | Realistic task durations and milestones based on actual workload        |
| **Version Control**     | Basic commits            | 10 structured commits reflecting incremental feature additions          |

---

## ⚙️ Technical Overview

* **Framework:** ASP.NET Core MVC (C#)
* **Database:** SQLite (for simplicity and portability)
* **IDE:** Visual Studio 2022
* **Styling:** Bootstrap 5 (color palette includes soft blues like `#bfd7ed` for consistency and clarity)
* **Version Control:** GitHub with incremental commits and detailed messages
* **Testing:** xUnit-based Unit Testing project within the same solution

---

## 🧪 Testing Overview

A **dedicated Unit Test project** was added in Part 2 to ensure code reliability.
Tests cover:

* Claim calculation logic
* Role-based access verification
* File handling and path validation
* Claim submission and verification workflows

All tests are asynchronous (`async`) to allow multiple test executions simultaneously, improving efficiency during validation.

---

## 🚀 Setup & Run Instructions

1. **Clone the repository:**

   ```bash
   git clone https://github.com/IIEMSA/prog6212-part2-MachogaKhumo.git
   ```
2. **Open** the solution in **Visual Studio 2022**.
3. **Build** the solution (`Ctrl + Shift + B`).
4. **Run** the project using **IIS Express** or `dotnet run`.
5. Access the system through your browser — the login will allow you to act as one of the three system users.

---

## 🧾 Documentation (LECTURER FEEDBACK:Refrain from mentions code terms in your task like controllers, views rather something like designing an interface for claim submission, timeframes for task can also be realist than underestimating.)

The project was done in an iterative Agile based approach where functionality was delivered in phases. This guaranteed gradual development and chances to perfect GUI components and modelling of the system according to academic needs.

A phased project plan was followed to ensure timely delivery:
1.	Requirements Gathering:
•	Define system roles, claim lifecycle, and minimum features.
2.	Database and Models:
•	Design UML class diagram and implement models (User, Claim, Approval, Document).
3.	Controllers:
•	Implement HomeController, LecturerController, and AdminController.
•	Add role-based session logic.
4.	Views:
•	Create role-specific dashboards and navigation layouts.
•	Add forms for claim submission, uploading documents, and approving claims.
5.	Dummy Data Integration:
•	Populate in-memory lists for claims, documents, and users.
•	Make sure that roles are well divided in navigation.
6.	GUI Refinement:
•	Insert Bootstrap styling, dashboards with the help of cards, and Upload Documents tab.
•	Ensure navigation clearly separates roles.
7.	Testing & Documentation:
•	Walk through each role’s workflow with dummy data.
•	Capture GUI screenshots in visual studio.
•	Write report, UML diagram, and README file.

Dependencies:
o	Models had to be completed before controllers.
o	Controllers informed the views.
o	Dummy data depended on finalized models.

Resources:
o	Frameworks: ASP.NET Core MVC, Bootstrap.
o	Tools: Visual Studio 2022, GitHub for version control, Canva for colour palette, MS Word for documentation.
o	Languages: C#, Razor (views), HTML/CSS.


---

## 🎥 **Project Demonstration Video**
Watch the walkthrough and demo of the Lecturer Claims Management System on YouTube: [https://youtu.be/fXwxkJ_66bE
]

---

## 🎓 Academic Context

This project is part of the **PROG6212** module POE for Semester 2, 2025.
The focus of Part 2 is on **backend functionality, database integration, and test-driven validation**, ensuring the system transitions from a prototype to a functioning academic-grade application.

---
