using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Ordering_Sorono_IT13.Models;

namespace Ordering_Sorono_IT13.Data
{
    public class OrderService
    {
        // CREATE - Add new order
        public bool AddOrder(Order order)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO tbl_orders (Customer, Items, Total, Status, Date) 
                                   VALUES (@Customer, @Items, @Total, @Status, @Date)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Customer", order.Customer);
                        cmd.Parameters.AddWithValue("@Items", order.Items);
                        cmd.Parameters.AddWithValue("@Total", order.Total);
                        cmd.Parameters.AddWithValue("@Status", order.Status);
                        cmd.Parameters.AddWithValue("@Date", order.Date);

                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding order: " + ex.Message);
                return false;
            }
        }

        // READ - Get all active (non-archived) orders
        public List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Id, Customer, Items, Total, Status, Date, IsArchived, ArchivedDate FROM tbl_orders WHERE IsArchived = 0 ORDER BY Date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orders.Add(new Order
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Customer = reader["Customer"].ToString(),
                                    Items = reader["Items"].ToString(),
                                    Total = Convert.ToDecimal(reader["Total"]),
                                    Status = reader["Status"].ToString(),
                                    Date = Convert.ToDateTime(reader["Date"]),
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
                Console.WriteLine("Error getting orders: " + ex.Message);
            }

            return orders;
        }

        // READ - Get order by ID
        public Order GetOrderById(int id)
        {
            Order order = null;

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Id, Customer, Items, Total, Status, Date, IsArchived, ArchivedDate FROM tbl_orders WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                order = new Order
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Customer = reader["Customer"].ToString(),
                                    Items = reader["Items"].ToString(),
                                    Total = Convert.ToDecimal(reader["Total"]),
                                    Status = reader["Status"].ToString(),
                                    Date = Convert.ToDateTime(reader["Date"]),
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
                Console.WriteLine("Error getting order: " + ex.Message);
            }

            return order;
        }

        // UPDATE - Update existing order
        public bool UpdateOrder(Order order)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE tbl_orders 
                                   SET Customer = @Customer, 
                                       Items = @Items, 
                                       Total = @Total, 
                                       Status = @Status, 
                                       Date = @Date 
                                   WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", order.Id);
                        cmd.Parameters.AddWithValue("@Customer", order.Customer);
                        cmd.Parameters.AddWithValue("@Items", order.Items);
                        cmd.Parameters.AddWithValue("@Total", order.Total);
                        cmd.Parameters.AddWithValue("@Status", order.Status);
                        cmd.Parameters.AddWithValue("@Date", order.Date);

                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating order: " + ex.Message);
                return false;
            }
        }

        // ARCHIVE - Archive order instead of deleting
        public bool ArchiveOrder(int id)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE tbl_orders SET IsArchived = 1, ArchivedDate = @ArchivedDate WHERE Id = @Id";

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
                Console.WriteLine("Error archiving order: " + ex.Message);
                return false;
            }
        }

        // RESTORE - Restore archived order
        public bool RestoreOrder(int id)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE tbl_orders SET IsArchived = 0, ArchivedDate = NULL WHERE Id = @Id";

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
                Console.WriteLine("Error restoring order: " + ex.Message);
                return false;
            }
        }

        // GET ARCHIVED - Get all archived orders
        public List<Order> GetArchivedOrders()
        {
            List<Order> orders = new List<Order>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Id, Customer, Items, Total, Status, Date, IsArchived, ArchivedDate FROM tbl_orders WHERE IsArchived = 1 ORDER BY ArchivedDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orders.Add(new Order
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Customer = reader["Customer"].ToString(),
                                    Items = reader["Items"].ToString(),
                                    Total = Convert.ToDecimal(reader["Total"]),
                                    Status = reader["Status"].ToString(),
                                    Date = Convert.ToDateTime(reader["Date"]),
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
                Console.WriteLine("Error getting archived orders: " + ex.Message);
            }

            return orders;
        }

        // DELETE - Permanently delete order (use with caution)
        public bool DeleteOrder(int id)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM tbl_orders WHERE Id = @Id";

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
                Console.WriteLine("Error deleting order: " + ex.Message);
                return false;
            }
        }

        // SEARCH - Search active orders by customer name or items
        public List<Order> SearchOrders(string searchTerm)
        {
            List<Order> orders = new List<Order>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT Id, Customer, Items, Total, Status, Date, IsArchived, ArchivedDate 
                                   FROM tbl_orders 
                                   WHERE IsArchived = 0 AND (Customer LIKE @SearchTerm OR Items LIKE @SearchTerm)
                                   ORDER BY Date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orders.Add(new Order
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Customer = reader["Customer"].ToString(),
                                    Items = reader["Items"].ToString(),
                                    Total = Convert.ToDecimal(reader["Total"]),
                                    Status = reader["Status"].ToString(),
                                    Date = Convert.ToDateTime(reader["Date"]),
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
                Console.WriteLine("Error searching orders: " + ex.Message);
            }

            return orders;
        }

        // Get statistics for dashboard (only active orders)
        public Dictionary<string, int> GetOrderStatistics()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();

                    // Total active orders
                    string totalQuery = "SELECT COUNT(*) FROM tbl_orders WHERE IsArchived = 0";
                    using (SqlCommand cmd = new SqlCommand(totalQuery, conn))
                    {
                        stats["Total"] = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Pending orders
                    string pendingQuery = "SELECT COUNT(*) FROM tbl_orders WHERE Status = 'Pending' AND IsArchived = 0";
                    using (SqlCommand cmd = new SqlCommand(pendingQuery, conn))
                    {
                        stats["Pending"] = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Completed orders
                    string completedQuery = "SELECT COUNT(*) FROM tbl_orders WHERE Status = 'Completed' AND IsArchived = 0";
                    using (SqlCommand cmd = new SqlCommand(completedQuery, conn))
                    {
                        stats["Completed"] = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting statistics: " + ex.Message);
            }

            return stats;
        }

        // Get total revenue (only from active completed orders)
        public decimal GetTotalRevenue()
        {
            decimal revenue = 0;

            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT ISNULL(SUM(Total), 0) FROM tbl_orders WHERE Status = 'Completed' AND IsArchived = 0";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        revenue = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting revenue: " + ex.Message);
            }

            return revenue;
        }
    }
}