# Custom Server-Side Validation Implementation

## Overview

This implementation provides server-side validation for Blazor WebAssembly forms using RFC 7807 Problem Details standard. The validation errors are sent from the ASP.NET Core API and consumed by the Blazor client-side EditForm.

## ?? Important: CORS Configuration

This setup requires proper CORS configuration. **Always run both projects using the HTTP profile** to avoid CORS preflight redirect issues:

```bash
# Terminal 1 - Start API with HTTP profile
cd ErrorProducingResourceServer
dotnet run --launch-profile http

# Terminal 2 - Start WASM Client with HTTP profile
cd WAMSMSM
dotnet run --launch-profile http
```

**Access the app at:** http://localhost:5000

See [CORS-TROUBLESHOOTING.md](../CORS-TROUBLESHOOTING.md) for detailed CORS configuration and troubleshooting.

## Components

### 1. **Server-Side Components**

#### ErrorProducingResourceServer (API)
- **ValuesController**: API endpoint that validates `ValueModel` using FluentValidation
- **ValueValidator**: FluentValidation rules for `ValueModel`
- **ExceptionHandlingMiddleware**: Catches validation exceptions and converts them to RFC 7807 Problem Details
- **ProblemDetailBuilder**: Builds RFC 7807 compliant error responses with structured validation errors

#### Validation Rules (Server)
- **Name**: Required, max 100 characters
- **Age**: Must be greater than 0 and less than 150
- **Balance**: Must be non-negative (>= 0)

### 2. **Client-Side Components**

#### WAMSMSM (Blazor WebAssembly)

**Models**
- `ProblemDetails.cs`: Model to deserialize RFC 7807 Problem Details from API responses

**Services**
- `ValueModelService.cs`: Service to submit form data to the API and handle validation responses

**Components**
- `ServerValidation.razor`: Component that integrates server-side validation errors with Blazor's `EditContext`
- `FormGroupInput.razor`: Reusable form input component with validation message support

**Pages**
- `Home.razor`: Main form page that demonstrates server-side validation integration

## How It Works

### 1. Form Submission Flow

```
User fills form ? Clicks Submit ? Client sends data to API
                                            ?
                        API validates using FluentValidation
                                            ?
                        If invalid: Returns RFC 7807 Problem Details (400)
                        If valid: Returns success (200)
                                            ?
                        Client receives response
                                            ?
        If validation errors: Display in form using ServerValidation component
        If success: Show success message
```

### 2. Server Response Format

When validation fails, the server returns:

```json
{
  "type": "https://localhost:5079/problem-types/validation-error",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "See the errors property for details.",
  "instance": "/api/values",
  "errors": {
    "/name": ["Name is required."],
    "/age": ["Age must be positive."],
    "/balance": ["Balance must be non-negative."]
  }
}
```

### 3. Client Integration

The `ServerValidation` component:
1. Hooks into the `EditContext` from the `EditForm`
2. Maintains a `ValidationMessageStore` for displaying errors
3. Provides public methods to display/clear errors
4. Converts JSON Pointer format (`/name`) to property names (`Name`)

## Usage

### Basic Form Setup

```razor
@page "/"
@using WAMSMSM.Components
@using WAMSMSM.Services
@inject ValueModelService ValueModelService

<EditForm Model="@ValueModel" OnValidSubmit="HandleValidSubmit">
    <ServerValidation @ref="serverValidation" />
    
    <FormGroupInput For="() => ValueModel.Name" Label="Name"/>
    
    <button type="submit">Submit</button>
    <ValidationSummary />
</EditForm>

@code {
    private ServerValidation? serverValidation;
    private ValueModel ValueModel = new();

    private async Task HandleValidSubmit()
    {
        serverValidation?.ClearErrors();
        
        var (success, problemDetails) = await ValueModelService.SubmitValueModelAsync(ValueModel);
        
        if (!success)
        {
            serverValidation?.DisplayErrors(problemDetails);
        }
    }
}
```

## Configuration

### API Base Address

Configure the API endpoint in `wwwroot/appsettings.json`:

```json
{
  "ApiBaseAddress": "http://localhost:5079"
}
```

For different environments, create `appsettings.Development.json` or `appsettings.Production.json`.

## Running the Application

### Local Development (Recommended)

**Important:** Use the HTTP profiles to avoid CORS issues.

1. **Start the API Server**:
   ```bash
   cd ErrorProducingResourceServer
   dotnet run --launch-profile http
   ```
   API will be available at `http://localhost:5079`

2. **Start the Blazor Client**:
   ```bash
   cd WAMSMSM
   dotnet run --launch-profile http
   ```
   Client will be available at `http://localhost:5000`

3. **Test Validation**:
   - Leave Name empty ? "Name is required."
   - Set Age to 0 or negative ? "Age must be positive."
   - Set Balance to negative ? "Balance must be non-negative."

### Docker Deployment

```bash
docker-compose up -d --build
```

Access:
- Blazor WASM Client: http://localhost:5000
- API Server: http://localhost:5079

## Key Features

? **RFC 7807 Standard**: Server errors follow the RFC 7807 Problem Details specification
? **Structured Errors**: Validation errors are field-specific and displayed next to inputs
? **Client-Side Integration**: Seamless integration with Blazor's validation system
? **Reusable Components**: `ServerValidation` can be used in any `EditForm`
? **Typed Service**: `ValueModelService` provides type-safe API communication
? **Clear/Reset Support**: Easy to clear validation errors when needed
? **CORS Configured**: Proper CORS setup for cross-origin requests

## Extending the Implementation

### Adding New Validation Rules

1. Update `ValueValidator.cs` in the API project
2. The client will automatically display new validation errors

### Using with Different Models

1. Create a new service similar to `ValueModelService`
2. Add `ServerValidation` component to your form
3. Call `DisplayErrors()` with the Problem Details response

### Custom Error Display

Override CSS classes in `app.css`:

```css
.validation-message {
    color: red;
    font-size: 0.875rem;
}
```

## Troubleshooting

### CORS Errors

If you see CORS errors like:
```
Access to fetch at 'http://localhost:5079/api/values' from origin 
'http://localhost:5000' has been blocked by CORS policy
```

**Solution:** 
1. Make sure both projects are running with the **HTTP profile** (not HTTPS)
2. Check that the WASM client is on port 5000
3. See [CORS-TROUBLESHOOTING.md](../CORS-TROUBLESHOOTING.md) for detailed help

### Validation Not Showing

- Check that `ServerValidation` has `@ref` and methods are being called
- Verify the API is returning the correct Problem Details format
- Check browser Network tab for the API response

### Wrong Property Names

- Verify JSON Pointer format conversion matches your model properties
- Check that property names are correctly cased (e.g., "Name" not "name")
