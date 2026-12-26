# SqlCommandBuilder

`SqlCommandBuilder` is a .NET class that automatically generates `INSERT`, `UPDATE` and `DELETE` commands for a `SqlDataAdapter`, based on your `SelectCommand`.

## Requirements

- SQL Server
- The `Microsoft.Data.SqlClient` package

```bash
dotnet add package Microsoft.Data.SqlClient
```

- `SelectCommand` must read from **one table** only.
- The result must include a **primary key** or **unique** column.

## Key members

| Member | Purpose |
|---|---|
| `ConflictOption` | How changes made by other users are detected |
| `SetAllValues` | Whether `UPDATE` writes all columns or only changed ones |
| `QuotePrefix` / `QuoteSuffix` | Identifier quoting characters, such as `[` and `]` |
| `RefreshSchema()` | Re-reads the schema after you change `SelectCommand` |
| `DeriveParameters(cmd)` | Loads a stored procedure's parameters |

## Concurrency

If a row was changed or deleted after you read it, `Update` throws `DBConcurrencyException`.

```csharp
builder.ConflictOption = ConflictOption.CompareAllSearchableValues; // default


The other options are `CompareRowVersion` (requires a `rowversion` column) and `OverwriteChanges` (overwrites other users' changes).

## Limitations

- No support for `JOIN`s or data from multiple tables.
- New identity values are not returned to the row automatically.
- It runs an extra query to read the schema.
- For complex logic or high performance, write your own commands or use stored procedures.

## Security

- Do not hard-code passwords.
- Never concatenate user input into SQL text; use parameters.