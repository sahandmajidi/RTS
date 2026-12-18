Location data is derived from https://github.com/mtafakori1993/Provinces-and-Cities-of-Iran-Dataset (MIT). The license is included in Management/iran-locations-LICENSE.txt. The dataset contains 31 provinces and 1,119 city records; it may not reflect all recent administrative changes.

The numeric IDs are persisted as enum values. Never renumber or reuse them; keep IranLocations.cs and any database migration in sync when adding locations.

Use Entities.Common.Locations.Province and City as nullable enum properties and validate their relationship with IranLocations.IsValid(province, city).

For Razor forms reference Web.Common, add `@addTagHelper *, Web.Common` to _ViewImports.cshtml, then use `<iran-location province-for="Province" city-for="City"></iran-location>`. The model properties must be the shared nullable enum types. Include server-side relationship validation. The component uses Bootstrap classes and serves its script as a Razor class library static asset; the host must enable static web assets (for example via MapStaticAssets or UseStaticFiles). It supports nested form prefixes and multiple selectors.
