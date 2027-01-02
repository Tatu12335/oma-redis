# oma-redis, a minimal redis clone written in C# for educational purposes

## Features
	- Set command (Very soon)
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
```  ```

## Dataflow(As of now, the command support is pretty limitted so the diagram is pretty simple)
```mermaid
sequenceDiagram
    Client ->> Command : Sends ping command for example
    Command ->> Serializer : Serializes given command
    Serializer ->> Client : Sends serialized command back to the client
    Client ->> Server : Send the data to the server
    Server ->> Client : Sends back a response in this case the string "PONG"
	
```
## Stack
	- .NET 8.0
# Packages
	- Spectre.Console.Cli & Spectre.Console
	- Microsoft.extensions.DependencyInjection
##	Design decisions
	- In the middle of the project, decided to refactor client, server, protocol, and the "ServiceCollector" (In the lack of a better word), 
	  to smaller projects inside the solution. Because i wanted the structure clearer.

	- Decided to keep the RESP-data as a string, and not byte[] for pretty long. performance wise, i think it might not have been the best decision,
	  but i wont make the conversion too eary, unless the performance after testing is really bad.

	- Not using await in the acceptConnections loop, because the tcpSocket would be disposed too early.

	- The infrastructure is in the services layer, because i thought it would be let's say over abstraction at this point (22.12.2026)
## Tests

## What have i learned

## Future plans
