using Microsoft.Data.SqlClient;
using VendorApi.DTOs;
using VendorApi.Exceptions;

namespace VendorApi.Repositories;

public class VendorRepository : IVendorRepository
{
    private readonly string _connectionString;

    public VendorRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
                            ?? throw new InvalidOperationException("Missing connection string.");
    }

    public async Task<List<VendorResponse>> GetVendorsAsync(string? name)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var query = @"SELECT v.Code, v.Name AS VendorName, 
                  p.Id AS ProductId, p.Name AS ProductName, p.Description, p.StickerPrice,
                  pt.Id AS TypeId, pt.Name AS TypeName,
                  m.Id AS MakerId, m.Name AS MakerName,
                  vp.Amount, vp.PricePerUnit
                  FROM Vendors v
                  LEFT JOIN VendorProducts vp ON v.Code = vp.VendorCode
                  LEFT JOIN Products p ON vp.ProductId = p.Id
                  LEFT JOIN ProductTypes pt ON p.ProductTypeId = pt.Id
                  LEFT JOIN Makers m ON p.MakerId = m.Id
                  WHERE 1=1";

        if (name != null)
            query += " AND v.Name LIKE @name";

        query += " ORDER BY v.Code";

        var vendors = new Dictionary<string, VendorResponse>();

        await using (var cmd = new SqlCommand(query, connection))
        {
            if (name != null)
                cmd.Parameters.AddWithValue("@name", $"%{name}%");

            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var code = reader.GetString(0);

                if (!vendors.TryGetValue(code, out var vendor))
                {
                    vendor = new VendorResponse
                    {
                        Code = code,
                        Name = reader.GetString(1),
                        Products = new List<VendorProductResponse>()
                    };
                    vendors.Add(code, vendor);
                }

                if (!reader.IsDBNull(2))
                {
                    vendor.Products.Add(new VendorProductResponse
                    {
                        Id = reader.GetInt32(2),
                        Name = reader.GetString(3),
                        Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                        StickerPrice = reader.GetDecimal(5),
                        ProductType = new ProductTypeResponse
                        {
                            Id = reader.GetInt32(6),
                            Name = reader.GetString(7)
                        },
                        Maker = new MakerResponse
                        {
                            Id = reader.GetInt32(8),
                            Name = reader.GetString(9)
                        },
                        VendorOffer = new VendorOfferResponse
                        {
                            Amount = reader.GetInt32(10),
                            PricePerUnit = reader.GetDecimal(11)
                        }
                    });
                }
            }
        }

        return vendors.Values.ToList();
    }

    public async Task AddVendorAsync(AddVendorRequest request)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

        try
        {
            await using (var checkCmd = new SqlCommand(
                             "SELECT 1 FROM Vendors WHERE Code = @code;", connection, transaction))
            {
                checkCmd.Parameters.AddWithValue("@code", request.Code);
                var exists = await checkCmd.ExecuteScalarAsync();
                if (exists is not null)
                    throw new Exception("Vendor already exists.");
            }

            await using (var insertCmd = new SqlCommand(
                             "INSERT INTO Vendors (Code, Name) VALUES (@code, @name);", connection, transaction))
            {
                insertCmd.Parameters.AddWithValue("@code", request.Code);
                insertCmd.Parameters.AddWithValue("@name", request.Name);
                await insertCmd.ExecuteNonQueryAsync();
            }

            if (request.Products != null)
            {
                foreach (var product in request.Products)
                {
                    await using (var productCheck = new SqlCommand(
                                     "SELECT 1 FROM Products WHERE Id = @id;", connection, transaction))
                    {
                        productCheck.Parameters.AddWithValue("@id", product.Id);
                        var exists = await productCheck.ExecuteScalarAsync();
                        if (exists is null)
                            throw new NotFoundException($"Product with id {product.Id} was not found.");
                    }

                    await using (var itemCmd = new SqlCommand(
                                     "INSERT INTO VendorProducts (ProductId, VendorCode, Amount, PricePerUnit) VALUES (@productId, @code, @amount, @price);",
                                     connection, transaction))
                    {
                        itemCmd.Parameters.AddWithValue("@productId", product.Id);
                        itemCmd.Parameters.AddWithValue("@code", request.Code);
                        itemCmd.Parameters.AddWithValue("@amount", product.Amount);
                        itemCmd.Parameters.AddWithValue("@price", product.PricePerUnit);
                        await itemCmd.ExecuteNonQueryAsync();
                    }
                }
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}