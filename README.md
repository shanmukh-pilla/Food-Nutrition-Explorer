# Food Nutrition Explorer

An interactive Unity prototype that explores how contextual information can be attached to digital objects and revealed through direct user interaction within a real-time 3D environment.

<img width="1025" height="452" alt="Screenshot 2026-06-15 at 9 18 51 PM" src="https://github.com/user-attachments/assets/1f5dcc64-685b-498b-98f2-3efc83525ed8" />

---

## Overview

Food Nutrition Explorer is a Unity-based interactive application that investigates object-based interaction and contextual information visualization.

Users interact with food objects placed inside a 3D scene. When an object is selected, the system retrieves associated nutritional information and dynamically updates an information panel.

While the prototype uses food and nutrition as the application domain, the underlying interaction model is applicable to educational tools, retail experiences, training environments, and mixed reality systems.

---

## Motivation

Mixed Reality, Spatial Computing, and Interactive Systems increasingly focus on delivering information in context rather than through traditional interfaces.

This project explores a simple version of that idea:

- How can information be attached to objects?
- How can user interaction trigger information retrieval?
- How can contextual information be visualized in real time?
- How can interactive environments support exploration and discovery?

---

## Features

- Interactive object selection
- Dynamic information updates
- Real-time UI interaction
- Contextual information visualization
- Event-driven architecture
- Modular Unity components

---

## Technology Stack

### Engine

- Unity 6

### Programming Language

- C#

### UI

- Unity UI
- TextMeshPro

---

## System Workflow

```text
User Interaction
        ↓
Object Selection
        ↓
Event Trigger
        ↓
Information Retrieval
        ↓
UI Update
        ↓
Contextual Information Display
```

---

## Application Structure

```text
Assets
├── Materials
├── Scenes
├── Scripts
├── Images
└── UI
```

---

## Food Categories

The prototype currently includes:

- Banana
- Apple
- Chocolate
- Coca-Cola

Each object contains associated nutritional information that is displayed when selected.

---

## Core Components

### FoodInfo

Stores contextual nutritional information associated with each food object.

### FoodClickHandler

Handles object selection and interaction events.

### FoodManager

Manages communication between scene objects and the user interface.

### Nutrition Panel

Displays dynamically updated contextual information based on user interaction.

---

## Key Concepts Explored

- Object-Based Interaction
- Contextual Information Systems
- Interactive User Interfaces
- Event-Driven Programming
- Real-Time Information Visualization
- Human-Computer Interaction (HCI)

---

## Running the Project

### Clone Repository

```bash
git clone https://github.com/shanmukh-pilla/Food-Nutrition-Explorer.git
```

### Open Project

```text
Unity Hub
    ↓
Open Project
    ↓
Food Nutrition Explorer
```

### Run

Open:

```text
Assets/Scenes/MainScene
```

Click:

```text
Play
```

Select food objects to view nutritional information.

---

## Future Improvements

- 3D food models
- Mobile deployment
- Nutritional database integration
- Search and filtering
- Augmented Reality support
- Personalized recommendations
- Voice interaction
- Spatial information overlays

---

## Learning Outcomes

This project provided hands-on experience with:

- Unity Development
- C# Scripting
- Component-Based Architecture
- Event-Driven Interaction
- Dynamic UI Systems
- Interactive Environment Design

---

## Repository

Created as part of an exploration into interactive systems, spatial interfaces, and contextual information visualization using Unity.

---

## Author

**Shanmukh Pilla**
