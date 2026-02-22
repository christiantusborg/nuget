# QuVian.SharedLibrary.Basics.Dispatchers
The **QuVian.SharedLibrary.Basics.Dispatchers** package provides a robust implementation of the `Dispatcher` pattern for .NET 9.0 applications. This library facilitates building modular, scalable, and testable request handling pipelines as part of modern .NET applications. It integrates pipeline behaviors, middleware, and request/response handling in an extensible and simplified manner.
## Table of Contents
- [Features](#features)
- [Installation](#installation)
- [Usage](#usage)
- [IPipelineBehavior<TRequest, TResult>](#IPipelineBehavior)
- [API Documentation](#api-documentation)
- [Help File Template](#help-file-template)
- [License](#license)
- [Contributing](#contributing)
- [Acknowledgements](#acknowledgements)
- [Contact](#contact)

## Features
- **Dispatcher Pattern**: Built-in implementation of the mediator design pattern.
- **Pipeline Behaviors**: Easily integrate cross-cutting concerns like logging, validation, etc.
- **Modular Request Handling**: Designed for building extensible architectures.
- **Dependency Injection**: Register handlers, behaviors, and middleware seamlessly with `.NET`'s DI container.
- **Modern Architecture**: Supports latest C# features (e.g., `async/await`, `foreach await`, and higher-level tasks).
- **Extensibility**: Add custom handlers, validators, or behaviors to extend the dispatcher pipeline.

## Installation
Install this package via **NuGet**:
``` bash
dotnet add package QuVian.SharedLibrary.Basics.Dispatchers --version 1.0.1
```
Alternatively, you can reference the package in a `.csproj` file:
``` xml
<PackageReference Include="QuVian.SharedLibrary.Basics.Dispatchers" Version="1.0.1" />
```
For local builds, ensure all referenced dependencies are restored properly.
## Usage
### Setting Up Dispatcher
Include the dispatcher in your `IServiceCollection` during application startup:
``` csharp
using Microsoft.Extensions.DependencyInjection;
using QuVian.SharedLibrary.Basics.Dispatchers;

// Register dispatcher services during Startup
services.AddDispatcher(new[] { Assembly.GetExecutingAssembly() });
```
### Sending a Command
Commands should inherit from the `IHandleableCommand` interface to interact with the dispatcher. Example:
``` csharp
public record SampleCommand : IHandleableCommand<SampleCommand, SampleValidator, SampleHandler, SampleResult> { }

public class SampleHandler : IRequestHandler<SampleCommand, SuccessOrFailure<SampleResult>>
{
    public Task<SuccessOrFailure<SampleResult>> HandleAsync(SampleCommand request, CancellationToken cancellationToken)
    {
        // Process the request here and return a result.
        return Task.FromResult<SuccessOrFailure<SampleResult>>(new SampleResult { Success = true });
    }
}
```
Send a command using the `Dispatcher`:
``` csharp
var dispatcher = serviceProvider.GetRequiredService<Dispatcher>();
var result = await dispatcher.SendAsync(new SampleCommand());
```

## IPipelineBehavior
### IPipelineBehavior<TRequest, TResult>
**Purpose:**
The `IPipelineBehavior<TRequest, TResult>` interface defines a mechanism for incorporating cross-cutting concerns, such as logging, validation, or auditing, into the handling of requests. Behaviors act as middleware in the request handling pipeline, allowing developers to customize or extend the process before or after the core handler logic executes.
#### Key Features:
- Easily apply **cross-cutting concerns**.
- Intercept requests **before** they are handled by a handler.
- Customize behavior **after** a request is processed.
- Chain multiple behaviors in sequence as part of a **pipeline**.

#### **Methods**
- **`HandleAsync(TRequest request, CancellationToken cancellationToken, Func<Task<TResult>> next)`**
  Handles the request by applying behavior logic and passing control to the next behavior or handler in the pipeline.

#### **Code Example**
Here’s an example of implementing a logging behavior with `IPipelineBehavior`:
``` csharp
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace QuVian.SharedLibrary.Basics.Dispatchers
{
    /// <summary>
    /// Logs the execution time of handling a request in the pipeline.
    /// </summary>
    /// <typeparam name="TRequest">The type of request being handled.</typeparam>
    /// <typeparam name="TResult">The type of result produced by the handler.</typeparam>
    public class LoggingBehavior<TRequest, TResult> : IPipelineBehavior<TRequest, TResult>
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResult>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResult>> logger)
        {
            _logger = logger;
        }

        public async Task<TResult> HandleAsync(TRequest request, CancellationToken cancellationToken, Func<Task<TResult>> next)
        {
            var requestName = typeof(TRequest).Name;

            _logger.LogInformation("Handling {RequestName}", requestName);
            var startTime = DateTime.UtcNow;

            try
            {
                // Call the next delegate/middleware in the pipeline
                var result = await next();

                var endTime = DateTime.UtcNow;
                _logger.LogInformation("Handled {RequestName} in {Duration}ms", requestName, (endTime - startTime).TotalMilliseconds);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while handling {RequestName}", requestName);
                throw;
            }
        }
    }
}
```
### Explanation of the Example
1. **Purpose of `LoggingBehavior`:**
    - Logs the start and end times of handling a request.
    - Measures and logs the execution time for processing the request.
    - Logs any exceptions that occur during the pipeline execution.

2. **Pipeline Flow:**
    - The `next()` function represents the next behavior or handler in the pipeline.
    - The `LoggingBehavior` wraps around the execution of `next()` to log timings, ensuring it's applied both before and after the handler processes the request.

3. **Usage:**
   To use the `LoggingBehavior` in the request pipeline, register it in the dependency injection container:
``` csharp
   using Microsoft.Extensions.DependencyInjection;

   var services = new ServiceCollection();
   services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
```
This ensures that the `LoggingBehavior` will be invoked automatically for every `TRequest` handled by the dispatcher.
### Help File Template for `IPipelineBehavior`
Use this template to document specific behaviors implemented for your project:

### Behavior: [Name of Behavior]

**Purpose**
Explain what this behavior does (e.g., logging, validation, exception handling).

**Inputs**
- `TRequest`: The type of the request this behavior applies to.
- `TResult`: The result type expected from the behavior/handler pipeline.

**Outputs**
The processed result of type `TResult`, as returned by the handler or subsequent behaviors.

**Code Example**
Provide an example of how this behavior integrates with the dispatcher pipeline.
```csharp
// Example: Logging Behavior
services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
```

**Related Classes/Interfaces**
- `Dispatcher`: Executes request handlers with pipeline integration.
- `IRequestHandler<TRequest, TResult>`: Processes the core logic of handling requests.

By implementing `IPipelineBehavior`s like the `LoggingBehavior` above, you can build powerful, modular pipelines with clear separation of concerns. If you need additional examples for other behaviors (e.g., ValidationBehavior, CachingBehavior), let me know!

## API Documentation
Refer to the complete API documentation available at:
[QuVian Docs - Shared Library Basics Dispatchers](https://quvian.com/docs/sharedlibrary)
## Help File Template
Below is a template to document individual modules, classes, or methods for this library:

### Module/Class/Method Name

**Purpose**
Explain in one or two sentences what this module/class/method is designed to do.

**Inputs**
List and explain any required parameters or input configurations.

**Outputs**
Describe the type of result produced by this module/class/method.

**Examples**
Provide code snippets or command examples for clarity.

```csharp
// Example Usage
var dispatcher = serviceProvider.GetRequiredService<Dispatcher>();
var result = await dispatcher.SendAsync(new MyCommand());
```

**Related Classes**
- `Dispatcher`
- `IRequestHandler<TRequest, TResult>`
- `IHandleableCommand<TRequest, TValidator, THandler, TResult>`

## License
This project is licensed under the terms of the MIT License. See the [LICENSE](./LICENSE) file for details.

## Contributing
We welcome contributions to the **QuVian.SharedLibrary.Basics.Dispatchers** project. To contribute:
1. Create a new feature branch (`git checkout -b feature-name`).
2. Commit your changes (`git commit -m "Add new feature"`).
3. Push to the branch (`git push origin feature-name`).
4. Open a pull request detailing the changes.

## Acknowledgements
Special thanks to the **QuVian SharedLibrary Team** for their effort in building this package.
- **Core Libraries Used**:
    - **Microsoft.Extensions.DependencyInjection**
    - **QuVian.SharedLibrary.Validations**
    - **QuVian.SharedLibrary.SuccessOrFailureBasics**

## Contact
For support or issues with the project, please visit the **[GitHub Issue Tracker](https://dev.azure.com/QuVian/PackageProof/_workitems/edit/1)** or contact us directly at `support@quvian.com`.
