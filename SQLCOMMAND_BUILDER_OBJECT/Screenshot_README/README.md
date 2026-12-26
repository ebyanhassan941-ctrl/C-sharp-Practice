# SqlCommandBuilder – Student Management

This C# Windows Forms project shows how to read, insert and delete student records in SQL Server.

## 1. The table

![Table](screenshotOnly/Table%20(1).png)

The student data table. The code reads from `ardayda`.

## 2. Creating the SqlCommandBuilder

![Creating](screenshotOnly/creatingSqlCommandBulider.png)

- `SqlDataAdapter da` connects the database and the application, using `SELECT * FROM ardayda`.
- `DataSet ds` holds the data in memory.
- `SqlCommandBuilder builder` automatically generates the `INSERT`, `UPDATE` and `DELETE` commands for `da`.

## 3. Inserting a record

![Insert](screenshotOnly/insert.png)

1. If the table is not yet in `ds`, `da.Fill` loads it.
2. `dt.NewRow()` creates a new row.
3. The TextBox values are assigned to the row's columns.
4. `dt.Rows.Add(row)` adds the row to the DataTable.
5. `da.Update(ds, "ardayda")` saves it to the database.
6. A success message appears and the data is reloaded.

## 4. Reading data

![Reading](screenshotOnly/reading.png)

- `ds.Tables.Clear()` removes the old data.
- `da.Fill(ds, "ardayda")` loads the latest data.
- `DataSource` displays the data in the DataGridView.

## 5. Deleting a record

![Deleting](screenshotOnly/deleting.png)

This part **does not use** `SqlCommandBuilder`; it uses a manually written `SqlCommand`.

- `con.Open()` opens the connection.
- `CommandText` holds the `DELETE` statement with a `WHERE` clause.
- `Parameters.AddWithValue` passes the ID safely, which prevents SQL injection.
- `ExecuteNonQuery()` runs the command.
- `con.Close()` closes the connection.

## Tips

- In Windows Forms, the user does not see `Console.WriteLine`; use `MessageBox.Show`.
- After deleting, reload the data so the DataGridView is up to date.