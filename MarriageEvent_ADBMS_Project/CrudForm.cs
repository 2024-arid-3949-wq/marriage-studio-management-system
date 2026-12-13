using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace MarriageEvent_ADBMS_Project;

/// <summary>Shared database behavior used by the individually designer-built CRUD forms.</summary>
internal static class CrudForm
{
    internal static void Attach(Form form, string table,
        (string Name, string Type, bool Required)[] fields, TextBox[] textBoxes,
        DataGridView grid, Button add, Button update, Button delete, Button clear, Button back)
    {
        var inputs = fields.Select((f, i) => (f.Name, Box: textBoxes[i]))
            .ToDictionary(x => x.Name, x => x.Box, StringComparer.OrdinalIgnoreCase);

        grid.DataSource = null;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        grid.SelectionChanged += (_, _) =>
        {
            if (grid.CurrentRow?.DataBoundItem is not DataRowView row) return;
            foreach (var f in fields)
                inputs[f.Name].Text = row[f.Name] == DBNull.Value ? "" : Convert.ToString(row[f.Name], CultureInfo.CurrentCulture) ?? "";
        };

        void Reload()
        {
            try
            {
                using var c = Db.Open();
                using var da = new SqlDataAdapter($"SELECT * FROM dbo.[{table}] ORDER BY [{fields[0].Name}]", c);
                var dt = new DataTable(); da.Fill(dt); grid.DataSource = dt; grid.ClearSelection(); grid.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load {table} records. Check the database connection and table.\n\n{ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void ClearInputs()
        {
            foreach (var box in textBoxes) box.Clear();
            grid.ClearSelection(); grid.CurrentCell = null;
            if (textBoxes.Length > 0) textBoxes[0].Focus();
        }
        bool ReadValues(out Dictionary<string, object> values)
        {
            values = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (var f in fields)
            {
                string raw = inputs[f.Name].Text.Trim();
                if (raw.Length == 0)
                {
                    if (f.Required)
                    {
                        MessageBox.Show($"{f.Name} is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        inputs[f.Name].Focus(); return false;
                    }
                    values[f.Name] = DBNull.Value; continue;
                }
                try
                {
                    object parsed = f.Type switch
                    {
                        "int" => int.Parse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture),
                        "decimal" => decimal.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture),
                        "date" => DateTime.Parse(raw, CultureInfo.CurrentCulture).Date,
                        "time" => TimeSpan.Parse(raw, CultureInfo.CurrentCulture),
                        _ => raw
                    };
                    if (f.Type == "int" && (int)parsed < 0) throw new FormatException();
                    if (f.Type == "decimal" && (decimal)parsed < 0) throw new FormatException();
                    values[f.Name] = parsed;
                }
                catch
                {
                    MessageBox.Show($"Enter a valid {f.Type} value for {f.Name}. Use yyyy-MM-dd for dates and HH:mm for time.", "Invalid data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    inputs[f.Name].Focus(); return false;
                }
            }
            return true;
        }
        void BindParameters(SqlCommand command, Dictionary<string, object> values, bool includeKey)
        {
            foreach (var f in fields)
                if (includeKey || f.Name != fields[0].Name)
                    command.Parameters.AddWithValue("@" + f.Name, values[f.Name]);
        }

        add.Click += (_, _) =>
        {
            if (!ReadValues(out var values)) return;
            try
            {
                string cols = string.Join(",", fields.Select(f => $"[{f.Name}]"));
                string pars = string.Join(",", fields.Select(f => "@" + f.Name));
                using var c = Db.Open(); using var cmd = new SqlCommand($"INSERT INTO dbo.[{table}] ({cols}) VALUES ({pars})", c);
                BindParameters(cmd, values, true); cmd.ExecuteNonQuery(); Reload(); ClearInputs();
                MessageBox.Show("Record added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { MessageBox.Show("Record was not added. Check duplicate IDs and related records.\n\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };
        update.Click += (_, _) =>
        {
            if (grid.CurrentRow == null) { MessageBox.Show("Select a record from the table first.", "No record selected", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!ReadValues(out var values)) return;
            try
            {
                string set = string.Join(",", fields.Skip(1).Select(f => $"[{f.Name}]=@{f.Name}"));
                using var c = Db.Open(); using var cmd = new SqlCommand($"UPDATE dbo.[{table}] SET {set} WHERE [{fields[0].Name}]=@key", c);
                BindParameters(cmd, values, false); cmd.Parameters.AddWithValue("@key", grid.CurrentRow.Cells[fields[0].Name].Value);
                int count = cmd.ExecuteNonQuery(); Reload();
                MessageBox.Show(count > 0 ? "Record updated successfully." : "No matching record was updated.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { MessageBox.Show("Record was not updated. Check the values and related records.\n\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };
        delete.Click += (_, _) =>
        {
            if (grid.CurrentRow == null) { MessageBox.Show("Select a record from the table first.", "No record selected", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show("Are you sure you want to delete the selected record?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var c = Db.Open(); using var cmd = new SqlCommand($"DELETE FROM dbo.[{table}] WHERE [{fields[0].Name}]=@id", c);
                cmd.Parameters.AddWithValue("@id", grid.CurrentRow.Cells[fields[0].Name].Value);
                int count = cmd.ExecuteNonQuery(); Reload(); ClearInputs();
                MessageBox.Show(count > 0 ? "Record deleted successfully." : "No record was deleted.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { MessageBox.Show("Cannot delete this record because it may be referenced by another record.\n\n" + ex.Message, "Delete failed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        };
        clear.Click += (_, _) => ClearInputs();
        back.Click += (_, _) => form.Close();
        form.Load += (_, _) => Reload();
    }
}
