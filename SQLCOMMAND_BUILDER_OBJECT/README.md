# SqlCommandBuilder

`SqlCommandBuilder` waa class .NET ah oo si toos ah u sameeya amarrada `INSERT`, `UPDATE` iyo `DELETE` ee `SqlDataAdapter`, isagoo ka duulaya `SelectCommand`-kaaga.

## Shuruudaha

- SQL Server
- Xirmada `Microsoft.Data.SqlClient`

```bash
dotnet add package Microsoft.Data.SqlClient
```

- `SelectCommand` waa inuu ka akhriyaa **hal table** oo keliya.
- Natiijadu waa inay ku jirtaa **primary key** ama column **unique** ah.

## Tusaale

```csharp
using System.Data;
using Microsoft.Data.SqlClient;

var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");

using var connection = new SqlConnection(connectionString);
using var adapter = new SqlDataAdapter(
    "SELECT Id, Name, Email FROM dbo.Students", connection);
using var builder = new SqlCommandBuilder(adapter);

var table = new DataTable();
adapter.Fill(table);

// Ku dar saf cusub (Id waa identity)
var row = table.NewRow();
row["Name"] = "Aamina";
row["Email"] = "aamina@example.com";
table.Rows.Add(row);

// Wax ka beddel safka koowaad
if (table.Rows.Count > 1)
    table.Rows[0]["Name"] = "Cali";

// U dir isbeddellada database-ka
int affected = adapter.Update(table);
Console.WriteLine($"{affected} saf ayaa la cusboonaysiiyay.");
```

Si aad saf u tirtirto, isticmaal `table.Rows[0].Delete();` kadibna `adapter.Update(table);`.

## Arag amarrada la sameeyay

```csharp
Console.WriteLine(builder.GetInsertCommand().CommandText);
Console.WriteLine(builder.GetUpdateCommand().CommandText);
Console.WriteLine(builder.GetDeleteCommand().CommandText);
```

## Xubnaha muhiimka ah

| Xubin | Shaqada |
|---|---|
| `ConflictOption` | Sida loo ogaado in qof kale beddelay safka |
| `SetAllValues` | In `UPDATE` uu qoro dhammaan columns-ka ama kuwa isbeddelay |
| `QuotePrefix` / `QuoteSuffix` | Calaamadaha magacyada, sida `[` iyo `]` |
| `RefreshSchema()` | Dib u akhri schema-ga markaad beddesho `SelectCommand` |
| `DeriveParameters(cmd)` | Soo saar parameters-ka stored procedure |

## Isku dhaca xogta (concurrency)

Haddii safka la beddelay ama la tirtiray kadib markaad akhriday, `Update` wuxuu tuuraa `DBConcurrencyException`.

```csharp
builder.ConflictOption = ConflictOption.CompareAllSearchableValues; // default

try
{
    adapter.Update(table);
}
catch (DBConcurrencyException)
{
    Console.WriteLine("Xogta qof kale ayaa beddelay. Dib u soo akhri.");
}
```

Ikhtiyaarada kale waa `CompareRowVersion` (wuxuu u baahan yahay column `rowversion`) iyo `OverwriteChanges` (wuxuu dul qoraa isbeddelka dadka kale).

## Xaddidaadaha

- Ma taageero `JOIN` ama xog ka timid tables badan.
- Si toos ah dib uguma soo celiyo qiimaha identity ee safka cusub.
- Waxay samaysaa query dheeraad ah oo lagu akhriyo schema-ga.
- Haddii aad u baahan tahay logic adag ama waxqabad sare, qor amarradaada ama isticmaal stored procedures.

## Amniga

- Ha ku qorin password-ka koodhka dhexdiisa.
- Ha ku darin input-ka isticmaalaha qoraalka SQL; isticmaal parameters.