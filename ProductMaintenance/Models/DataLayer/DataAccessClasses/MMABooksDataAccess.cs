using Microsoft.Data.SqlClient;
using System.Configuration;

namespace ProductMaintenance.Models.DataLayer;

public class MMABooksDataAccess
{
    // connection string property that reads from App.config
    private string ConnectionString
    {
        get
        {
            var cs = ConfigurationManager.ConnectionStrings["MMABooks"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                throw new InvalidOperationException("Connection string 'MMABooks' not found in App.config.");
            return cs.ConnectionString;
        }
    }

    public Product? FindProduct(string productCode)
    {
        try
        {
            Product? product = null; // default return value

            using (var conn = new SqlConnection(ConnectionString))
            {
                const string sql = @"
SELECT ProductCode, Description, UnitPrice, OnHandQuantity, Rowversion
FROM Products
WHERE ProductCode = @ProductCode";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductCode", productCode ?? string.Empty);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            product = new Product
                            {
                                ProductCode = reader["ProductCode"] as string ?? string.Empty,
                                Description = reader["Description"] as string ?? string.Empty,
                                UnitPrice = reader.IsDBNull(reader.GetOrdinal("UnitPrice"))
                                    ? 0m
                                    : reader.GetDecimal(reader.GetOrdinal("UnitPrice")),
                                OnHandQuantity = reader.IsDBNull(reader.GetOrdinal("OnHandQuantity"))
                                    ? 0
                                    : reader.GetInt32(reader.GetOrdinal("OnHandQuantity")),
                                Rowversion = reader["Rowversion"] as byte[] ?? Array.Empty<byte>()
                            };
                        }
                    }
                }
            }

            return product;
        }
        catch(SqlException ex)
        {
            throw CreateDataAccessException(ex);
        }
    }

    public void AddProduct(Product product)
    {
        try
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            const string sql = @"
INSERT INTO Products (ProductCode, Description, UnitPrice, OnHandQuantity)
VALUES (@ProductCode, @Description, @UnitPrice, @OnHandQuantity)";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ProductCode", product.ProductCode ?? string.Empty);
                cmd.Parameters.AddWithValue("@Description", product.Description ?? string.Empty);
                cmd.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                cmd.Parameters.AddWithValue("@OnHandQuantity", product.OnHandQuantity);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException(ex);
        }
    }

    public void UpdateProduct(Product product)
    {
        try
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            const string sql = @"
UPDATE Products
SET Description = @Description,
    UnitPrice = @UnitPrice,
    OnHandQuantity = @OnHandQuantity
WHERE ProductCode = @ProductCode
  AND Rowversion = @Rowversion";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Description", product.Description ?? string.Empty);
                cmd.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                cmd.Parameters.AddWithValue("@OnHandQuantity", product.OnHandQuantity);
                cmd.Parameters.AddWithValue("@ProductCode", product.ProductCode ?? string.Empty);

                // rowversion is a byte[]; specify type for clarity
                var rowverParam = cmd.Parameters.Add("@Rowversion", System.Data.SqlDbType.Timestamp);
                rowverParam.Value = product.Rowversion ?? Array.Empty<byte>();

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    // determine whether the row was deleted or just changed by another user
                    const string existsSql = "SELECT COUNT(1) FROM Products WHERE ProductCode = @ProductCode";
                    using (var existsCmd = new SqlCommand(existsSql, conn))
                    {
                        existsCmd.Parameters.AddWithValue("@ProductCode", product.ProductCode ?? string.Empty);
                        int count = Convert.ToInt32(existsCmd.ExecuteScalar() ?? 0);
                        if (count == 0)
                            throw CreateConcurrencyException("deleted");
                        else
                            throw CreateConcurrencyException("updated");
                    }
                }

                // reload latest values (including new rowversion) into the passed-in product
                var reloaded = FindProduct(product.ProductCode);
                if (reloaded != null)
                {
                    product.Description = reloaded.Description;
                    product.UnitPrice = reloaded.UnitPrice;
                    product.OnHandQuantity = reloaded.OnHandQuantity;
                    product.Rowversion = reloaded.Rowversion;
                }
            }
        }
        catch (SqlException ex) 
        { 
            throw CreateDataAccessException(ex);
        }
    }

    public void RemoveProduct(Product product)
    {
        try
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            const string sql = @"
DELETE FROM Products
WHERE ProductCode = @ProductCode
  AND Rowversion = @Rowversion";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ProductCode", product.ProductCode ?? string.Empty);

                var rowverParam = cmd.Parameters.Add("@Rowversion", System.Data.SqlDbType.Timestamp);
                rowverParam.Value = product.Rowversion ?? Array.Empty<byte>();

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    // check whether the row still exists
                    const string existsSql = "SELECT COUNT(1) FROM Products WHERE ProductCode = @ProductCode";
                    using (var existsCmd = new SqlCommand(existsSql, conn))
                    {
                        existsCmd.Parameters.AddWithValue("@ProductCode", product.ProductCode ?? string.Empty);
                        int count = Convert.ToInt32(existsCmd.ExecuteScalar() ?? 0);

                        if (count == 0)
                        {
                            // row was already deleted by another user
                            throw CreateConcurrencyException("deleted");
                        }
                        else
                        {
                            // row exists but rowversion mismatch => reload current DB values into product
                            var reloaded = FindProduct(product.ProductCode);
                            if (reloaded != null)
                            {
                                product.Description = reloaded.Description;
                                product.UnitPrice = reloaded.UnitPrice;
                                product.OnHandQuantity = reloaded.OnHandQuantity;
                                product.Rowversion = reloaded.Rowversion;
                            }

                            throw CreateConcurrencyException("updated");
                        }
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException(ex);
        }
    }

    // Simulate an external concurrent update by setting OnHandQuantity = -1 for the given product code
    public void SImulateConcurrentUpdate(string productCode)
    {
        try
        {
            if (string.IsNullOrEmpty(productCode))
                throw new ArgumentNullException(nameof(productCode));

            const string sql = @"
UPDATE Products
SET OnHandQuantity = -1
WHERE ProductCode = @ProductCode";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ProductCode", productCode);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException(ex);
        }
    }

    private DataAccessException CreateConcurrencyException(string status)
    {
        string msg = "";
        if (status.ToLower() == "deleted")
            msg = "Another user has deleted that record.";
        else
            msg = "Another user has updated that record.\n" +
            "The current database values will be displayed.";

        return new DataAccessException(msg, "Concurrency Error");
    }

    private DataAccessException CreateDataAccessException(SqlException ex)
    {
        string msg = "";
        foreach (SqlError error in ex.Errors)
        {
            msg += $"ERROR CODE {error.Number}: {error.Message}\n";
        }

        return new DataAccessException(msg, "Database Error");
    }

}
