# oma-redis, a minimal redis clone written in C# for educational purposes

## Features
	- Set command
	- Start server commnd
## Supported Data Types
	- String
## Getting started
	- Clone the repository
	- Build the projects (Client, Server, Protocol, & ServiceCollector)  using .NET SDK 8.0
	- Run the server using the command line interface (.NET CLI) where the Server.csproj is located with the command 
```dotnet run -- server start --port <PORT_NUMBER>```.
## Usage
	- Move to the folder that holds Client.csproj
	- Run the command
``` dotnet run -- set <key> <value> ```

## Dataflow
```mermaid
sequenceDiagram
    participant U as User
    participant C as Command
```
## Stack
	- .NET 8.0
# Packages
	- Spectre.Console.Cli & Spectre.Console
	- Microsoft.extensions.DependencyInjection
##	Design decisions
	- In the middle of the project, decided to refactor client, server, protocol, and the "ServiceCollector" (In the lack of a better word), 
	  to smaller projects inside the solution.
## Tests

## What have i learned

## Future plans
