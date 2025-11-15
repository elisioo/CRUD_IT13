using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MenuItem = Ordering_Sorono_IT13.Models.MenuItem;


namespace Ordering_Sorono_IT13.Data
{
    public class MenuItemService
    {
        // CREATE - Add new menu item

        public bool AddMenuItem(MenuItem item)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO tbl_menu_items (ItemName, Category, Price, Description, IsAvailable, DateAdded) 
                                   VALUES (@ItemName, @Category, @Price, @Description, @IsAvailable, @DateAdded)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ItemName", item.ItemName);
                        cmd.Parameters.AddWithValue("@Category", item.Category);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@Description", item.Description ?? "");
                        cmd.Parameters.AddWithValue("@IsAvailable", item.IsAvailable);
                        cmd.Parameters.AddWithValue("@DateAdded", item.DateAdded);

                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding menu item: " + ex.Message);
                return false;
            }
        }

        // READ - Get all active menu items
        public List<MenuItem> GetAllMenuItems()
        {
            List<MenuItem> items = new List<MenuItem>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT Id, ItemName, Category, Price, Description, IsAvailable, DateAdded, IsArchived, ArchivedDate 
                                   FROM tbl_menu_items WHERE IsArchived = 0 ORDER BY Category, ItemName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new MenuItem
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    ItemName = reader["ItemName"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    Description = reader["Description"].ToString(),
                                    IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                                    DateAdded = Convert.ToDateTime(reader["DateAdded"]),
                                    IsArchived = Convert.ToBoolean(reader["IsArchived"]),
                                    ArchivedDate = reader["ArchivedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ArchivedDate"]) : (DateTime?)null
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting menu items: " + ex.Message);
            }

            return items;
        }

        // READ - Get available menu items only (for order creation)
        public List<MenuItem> GetAvailableMenuItems()
        {
            List<MenuItem> items = new List<MenuItem>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT Id, ItemName, Category, Price, Description, IsAvailable, DateAdded, IsArchived, ArchivedDate 
                                   FROM tbl_menu_items 
                                   WHERE IsArchived = 0 AND IsAvailable = 1 
                                   ORDER BY Category, ItemName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new MenuItem
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    ItemName = reader["ItemName"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    Description = reader["Description"].ToString(),
                                    IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                                    DateAdded = Convert.ToDateTime(reader["DateAdded"]),
                                    IsArchived = Convert.ToBoolean(reader["IsArchived"]),
                                    ArchivedDate = reader["ArchivedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ArchivedDate"]) : (DateTime?)null
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting available menu items: " + ex.Message);
            }

            return items;
        }

        // READ - Get menu item by ID
        public MenuItem GetMenuItemById(int id)
        {
            MenuItem item = null;

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT Id, ItemName, Category, Price, Description, IsAvailable, DateAdded, IsArchived, ArchivedDate 
                                   FROM tbl_menu_items WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new MenuItem
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    ItemName = reader["ItemName"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    Description = reader["Description"].ToString(),
                                    IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                                    DateAdded = Convert.ToDateTime(reader["DateAdded"]),
                                    IsArchived = Convert.ToBoolean(reader["IsArchived"]),
                                    ArchivedDate = reader["ArchivedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ArchivedDate"]) : (DateTime?)null
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting menu item: " + ex.Message);
            }

            return item;
        }

        // UPDATE - Update existing menu item
        public bool UpdateMenuItem(MenuItem item)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE tbl_menu_items 
                                   SET ItemName = @ItemName, 
                                       Category = @Category, 
                                       Price = @Price, 
                                       Description = @Description,
                                       IsAvailable = @IsAvailable
                                   WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", item.Id);
                        cmd.Parameters.AddWithValue("@ItemName", item.ItemName);
                        cmd.Parameters.AddWithValue("@Category", item.Category);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@Description", item.Description ?? "");
                        cmd.Parameters.AddWithValue("@IsAvailable", item.IsAvailable);

                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating menu item: " + ex.Message);
                return false;
            }
        }

        // TOGGLE AVAILABILITY - Toggle item availability
        public bool ToggleAvailability(int id)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE tbl_menu_items SET IsAvailable = CASE WHEN IsAvailable = 1 THEN 0 ELSE 1 END WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error toggling availability: " + ex.Message);
                return false;
            }
        }

        // ARCHIVE - Archive menu item
        public bool ArchiveMenuItem(int id)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE tbl_menu_items SET IsArchived = 1, ArchivedDate = @ArchivedDate WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@ArchivedDate", DateTime.Now);
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error archiving menu item: " + ex.Message);
                return false;
            }
        }

        // RESTORE - Restore archived menu item
        public bool RestoreMenuItem(int id)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE tbl_menu_items SET IsArchived = 0, ArchivedDate = NULL WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error restoring menu item: " + ex.Message);
                return false;
            }
        }

        // GET ARCHIVED - Get all archived menu items
        public List<MenuItem> GetArchivedMenuItems()
        {
            List<MenuItem> items = new List<MenuItem>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT Id, ItemName, Category, Price, Description, IsAvailable, DateAdded, IsArchived, ArchivedDate 
                                   FROM tbl_menu_items WHERE IsArchived = 1 ORDER BY ArchivedDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new MenuItem
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    ItemName = reader["ItemName"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    Description = reader["Description"].ToString(),
                                    IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                                    DateAdded = Convert.ToDateTime(reader["DateAdded"]),
                                    IsArchived = Convert.ToBoolean(reader["IsArchived"]),
                                    ArchivedDate = reader["ArchivedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ArchivedDate"]) : (DateTime?)null
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting archived menu items: " + ex.Message);
            }

            return items;
        }

        // DELETE - Permanently delete menu item
        public bool DeleteMenuItem(int id)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM tbl_menu_items WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting menu item: " + ex.Message);
                return false;
            }
        }

        // SEARCH - Search menu items
        public List<MenuItem> SearchMenuItems(string searchTerm)
        {
            List<MenuItem> items = new List<MenuItem>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT Id, ItemName, Category, Price, Description, IsAvailable, DateAdded, IsArchived, ArchivedDate 
                                   FROM tbl_menu_items 
                                   WHERE IsArchived = 0 AND (ItemName LIKE @SearchTerm OR Category LIKE @SearchTerm OR Description LIKE @SearchTerm)
                                   ORDER BY Category, ItemName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new MenuItem
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    ItemName = reader["ItemName"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    Description = reader["Description"].ToString(),
                                    IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                                    DateAdded = Convert.ToDateTime(reader["DateAdded"]),
                                    IsArchived = Convert.ToBoolean(reader["IsArchived"]),
                                    ArchivedDate = reader["ArchivedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ArchivedDate"]) : (DateTime?)null
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error searching menu items: " + ex.Message);
            }

            return items;
        }

        // Get menu items by category
        public List<MenuItem> GetMenuItemsByCategory(string category)
        {
            List<MenuItem> items = new List<MenuItem>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT Id, ItemName, Category, Price, Description, IsAvailable, DateAdded, IsArchived, ArchivedDate 
                                   FROM tbl_menu_items 
                                   WHERE IsArchived = 0 AND Category = @Category
                                   ORDER BY ItemName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Category", category);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new MenuItem
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    ItemName = reader["ItemName"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    Description = reader["Description"].ToString(),
                                    IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                                    DateAdded = Convert.ToDateTime(reader["DateAdded"]),
                                    IsArchived = Convert.ToBoolean(reader["IsArchived"]),
                                    ArchivedDate = reader["ArchivedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ArchivedDate"]) : (DateTime?)null
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting menu items by category: " + ex.Message);
            }

            return items;
        }
    }
}