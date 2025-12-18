using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Stock.Domain.Entities;
using Stock.Domain.Interfaces;
using Stock.Domain.Exceptions;

namespace Stock.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Não foi possivel conectar ao banco de dados.");
        }

        private NpgsqlConnection CreateConnection()
            => new NpgsqlConnection(_connectionString);

        public async Task<int> CreateAsync(Product product)
        {
            const string sqlCheck = @"SELECT COUNT(1) FROM products
                                      WHERE lower(name_str) = lower(@Name)
                                      AND delete_bit = '0';";

            await using (var conn = CreateConnection())
            {
                await conn.OpenAsync();

                var exists = await conn.ExecuteScalarAsync<int>(sqlCheck, new { Name = product.Name });
                if (exists > 0)
                    throw new DomainException("Já existe um produto com esse nome.");

                const string sql = @"INSERT INTO products (
                                        name_str,
                                        price_num,
                                        quantity_stock_int,
                                        delete_bit
                                    ) VALUES (
                                        @Name,
                                        @Price,
                                        @QuantityInStock,
                                        '0'
                                    )
                                    RETURNING id_product_int;";

                var id = await conn.ExecuteScalarAsync<int>(sql, new
                {
                    product.Name,
                    product.Price,
                    QuantityInStock = product.QuantityInStock
                });

                return id;
            }
        }

        public async Task UpdateAsync(int id, Product product)
        {
            const string sqlCheck = @"SELECT COUNT(1) FROM products
                                      WHERE lower(name_str) = lower(@Name)
                                      AND id_product_int <> @Id
                                      AND delete_bit = '0';";

            await using var conn = CreateConnection();
            await conn.OpenAsync();

            var exists = await conn.ExecuteScalarAsync<int>(sqlCheck, new { Name = product.Name, Id = id });
            if (exists > 0)
                throw new DomainException("Já existe outro produto com esse nome.");

            const string sql = @"UPDATE products
                                SET name_str = @Name,
                                    price_num = @Price,
                                    quantity_stock_int = @QuantityInStock
                                WHERE id_product_int = @Id
                                AND delete_bit = '0';";

            var affected = await conn.ExecuteAsync(sql, new
            {
                Id = id,
                product.Name,
                product.Price,
                QuantityInStock = product.QuantityInStock
            });

            if (affected == 0)
                throw new KeyNotFoundException("Produto não encontrado");
        }

        public async Task DeleteAsync(int id)
        {
            const string sql = @"UPDATE products SET delete_bit = '1' WHERE id_product_int = @Id;";

            await using var conn = CreateConnection();
            await conn.OpenAsync();
            await conn.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            const string sql = @"SELECT
                                    id_product_int   as Id,
                                    name_str         as Name,
                                    price_num        as Price,
                                    quantity_stock_int as QuantityInStock
                                FROM products
                                WHERE id_product_int = @Id
                                AND delete_bit = '0';";

            await using var conn = CreateConnection();
            await conn.OpenAsync();
            return await conn.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            const string sql = @"SELECT
                                    id_product_int   as Id,
                                    name_str         as Name,
                                    price_num        as Price,
                                    quantity_stock_int as QuantityInStock
                                FROM products
                                WHERE delete_bit = '0';";

            await using var conn = CreateConnection();
            await conn.OpenAsync();
            return await conn.QueryAsync<Product>(sql);
        }
    }
}
