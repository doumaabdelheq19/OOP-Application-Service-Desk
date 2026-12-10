# OOP Application – IT Service Desk Management System

**Student:** Abdelheq DOUMA BOUTHIBA  
**Album number:** 72359

## 1. Application description

This console-based application models an IT service desk. Customers request technical assistance through incident tickets or service requests. Support agents receive assignments and resolve tickets. The service desk registers tickets, tracks their status and displays their resolution targets. Both Python and C# implementations demonstrate the same object-oriented model using fictional sample data.

## 2. Domain analysis

The main nouns in the problem description are customer, support agent, ticket, incident, service request and service desk. Each represents a separate responsibility. Incidents and service requests are specialized types of tickets, while customers and agents are associated with tickets rather than inheriting from them.

## 3. Classes, properties and methods

| Class | Responsibility | Main properties | Main methods |
|---|---|---|---|
| Ticket (abstract) | Common ticket lifecycle | ID, title, customer, status, agent | assign, resolve, resolution_hours, summary |
| IncidentTicket | Technical incidents | inherited properties, priority | resolution_hours |
| ServiceRequest | Standard requests | inherited properties | resolution_hours |
| Customer | Requester identity | ID, name | constructor |
| SupportAgent | Support employee identity | ID, name | constructor |
| ServiceDesk | Ticket registry and coordination | private ticket dictionary | register, assign, resolve, show |

Python uses snake_case method names; C# uses PascalCase. Constructors initialize required data. Ticket IDs are generated as UUIDs/GUIDs; sample customer and agent IDs are distinct supplied identifiers. The service desk is a single coordinating object rather than a stored domain entity.

## 4. Class relationships

- **Inheritance:** IncidentTicket and ServiceRequest are kinds of Ticket.
- **Association through a property and constructor:** each Ticket references a Customer supplied at construction.
- **Association through a method parameter:** assigning a SupportAgent creates a relationship between the ticket and agent.
- **Aggregation through a collection:** ServiceDesk stores independently created Ticket objects in a dictionary.
- **Identifier-based lookup:** ServiceDesk uses ticket IDs to locate tickets for assignment and resolution.

```mermaid
classDiagram
    Ticket <|-- IncidentTicket
    Ticket <|-- ServiceRequest
    Ticket --> Customer : requester
    Ticket --> SupportAgent : assigned agent
    ServiceDesk o-- Ticket : registry
    class Ticket {
        <<abstract>>
        +assign(agent)
        +resolve()
        +resolution_hours()
        +summary()
    }
```

## 5. Four principles of OOP

**Encapsulation:** Ticket status and agent are protected by private fields in Python and private setters in C#. The assign and resolve methods enforce lifecycle rules. A resolved ticket cannot be assigned again, and an unassigned ticket cannot be resolved. The registry is private.

**Inheritance:** IncidentTicket and ServiceRequest inherit common properties and methods from Ticket, avoiding duplicated lifecycle logic.

**Polymorphism:** The service desk stores both concrete ticket types through a common abstraction. Calling summary invokes the appropriate resolution-hours implementation. Incidents have priority-dependent targets of 4, 8 or 24 hours; service requests have a 48-hour target.

**Abstraction:** Ticket uses Python ABC and abstractmethod, and the C# abstract class and abstract method. Concrete ticket classes must implement the resolution-hours operation.

## 6. Running the application

From the repository root:

Python 3.8 or later:

```bash
python Python/main.py
```

C# with .NET 8 SDK:

```bash
dotnet run --project CSharp/ServiceDesk.csproj
```

No external dependencies are required. The demonstration runs automatically using sample data; an interactive menu is not required by the assignment.

## 7. Sample execution

The application creates two tickets and displays their initial status. It then assigns and resolves the incident and assigns the service request. The final state is:

| Ticket | Status | Agent | Resolution target |
|---|---|---|---|
| CRM unavailable | Resolved | Sam | 4 hours |
| Request software access | Assigned | Sam | 48 hours |

Attempting to resolve the already resolved incident produces a validation message. Generated ticket IDs vary between runs. Resolution targets are illustrative durations, not real-time deadline tracking.

## 8. GitHub repository

The source code is organized into separate directories for Python and C# implementations. Git can be used to track changes and manage development branches. All project documentation is contained in this README.

## 9. Conclusion

This assignment demonstrates the implementation of object-oriented programming concepts in Python and C#. The service desk model illustrates constructors, properties, methods, unique identifiers, class relationships and the four fundamental principles of OOP. Implementing the same model in both languages provides an opportunity to compare their syntax and object-oriented structures. Responsibilities are separated to keep the application readable and maintainable.

AI assistance was used to help design the class structure, generate the initial implementations and prepare documentation.

**Student:** Abdelheq DOUMA BOUTHIBA  
**Album Number:** 72359
