<div align="center">

<img src="docs/images/logo.jpg" alt="StudyPlanner" width="420" />

### Plan your courses. Know your workload. Keep everything saved.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square)
![WPF](https://img.shields.io/badge/UI-WPF-14213D?style=flat-square)
![MVVM](https://img.shields.io/badge/Pattern-MVVM-1F7A70?style=flat-square)
![Phase 1](https://img.shields.io/badge/Phase%201-Complete-1F7A70?style=flat-square)
![Phase 2](https://img.shields.io/badge/Phase%202-Soon-E07A1F?style=flat-square)

</div>

---

## About

**StudyPlanner** is a Windows desktop application built with **C# / .NET 8 / WPF** that helps a student keep track of courses, credit hours and, in the next phase, assignments and deadlines.

The project grows in small weekly steps. Each step is built on top of the previous one and is tested before the next begins. **Phase 1** delivers the smallest working core: add a course, see the total credit hours, and keep everything saved.

| | |
|---|---|
| **Platform** | Windows desktop |
| **Language** | C# |
| **Framework** | .NET 8, WPF |
| **Architecture** | MVVM |
| **Storage** | Local JSON file (`courses.json`) |

---

## Phase 1: the core

### What works today

- **Add a course** with a title, a code and credit hours.
- **See all courses** in a list.
- **Total credit hours** updates after every add.
- **Saved automatically** to `courses.json` and loaded again when the app starts.
- **Safe start:** if `courses.json` is missing or damaged, the app opens with an empty list and keeps working.
- **Input check:** a credit-hours value that is not a number is not stored.
- **Unit tests** for the course model.

### Current build

The window below is the working Phase 1 build. It is a **temporary test interface**: the goal of this phase is the logic, so we kept the screen simple (four standard WPF controls) to avoid UI bugs while the code changes.

<div align="center">
<img src="docs/images/current-ui.png" alt="Current StudyPlanner window" width="620" />
</div>

---

## The prototype

Before writing the real interface we designed a prototype. It fixes the layout, the controls and the look, while the code is still changing.

**Style:** soft glass (glassmorphism): frosted cards, soft shadows and rounded corners.

**Palette**

| Color | Hex | Used for |
|---|---|---|
| Navy | `#14213D` | Text and titles |
| Teal | `#1F7A70` | Course tags and totals |
| Orange | `#E07A1F` | The Add button |
| Paper | `#F4F1EA` | Window background |
| Red | `#D9383A` | Input errors |

### 1. Main window

One screen, four controls: a course list, a form with three text boxes, an Add button, and the Total Hours text.

<div align="center">
<img src="docs/images/prototype-main.png" alt="Prototype: main window" width="760" />
</div>

### 2. Empty state

Shown on the first launch, or when `courses.json` is missing or damaged. The app starts with an empty list and keeps working.

<div align="center">
<img src="docs/images/prototype-empty.png" alt="Prototype: empty state" width="760" />
</div>

### 3. Invalid input

A wrong credit-hours value is flagged in the form. In the current build a non-number is not stored; the clear error message is planned.

<div align="center">
<img src="docs/images/prototype-invalid.png" alt="Prototype: invalid input" width="760" />
</div>

### 4. After adding a course

The new course appears in the list, Total Hours updates and the form clears.

<div align="center">
<img src="docs/images/prototype-after-add.png" alt="Prototype: after adding a course" width="760" />
</div>

> The department line and the course counter in the prototype are design ideas that are not built yet.

---

## From prototype to build

The Phase 1 window already follows the prototype's structure. Every prototype element maps to a standard WPF control:

| Prototype element | WPF control | Status in Phase 1 |
|---|---|---|
| Course list | `ListBox` | Built |
| Title, Code, Credit Hours fields | `TextBox` x 3 | Built |
| Add button | `Button` | Built |
| Total Hours | `TextBlock` | Built |
| Soft glass cards, colors, rounded corners | Styles and templates | Phase 2 |
| Clear validation message | Error text in the form | Phase 2 |

```
 Prototype                 Phase 1 build                Phase 2
 (look and layout)   -->   (working logic, simple UI)   -->   (real UI on the finished logic)
```

We build the functions first and redesign the full interface later, so UI work does not slow the code down. Front-end problems grow with every code update, so the redesign starts once each function is stable.

---

## Architecture

The project uses **MVVM**, so the window contains no logic.

| Layer | File | Responsibility |
|---|---|---|
| Model | `Models/Course.cs` | Course data: title, code, credit hours |
| Storage | `Services/CourseStorage.cs` | Save and load `courses.json`; empty list if the file is missing or damaged |
| ViewModel | `MainViewModel.cs`, `RelayCommand.cs` | Course list, total hours and the Add command |
| View | `MainWindow.xaml` and its code-behind | Form, list and total, bound to the ViewModel |
| Tests | `CourseTests.cs` | Unit tests for the model |

---

## Getting started

**Requirements:** Windows, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
# build
dotnet build

# run the app (from the folder that contains the WPF project file)
dotnet run

# run the unit tests
dotnet test
```

Your courses are stored in `courses.json`. Delete the file to start again with an empty list.

### Libraries

| Library | Use | License |
|---|---|---|
| .NET 8 / WPF | Framework and UI | MIT |
| System.Text.Json | Reading and writing `courses.json` | MIT |
| xUnit | Unit tests | Apache-2.0 |

### Known limitations (Phase 1)

- The interface is a temporary test window, not the final design.
- A non-numeric credit-hours value is not stored, but the error message is not shown yet.
- Courses can be added only; edit and delete come later.

---

## Phase 2

<div align="center">

### Soon

</div>

The next phase builds on the finished core, one function at a time, and brings the prototype's look to the real interface.

*Details will be added here as Phase 2 starts.*
