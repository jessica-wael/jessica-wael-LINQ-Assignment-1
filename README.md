# 🧩 LINQ Assignment — Real Business Queries on a Live LMS

## 👩‍💻 Student Information

| | |
|---|---|
| **Name** | Jessica Wael Khalaf |
| **Track** | Backend .NET |
| **Group** | 3 |


## 📌 Overview

This project answers 20 business requests from a university LMS (registrar, CFO, dean, academic advisor, student portal, and others). Each request is solved with one clean LINQ query, run on the seeded database, and printed to the console.

Q01 and Q02 are written twice, in method syntax and in query syntax, and print the same result. The other queries use method syntax.

## 📂 Project Structure

```
jessica-wael-LINQ-Assignment-1/
├── README.md
├── global.json
├── LmsLinq.sln
├── LmsLinq.slnx
└── LmsLinq/
    ├── Program.cs      # the 20 queries, each under its // Qxx comment
    ├── Models/         # Student, Course, Section, Enrollment, Invoice, ...
    └── Data/           # LmsDb and the seeder
```

## 🔎 What the Queries Do

| Query | Request |
|---|---|
| Q01 | 2025 students inactive for 30+ days (or never logged in) |
| Q02 | Lesson plan and total minutes of the first module of CS101 |
| Q03 | 2026-SPRING sections with zero students |
| Q04 | 5 most senior instructors of the SE department |
| Q05 | One student's weekly schedule |
| Q06 | Instructor's sections: enrolled / capacity, fill %, waitlist |
| Q07 | Total and largest payment per payment method |
| Q08 | Instructors with no section this term |
| Q09 | Courses tab of the search "data" |
| Q10 | Next student to promote from each waitlist |
| Q11 | Class roster, page 2 |
| Q12 | One invoice: lines, paid, remaining |
| Q13 | Emails of unpaid-invoice students, in batches of 100 |
| Q14 | Courses a student can register next |
| Q15 | Probation students with an absence |
| Q16 | Perfect attendance award, 2025-SPRING |
| Q17 | At-risk students: low GPA and owing money |
| Q18 | 5 hardest courses of 2025-SPRING |
| Q19 | Student transcript, credits earned, last term |
| Q20 | Courses that need an extra section |

## ▶️ How to Run

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Clone the repository and open the folder.
3. Run `dotnet run --project LmsLinq` (or open `LmsLinq.sln` in Visual Studio and press `Ctrl + F5`).
4. The program builds and prints the result of all 20 queries, one after the other.

## 🛠️ Technologies Used

- C#
- .NET 10
- LINQ (method syntax and query syntax)
- Visual Studio
- Git & GitHub