# 🏢 HR & Payroll Management System

A professional, enterprise-level **HR & Payroll Management System** built with **.NET 10**, **WPF (XAML)**, **SQLite**, **Entity Framework Core**, and **ML.NET**. This desktop application demonstrates modern HR operations, payroll automation, reporting, and AI-powered analytics in a clean, user-friendly interface.

[![Download Latest Release](https://img.shields.io/badge/⬇-Download%20Latest%20Release-blue?style=for-the-badge)](https://github.com/chaudharyrizwan1876/HR-Payroll-Management-System/releases/latest)

---

# 🔑 Demo Login Credentials

| Role | Email | Password |
|------|-------|----------|
| **Admin** | admin@hrpayroll.com | Admin@123 |

> ⚠️ These credentials are for demonstration purposes only.

---

# 📸 Features Overview

## 👥 Employee Management

- Add, edit, and delete employees
- Department & designation management
- Employee code auto-generation
- CNIC, contact details & profile photo
- Employee search and filtering

---

## 📅 Attendance Management

- Daily attendance marking
- Present / Absent / Half Day / Leave / Holiday
- Bulk attendance support
- Department-wise filtering
- Monthly attendance reports

---

## 🏖 Leave Management

- Leave request submission
- Annual, Casual, Sick & Maternity leave
- Approve / Reject workflow
- Leave balance tracking
- Pending approvals dashboard

---

## 💰 Payroll Management

- Monthly payroll generation
- Pakistan FBR Tax Slab (2024–25)
- EOBI & PESSI deductions
- Loan installment deduction
- Automatic salary calculations
- Salary slip generation

---

## 📄 Salary Slips

- Employee-wise salary slips
- Monthly salary history
- Detailed earnings & deductions
- PDF Preview
- Print-ready format

---

## 🪙 Loan Management

- Employee loan issuance
- EMI tracking
- Remaining balance calculation
- Loan status management

---

## ⭐ Performance Appraisal

- Quarterly employee evaluations
- Technical skills scoring
- Communication assessment
- Teamwork evaluation
- Leadership & punctuality scores
- Automatic overall score calculation

---

## 💼 Recruitment Management

- Job posting
- Candidate management
- Hiring workflow
- Recruitment stages
- Department-wise hiring

---

## 📊 Reports

- Employee Reports
- Attendance Reports
- Payroll Reports
- Leave Reports
- Loan Reports
- Performance Reports
- PDF Export
- Print Support
- Date Filtering

---

# 🧠 AI / Machine Learning Features

Built using **ML.NET**

| Feature | Description |
|----------|-------------|
| **Employee Attrition Prediction** | Predicts employees who are likely to leave the organization |
| **Payroll Anomaly Detection** | Detects duplicate salaries, ghost employees and unusual payroll activities |
| **Performance Trend Prediction** | Predicts future employee performance using historical appraisal data |
| **Recruitment Scoring** | Automatically ranks candidates based on multiple hiring factors |
| **Attendance Pattern Analysis** | Identifies abnormal attendance and leave patterns |

---

# 🛠 Technology Stack

| Layer | Technology |
|--------|------------|
| **Framework** | .NET 10 |
| **Desktop UI** | WPF (XAML) |
| **Database** | SQLite |
| **ORM** | Entity Framework Core 10 |
| **Machine Learning** | ML.NET 5 |
| **PDF Reports** | QuestPDF |
| **Authentication** | BCrypt.Net |
| **Architecture** | Layered Architecture (Models → Data → Services → Desktop) |

---

# 🚀 Getting Started

## Option 1 — Download Ready-to-Use Application (Recommended)

Download the latest release from:

👉 **https://github.com/chaudharyrizwan1876/HR-Payroll-Management-System/releases/latest**

Steps:

1. Download the latest ZIP file.
2. Extract it.
3. Open the extracted folder.
4. Run:

```
PayrollManagementSystem.Desktop.exe
```

No additional setup is required.

---

## Option 2 — Build From Source

### Prerequisites

- .NET 10 SDK
- Windows 10 / Windows 11
- Visual Studio 2022 or VS Code

Clone the repository:

```bash
git clone https://github.com/chaudharyrizwan1876/HR-Payroll-Management-System.git
```

Navigate to project:

```bash
cd HR-Payroll-Management-System
```

Restore packages:

```bash
dotnet restore
```

Run the application:

```bash
dotnet run --project PayrollManagementSystem.Desktop/PayrollManagementSystem.Desktop.csproj
```

---

# 🗄 First Run

On the first launch the application automatically:

- Creates the SQLite database
- Seeds departments & designations
- Creates the default Admin account
- Generates sample employees
- Generates attendance history
- Prepares demo payroll data

---

# 📁 Project Structure

```
PayrollManagementSystem
│
├── PayrollManagementSystem.Desktop
├── PayrollManagementSystem.Services
├── PayrollManagementSystem.Data
├── PayrollManagementSystem.Models
└── PayrollManagementSystem.slnx
```

---

# ✨ Highlights

- Modern WPF Desktop UI
- Layered Architecture
- SQLite Database
- Entity Framework Core
- Machine Learning Integration
- PDF Report Export
- Clean & Maintainable Code
- Professional Project Structure
- Suitable for Portfolio & Learning

---

# 📄 License

This project is available for educational and portfolio purposes.

---

# 👨‍💻 Author

**Rizwan Chaudhary**

GitHub:
https://github.com/chaudharyrizwan1876
