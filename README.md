# GenericApiResponse

**Author**: Jenil Sojitra  
**Company**: Chandra Solution  
**NuGet Package**: [GenericApiResponse](https://www.nuget.org/packages/GenericApiResponse)  
**Version**: 1.2.0

## Overview

`GenericApiResponse` is an industry-standard .NET library designed to standardize API responses in ASP.NET Core applications (both Controllers and Minimal APIs). It solves real-world developer problems by providing a consistent, predictable, and maintainable response structure for success and error scenarios, including pagination, global exception handling, and automated validation.

### 🚀 Key Features

- **Standardized Response Format**: Wraps all API responses in a consistent `ApiResponse<T>` structure with properties for success, data, errors, message, and metadata.
- **Traceability**: Built-in support for `TraceId` in every response to correlate client requests with server logs.
- **Pagination Support**: Advanced `PagedResponse<T>` for handling paginated data with strongly typed metadata.
- **Global Exception Middleware**: Intercepts unhandled exceptions, logs them using `ILogger`, and returns a standardized error response. Features custom exception-to-http-status mapping.
- **Automated Validation**: `[ValidateModelState]` filter automatically catches model validation errors and converts them into consistent API error responses.
- **Minimal API Support**: Dedicated extension methods to return `IResult` in .NET 6/7/8 Minimal APIs.
- **Swagger Excellence**: `GenericApiResponseSchemaFilter` ensures that your OpenAPI documentation shows the actual data types instead of generic wrappers.
- **Fluent Factory Methods**: Easily return `NotFound`, `BadRequest`, `Unauthorized`, and `Forbidden` responses.

---

## 🛠️ Installation

Install the package via NuGet:

```bash
dotnet add package GenericApiResponse --version 1.2.0
```

---

## 🚦 Getting Started

### 1. Register Services and Middleware

In your `Program.cs`:

```csharp
using GenericApiResponse.Middleware;
using GenericApiResponse.Filters;
using GenericApiResponse.Extensions;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Controllers with Global Result Filtering (Optional)
builder.Services.AddControllers(options =>
{
    // Automatically wrap all ObjectResults in ApiResponse<T>
    options.Filters.Add<AutoWrapResultFilter>();

    // Automatically handle validation errors
    options.Filters.Add<ValidateModelStateAttribute>();
});

// 2. Configure Swagger to use the schema filter
builder.Services.AddSwaggerGen(c =>
{
    c.SchemaFilter<GenericApiResponseSchemaFilter>();
});

var app = builder.Build();

// 3. Register Global Exception Handler with Custom Mappings
app.UseApiResponseExceptionHandler(options =>
{
    // Include stack trace only in development
    options.IncludeStackTrace = app.Environment.IsDevelopment();

    // Map specific exceptions to HTTP status codes
    options.Map<UnauthorizedAccessException>(
        HttpStatusCode.Unauthorized,
        ex => "Access is denied.",
        "AUTH_FAILURE"
    );

    options.Map<KeyNotFoundException>(
        HttpStatusCode.NotFound,
        ex => "The requested resource was not found.",
        "NOT_FOUND"
    );
});

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

---

## 📖 Usage Guide

### 1. In Controllers

```csharp
[HttpGet("{id}")]
public ActionResult GetUser(int id)
{
    var user = _service.Find(id);
    if (user == null)
        return ApiResponse<User>.NotFound("User not found").ToActionResult();

    return ApiResponse<User>.Ok(user, "User retrieved successfully").ToActionResult();
}
```

### 2. In Minimal APIs

```csharp
app.MapGet("/products", (int page = 1) =>
{
    var products = _db.Products.Skip((page-1)*10).Take(10).ToList();
    var total = _db.Products.Count();

    return PagedResponse<Product>.Create(products, page, 10, total)
        .ToResult(); // Uses IResult extension
});
```

### 3. Automatic Response Wrapping

With `AutoWrapResultFilter` registered, you can just return the object:

```csharp
[HttpGet]
public List<string> GetValues() => new() { "Value1", "Value2" };
```

**Output:**

```json
{
  "success": true,
  "message": null,
  "data": ["Value1", "Value2"],
  "errors": null,
  "meta": null,
  "code": 200,
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00"
}
```

### 4. Detailed Error Responses

`ApiError` now supports nested errors and metadata:

```csharp
var error = new ApiError("Validation failed", "ERR_VAL", "Email", new Dictionary<string, object?> { ["attempt"] = 1 });
return ApiResponse<object>.Fail(error).ToActionResult();
```

---

## 🏗️ Industry Standards & Best Practices

1. **HTTP Status Code Mapping**:
   | Status | Helper | Use Case |
   |---|---|---|
   | 200 | `Ok` | Success |
   | 204 | `NoContent` | Successful DELETE/Update |
   | 400 | `BadRequest` | Invalid client input |
   | 401 | `Unauthorized` | Missing or invalid auth |
   | 404 | `NotFound` | Resource doesn't exist |

2. **Traceability**: Every response includes a `traceId`. Use this in your frontend apps to report bugs — developers can find the exact logs in the backend using this ID.

3. **Problem Details**: The library integrates with ASP.NET Core `ProblemDetails` and `ValidationProblemDetails` for maximum compatibility with built-in features.

---

## 🛡️ Response Model (JSON Structure)

```json
{
  "success": boolean,
  "message": string?,
  "data": T?,
  "errors": [
    {
      "code": string?,
      "message": string,
      "field": string?,
      "meta": dict?,
      "innerErrors": [ ... ]
    }
  ]?,
  "meta": {
    "page": number,
    "pageSize": number,
    "totalItems": number,
    "totalPages": number
  }?,
  "code": number?,
  "traceId": string?
}
```

---

## 🧪 Testing

Testing controllers is simple because `ApiResponse<T>` is a plain object:

```csharp
[Fact]
public void Get_ReturnsNotFound_WhenUserMissing()
{
    var result = controller.GetUser(999);
    var response = (ApiResponse<User>)((ObjectResult)result.Result).Value;

    Assert.False(response.Success);
    Assert.Equal(404, response.Code);
}
```

---

## 📂 Requirements

- **.NET 6.0 / 7.0 / 8.0+**
- **System.Text.Json** (Default)

## 🤝 Contributing

We welcome contributions! Please open an issue or submit a pull request on [GitHub](https://github.com/JenilSojitra/GenericApiReponse).

## 📧 Contact

**Jenil Sojitra** - [jenilsojitra19@gmail.com](mailto:jenilsojitra19@gmail.com)
