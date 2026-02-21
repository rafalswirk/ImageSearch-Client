# Photo Search Service Implementations

The Photo Search Service has been abstracted into an `IPhotoSearchService` interface with three different HTTP client implementations. You can easily switch between them based on your needs.

## Available Implementations

### 1. **PhotoSearchServiceHttpClient** ⭐ (Recommended)
**Status:** Default implementation

**Pros:**
- ✅ Built into .NET - no external dependencies
- ✅ Most reliable and stable
- ✅ Excellent performance
- ✅ Full control over HTTP configuration
- ✅ Best for production use

**Cons:**
- More verbose code
- Manual URL building
- Manual JSON serialization

**When to use:**
- Production applications
- When you want minimal dependencies
- When you need maximum reliability

---

### 2. **PhotoSearchServiceFlurl**
**Status:** Available (requires Flurl.Http package)

**Pros:**
- ✅ Fluent, readable syntax
- ✅ Automatic JSON serialization
- ✅ Easy URL building
- ✅ Built-in error handling

**Cons:**
- External dependency
- Can have issues with some MAUI platforms
- Less commonly used in enterprise

**When to use:**
- Rapid development
- When code readability is priority
- Simple REST API scenarios

---

### 3. **PhotoSearchServiceRestSharp**
**Status:** Available (requires RestSharp package)

**Pros:**
- ✅ Popular library with large community
- ✅ Good documentation
- ✅ Simple multipart upload handling
- ✅ Built-in retry mechanisms (configurable)

**Cons:**
- External dependency
- Can be overkill for simple scenarios
- More abstraction layers

**When to use:**
- When you need advanced features (auth, retries, etc.)
- Enterprise applications
- Complex API scenarios

---

## How to Switch Implementations

### Option 1: Change in MauiProgram.cs (Recommended)

Open `MauiProgram.cs` and uncomment your preferred implementation:

```csharp
// Choose ONE of these:

// HttpClient (default - most reliable)
builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceHttpClient>();

// Flurl (cleanest code)
// builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceFlurl>();

// RestSharp (most features)
// builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceRestSharp>();
```

### Option 2: Runtime Configuration

You could add a settings page to let users choose:

```csharp
public enum HttpClientType
{
    HttpClient,
    Flurl,
    RestSharp
}

// In MauiProgram.cs
var clientType = Preferences.Default.Get("HttpClientType", HttpClientType.HttpClient);

switch (clientType)
{
    case HttpClientType.HttpClient:
        builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceHttpClient>();
        break;
    case HttpClientType.Flurl:
        builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceFlurl>();
        break;
    case HttpClientType.RestSharp:
        builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceRestSharp>();
        break;
}
```

---

## All Implementations Support

✅ Health check endpoint  
✅ Image search with multipart upload  
✅ Search info retrieval  
✅ EXIF data retrieval  
✅ Visualization image download  
✅ Snake_case JSON serialization  
✅ 10-minute timeout  
✅ Proper error handling  

---

## Testing Different Implementations

If you're experiencing issues with one implementation, try switching to another:

### Flurl Issues?
```csharp
// Switch to HttpClient
builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceHttpClient>();
```

### Need Better Error Messages?
```csharp
// RestSharp provides detailed error info
builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceRestSharp>();
```

### Production Deployment?
```csharp
// Stick with HttpClient
builder.Services.AddSingleton<IPhotoSearchService, PhotoSearchServiceHttpClient>();
```

---

## Performance Comparison

| Implementation | Speed | Memory | Reliability |
|---------------|-------|--------|-------------|
| HttpClient    | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |
| Flurl         | ⭐⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐⭐⭐ |
| RestSharp     | ⭐⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |

---

## Recommendation

**For this project:** Use `PhotoSearchServiceHttpClient` (already configured as default)

It provides:
- Zero external HTTP dependencies
- Maximum compatibility across all MAUI platforms
- Best performance
- Easiest to debug and troubleshoot
