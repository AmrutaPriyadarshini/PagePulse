# PagePulse - Website SEO Audit Tool

## Overview

PagePulse is a web application built using ASP.NET Core Razor Pages. It audits a website URL and generates a simple SEO report by analyzing the webpage's HTML.

The application provides:

- HTTP Status Code
- Response Time
- Page Title
- Meta Description
- H1 Tag Count
- Images Missing ALT Text
- Approximate Word Count

---

# Technologies Used

- ASP.NET Core Razor Pages
- C#
- HTML
- CSS
- JavaScript
- Bootstrap 5
- HtmlAgilityPack
- xUnit

---

# Setup Instructions

## Requirements

- Visual Studio 2022
- .NET SDK
- Internet Connection

## Clone Repository

```bash
git clone https://github.com/AmrutaPriyadarshini/PagePulse.git
```

## Restore Packages

```bash
dotnet restore
```

## Run the Project

```bash
dotnet run
```

or press **F5** in Visual Studio.

The application will open in your browser.

---

# API Contract

## Endpoint

```
POST /api/audit
```

## Request

```json
{
    "url":"https://example.com"
}
```

## Success Response

```json
{
    "httpStatus":200,
    "responseTime":245,
    "pageTitle":"Example Domain",
    "metaDescription":"Example description",
    "h1Count":1,
    "imagesWithoutAlt":0,
    "wordCount":112
}
```

## Error Response

### Invalid URL

```json
{
    "error":"Invalid URL."
}
```

### Timeout

```json
{
    "error":"Request timed out."
}
```

### Non HTML Response

```json
{
    "error":"URL does not return HTML."
}
```

---

# Design Decisions

## 1. Service Layer

**Decision**

All website auditing logic is placed inside a separate service (`AuditService`) instead of directly inside the controller.

**Reason**

This separates business logic from request handling, making the application easier to maintain, reuse, and test.

---

## 2. HtmlAgilityPack

**Decision**

HtmlAgilityPack is used to parse HTML instead of regular expressions.

**Reason**

HTML documents are hierarchical and may contain malformed markup. HtmlAgilityPack handles these cases more reliably and simplifies extracting titles, meta tags, headings, and images.

---

## 3. Dependency Injection with HttpClient

**Decision**

The application uses Dependency Injection to provide `HttpClient` to the audit service.

**Reason**

This follows ASP.NET Core best practices, improves testability, and avoids problems caused by creating multiple `HttpClient` instances manually.

---

# Unit Tests

The project contains xUnit tests covering:

- Happy Path
- Missing Title
- No Images

---

# Future Improvements

If I had additional development time, I would add:

- SEO Score
- Canonical Tag Check
- Open Graph Tag Check
- Robots Meta Tag Check
- Export Report to PDF
- Audit History
- Responsive Dashboard

---

# Project Structure

```
PagePulse
│
├── Controllers
├── Models
├── Pages
├── Services
├── wwwroot
├── PagePulse.Tests
├── Program.cs
├── appsettings.json
└── README.md
```

---

# Author

**Amruta Priyadarshini Sahoo**

B.Tech CSE Student
