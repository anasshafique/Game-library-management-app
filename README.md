# 🎮 Game Library & Player Statistics Manager

## 📌 System Purpose

The **Game Library & Player Statistics Manager** is a C# console application designed to manage player profiles, their game libraries, and performance statistics. It provides a comprehensive system for tracking player activity, including hours played and high scores across different games.

This project demonstrates key computer science concepts such as Object-Oriented Programming (OOP), data structures, algorithms (searching and sorting), and file persistence.

---

## ✨ Key Features

### 👤 Player Management

* Add new players with unique IDs

### 🎮 Game Library

* Assign games to players
* Track statistics for each game

### 📊 Statistical Tracking

* Monitor total hours played
* Record high scores

### 🔍 Search Functionality

* Find players by ID (Linear Search & Binary Search)
* Search players by username

### 📈 Reporting

* Generate reports for:

  * Top players by score
  * Most active players by time played

### 💾 Data Persistence

* Save and load all data using JSON files

---

## ▶ How to Run

### ✅ Prerequisites

* .NET Framework or .NET Core SDK installed
* Visual Studio or Visual Studio Code

### 🚀 Steps

1. Open the solution file:

   ```
   CET2007.sln
   ```
2. Build the project:

   ```
   Build → Build Solution
   ```
3. Run the application:

   * Set **CET2007** as the Startup Project
   * Press **F5** or click **Start**
4. The console menu will appear.

---

## 🧪 Unit Tests

To verify system functionality:

1. Open **Test Explorer**
2. Click **Run All**
3. Tests are located in:

   ```
   CET2007.Tests
   ```

---

## 🏗 Design Choices

### Architecture

The system follows a modular architecture with clear separation of concerns:

* **Presentation Layer**
  `MenuManager.cs` handles user interaction, input validation, and display logic.

* **Logic Layer**
  `PlayerManager.cs` contains business logic and coordinates system operations.

* **Data Layer**
  `FileManager.cs` manages file input/output using JSON storage.

* **Model Layer**
  `Player.cs`, `Game.cs`, and `Person.cs` define the core data structures.

---

### Design Patterns

* **Singleton Pattern**
  Used in `Logger.cs` to maintain a single logging instance.

* **Factory Pattern**
  Implemented in `PlayerFactory.cs` for player object creation.

* **Repository Pattern (Partial)**
  `FileManager.cs` centralizes data access logic.

* **Interface Segregation**
  Interfaces such as `ISearchable`, `ISortable`, and `IReportable` ensure modular and structured functionality.

---

## ⚙ Algorithms & Data Structures

* **Lists**
  Uses `List<T>` for dynamic storage of players and games.

* **Linear Search**
  Searches players by ID and username.
  Complexity: **O(n)**

* **Binary Search**
  Fast retrieval of players by ID (requires sorted list).
  Complexity: **O(log n)**

* **Bubble Sort**
  Manual implementation to sort players by hours played.

* **LINQ**
  Used for efficient querying and sorting operations.

---

## 🛡 Error Handling & Data Persistence

* **Robust Exception Handling**
  Try-catch blocks prevent crashes and provide user-friendly messages.

* **JSON Serialization**
  Uses `System.Text.Json` to store data in:

  ```
  players.json
  ```

  Ensures data is readable and portable.

---

## 👨‍💻 Author

Anas
BSc Computer Science Student
