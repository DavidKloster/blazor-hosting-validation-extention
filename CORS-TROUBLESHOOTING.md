# CORS Configuration and Troubleshooting Guide

## Current CORS Setup

### API Server (ErrorProducingResourceServer)
The API is configured to accept requests from the following origins:
- `http://localhost:5000` - Local Blazor WASM development
- `http://localhost:5079` - Local API (for testing)
- `http://wamsmsm` - Docker container name
- `http://wamsmsm:80` - Docker container with explicit port

### CORS Policy Configuration
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorWasm", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5000",
                "http://localhost:5079",
                "http://wamsmsm",
                "http://wamsmsm:80"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
```

### Middleware Order (CRITICAL)
The middleware order in `Program.cs` is crucial:
```csharp
app.UseExceptionHandler();
app.UseCors("AllowBlazorWasm");        // MUST be before UseHttpsRedirection
app.UseHttpsRedirection();              // Conditionally disabled in dev
app.UseAuthorization();
app.MapControllers();
```

## Common CORS Issues and Solutions

### Issue 1: "Redirect is not allowed for a preflight request"
**Error Message:**
```
Response to preflight request doesn't pass access control check: 
Redirect is not allowed for a preflight request.
```

**Cause:** 
`UseHttpsRedirection()` is redirecting HTTP to HTTPS, which breaks CORS preflight (OPTIONS) requests.

**Solution:** ? FIXED
- CORS middleware moved before HTTPS redirection
- HTTPS redirection disabled in development mode
- Use HTTP profile when running locally

**How to Run:**
```bash
# API - use HTTP profile
cd ErrorProducingResourceServer
dotnet run --launch-profile http

# WASM Client
cd WAMSMSM
dotnet run --launch-profile http
```

### Issue 2: Port Mismatch
**Error Message:**
```
Access to fetch at 'http://localhost:5079/api/values' from origin 
'http://localhost:5159' has been blocked by CORS policy
```

**Cause:** 
WASM client running on a port not in the CORS allowed origins list.

**Solution:** ? FIXED
- WASM client updated to run on port 5000 (matches CORS configuration)
- Check `launchSettings.json` in both projects

### Issue 3: Origin Not in Allowed List
**Error Message:**
```
The 'Access-Control-Allow-Origin' header has a value 'http://X' 
that is not equal to the supplied origin.
```

**Cause:** 
The client is running on an origin not included in the CORS policy.

**Solution:**
Add the missing origin to the CORS policy in `Program.cs`:
```csharp
policy.WithOrigins(
    "http://localhost:5000",
    "http://your-new-origin"  // Add here
)
```

### Issue 4: Missing CORS Headers
**Error Message:**
```
No 'Access-Control-Allow-Origin' header is present on the requested resource.
```

**Cause:** 
CORS middleware not properly configured or not applied to the endpoint.

**Solution:**
- Verify `app.UseCors("AllowBlazorWasm")` is called in `Program.cs`
- Ensure the policy name matches: "AllowBlazorWasm"
- Check that controllers are properly attributed (or using global CORS)

## Running the Application

### Option 1: Local Development (Recommended for Development)

**Terminal 1 - Start API:**
```bash
cd ErrorProducingResourceServer
dotnet run --launch-profile http
# API will run on http://localhost:5079
```

**Terminal 2 - Start WASM Client:**
```bash
cd WAMSMSM
dotnet run --launch-profile http
# WASM will run on http://localhost:5000
```

**Browser:**
- Navigate to http://localhost:5000

### Option 2: Docker Compose

```bash
docker-compose up -d --build
```

Access:
- WASM Client: http://localhost:5000
- API: http://localhost:5079

## Verifying CORS Configuration

### Test CORS Preflight Request
Use curl to test a CORS preflight request:

```bash
curl -X OPTIONS http://localhost:5079/api/values \
  -H "Origin: http://localhost:5000" \
  -H "Access-Control-Request-Method: POST" \
  -H "Access-Control-Request-Headers: Content-Type" \
  -v
```

**Expected Response Headers:**
```
Access-Control-Allow-Origin: http://localhost:5000
Access-Control-Allow-Methods: POST, GET, PUT, DELETE, OPTIONS
Access-Control-Allow-Headers: Content-Type
```

### Check Browser Developer Tools

1. Open browser DevTools (F12)
2. Go to Network tab
3. Submit the form
4. Look for the OPTIONS request (preflight)
5. Check Response Headers for:
   - `Access-Control-Allow-Origin`
   - `Access-Control-Allow-Methods`
   - `Access-Control-Allow-Headers`

## Configuration Files

### API Configuration
**File:** `ErrorProducingResourceServer/Properties/launchSettings.json`
```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://localhost:5079"
    }
  }
}
```

### WASM Client Configuration
**File:** `WAMSMSM/Properties/launchSettings.json`
```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://localhost:5000"
    }
  }
}
```

**File:** `WAMSMSM/wwwroot/appsettings.Development.json`
```json
{
  "ApiBaseAddress": "http://localhost:5079"
}
```

## Production Considerations

### For Production Deployment:

1. **Use Specific Origins** (not wildcards):
```csharp
policy.WithOrigins("https://yourdomain.com")
```

2. **Enable HTTPS Redirection**:
```csharp
app.UseHttpsRedirection();
```

3. **Update CORS Origins** to match production URLs:
```csharp
policy.WithOrigins(
    "https://yourdomain.com",
    "https://www.yourdomain.com"
)
```

4. **Consider Environment Variables**:
```csharp
var allowedOrigins = builder.Configuration
    .GetSection("CorsOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

policy.WithOrigins(allowedOrigins)
```

**appsettings.Production.json:**
```json
{
  "CorsOrigins": [
    "https://yourdomain.com"
  ]
}
```

## Quick Checklist

When you encounter CORS errors:

- [ ] Is the API running? (http://localhost:5079)
- [ ] Is the WASM client on the correct port? (http://localhost:5000)
- [ ] Is `UseCors()` called BEFORE `UseHttpsRedirection()`?
- [ ] Are you using the HTTP launch profile (not HTTPS)?
- [ ] Is the origin in the allowed origins list?
- [ ] Can you see the OPTIONS preflight request in Network tab?
- [ ] Do the OPTIONS response headers include `Access-Control-Allow-Origin`?

## Additional Resources

- [CORS in ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/security/cors)
- [MDN Web Docs - CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/CORS)
- [CORS Preflight Requests](https://developer.mozilla.org/en-US/docs/Glossary/Preflight_request)
