# SqlCommand - Insert

`SqlCommand` is used to send an SQL command to the database.


![sql command](screenshotOnly/insert_into_database.png)

![sql command user inter data](screenshotOnly/user_intering.png)

## Explanation
- `query`: the SQL statement that inserts the data.
- `SqlConnection`: connects to the database.
- `SqlCommand`: holds the query and the connection.
- `Parameters.AddWithValue`: passes the user's input safely, which prevents SQL injection.
- `Open`: opens the connection.
- `ExecuteNonQuery`: runs the command and returns the number of rows inserted.
- `using`: closes the connection automatically.