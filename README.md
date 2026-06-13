# Unit Conversion API

ASP.NET Core Web API for converting values between different measurement units.

## Supported Categories

### Length
- meter
- kilometer
- feet
- inch

### Weight
- kilogram
- gram
- pound

### Temperature
- celsius
- fahrenheit
- kelvin

## Running Locally

### Prerequisites

- .NET 8 SDK

### Run

```bash
git clone <repo-url>

cd UnitConversionApi

dotnet restore

dotnet run --project src/UnitConversionApi
```

Swagger UI:

https://localhost:5001/swagger

## Example Request

POST /api/conversion

{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "feet"
}

## Design Decisions

- Strategy pattern used through IUnitConverter.
- Dependency Injection for converter registration.
- Easily extensible for future categories.
- Unit tests added for core conversion logic.
- Uses base-unit conversion approach for length and weight.
- Temperature handled separately because conversion is not linear.

## Future Improvements

- Persist units in database.
- Add caching.
- Add API versioning.
- Add FluentValidation.
- Add Global Exception Middleware.
- Add Docker support.
- Add CI/CD pipeline.
