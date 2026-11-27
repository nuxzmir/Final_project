using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace Дипломочка
{
    public partial class Database
    {
        // Получение всех категорий

        public List<(int Id, string Name)> GetCategories()
        {
            List<(int Id, string Name)> categories = new List<(int Id, string Name)>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT Id, Name FROM Categories ORDER BY Name";

                using (var command = new SqliteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add((
                            reader.GetInt32(0),
                            reader.GetString(1)
                        ));
                    }
                }
            }

            return categories;
        }
        // Добавление новой категории
        public void AddCategory(string name)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Category name cannot be empty.");

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO Categories (Name) VALUES (@Name)";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void EditCategory(int id, string newName)
        {
            newName = newName.Trim();

            if (string.IsNullOrWhiteSpace(newName))
                throw new Exception("Category name cannot be empty.");

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    // Получаем старое название
                    string oldName = null;

                    string selectSql = @"
                SELECT Name FROM Categories
                WHERE Id = @Id";

                    using (var command = new SqliteCommand(selectSql, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        oldName = command.ExecuteScalar() as string;
                    }

                    if (oldName == null)
                        throw new Exception("Category not found.");

                    // Переименовываем категорию
                    string updateSql = @"
                UPDATE Categories
                SET Name = @Name
                WHERE Id = @Id";

                    using (var command = new SqliteCommand(updateSql, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Name", newName);
                        command.Parameters.AddWithValue("@Id", id);
                        command.ExecuteNonQuery();
                    }

                    // Обновляем категории у существующих товаров
                    string productsSql = @"
                UPDATE Products
                SET Category = @NewName
                WHERE Category = @OldName";

                    using (var command = new SqliteCommand(productsSql, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@NewName", newName);
                        command.Parameters.AddWithValue("@OldName", oldName);
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }
        public void DeleteCategory(int id)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Проверяем, существует ли категория
                string nameQuery = @"
            SELECT Name FROM Categories
            WHERE Id = @Id";

                string categoryName;

                using (var command = new SqliteCommand(nameQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    categoryName = command.ExecuteScalar() as string;
                }

                if (categoryName == null)
                    throw new Exception("Category not found.");

                // Проверяем, есть ли товары в этой категории
                string countQuery = @"
            SELECT COUNT(*)
            FROM Products
            WHERE TRIM(Category) = @Name";

                using (var command = new SqliteCommand(countQuery, connection))
                {
                    command.Parameters.AddWithValue("@Name", categoryName);

                    int productCount = Convert.ToInt32(command.ExecuteScalar());

                    if (productCount > 0)
                        throw new Exception(
                            "Cannot delete category because it contains products.");
                }

                // Удаляем категорию
                string deleteQuery = @"
            DELETE FROM Categories
            WHERE Id = @Id";

                using (var command = new SqliteCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
        public List<(int Id, string Name, int ProductCount, decimal TotalValue)>
            GetCategoriesStatistics()
            {
            var result = new List<(int, string, int, decimal)>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = @"
            SELECT
                c.Id,
                c.Name,
                COUNT(p.Id),
                COALESCE(SUM(p.Quantity * p.Price), 0)
            FROM Categories c
            LEFT JOIN Products p
                ON TRIM(p.Category) = c.Name
            GROUP BY c.Id, c.Name
            ORDER BY c.Name";

                using (var command = new SqliteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add((
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetInt32(2),
                            Convert.ToDecimal(reader.GetValue(3))
                        ));
                    }
                }
            }

            return result;
        }


    }
}

