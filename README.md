# oma-redis, a minimal redis clone written in C# for educational purposes

## Features
	- Set command
	- Start server commnd
## Supported Data Types
	- String
## Getting started
	- Clone the repository
	- Build the project using .NET SDK 8.0
	- Run the server using the command line interface (CLI) with the command 
	
	
```dotnet run -- server start --port <PORT_NUMBER>```. On .NET Console
## Usage
	- Connect to the server using a Redis client or telnet.
	- Use the `SET` command to store key-value pairs in the server.## Dataflow
## Dataflow
```mermaid
sequenceDiagram
    participant U as K‰ytt‰j‰
    participant F as Frontend
    participant B as Backend
    participant DB as Tietokanta
    U->>F: T‰ytt‰‰ lomakkeen
    F->>B: POST /api/tilaus
    B->>DB: Tallentaa tilauksen
    DB-->>B: OK
    B-->>F: 201 Created
    F-->>U: N‰ytt‰‰ vahvistuksen
```
## Stack
	- .NET 8.0
# Packages
	- Spectre.Console.Cli & Spectre.Console
	- Microsoft.extensions.DependencyInjection
	- StackExchange.redis

## Tests

## What have i learned

## Future plans
