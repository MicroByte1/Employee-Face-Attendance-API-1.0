# 👤 Employee Face Attendance API

A secure and scalable facial recognition-based attendance tracking system built as a RESTful API. This solution enables employees to log their attendance by simply submitting a facial image—streamlining traditional check-in/out processes and enhancing workplace efficiency.

---

## 👨‍💻 Role & Contributions

**Role:** Backend Developer  
As the lead backend developer, I architected and implemented the core API functionalities, focusing on:

- High-performance backend architecture  
- Reliable data integrity  
- Seamless integration with facial recognition services  

---

## 🚀 Key Features

- **Facial Recognition Integration**  
  Utilized `FaceRecognitionDotNet` to detect facial landmarks and perform high-accuracy face comparisons.

- **Attendance Trigger Workflow**  
  Upon receiving an image, the API compares it against stored employee facial data. If a match is found, the system logs the attendance event in the database.

- **Image Management**  
  Designed secure endpoints for uploading, updating, and managing employee facial images.

- **Authentication & Security**  
  Implemented robust access controls and validation mechanisms to safeguard sensitive employee data.

- **Database Logging**  
  Attendance records are stored in a structured MS SQL database using Entity Framework Core and LINQ for efficient querying.

- **Frontend Collaboration**  
  Collaborated with Flutter developer **Eng. Abdelrhman** to ensure smooth API consumption and optimal user experience across platforms.

---

## 🛠️ Technology Stack

| Technology              | Purpose                                      |
|------------------------|----------------------------------------------|
| **C# / ASP.NET Core**   | Backend API development                      |
| **MS SQL**              | Relational database for attendance records   |
| **EF Core / LINQ**      | ORM and data querying                        |
| **FaceRecognitionDotNet** | Facial recognition and landmark detection |
| **Flutter (Frontend)**  | UI integration and mobile interface          |
