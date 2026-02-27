using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDataConnection _dataConnection;

        public ProductRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null)
            {
                throw new ArgumentNullException("dataConnection");
            }
            _dataConnection = dataConnection;
        }

        public Product GetProductById(int productId)
        {
            /*
            string spName = "ars.SP_Product_GetByID";
            var parameters = new[] { new SqlParameter("@IProductID", productId) };
            */

            string query = "SELECT p.*, c.VCategoryName FROM ars.Product p LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID WHERE p.IProductID = @IProductID";
            var parameters = new[] { new SqlParameter("@IProductID", productId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;

                return MapRowToProduct(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting product by ID", ex);
            }
        }

        public List<Product> GetAllProducts()
        {
            /*
            string spName = "ars.SP_Product_GetAll";
            */

            string query = "SELECT p.*, c.VCategoryName FROM ars.Product p LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID ORDER BY p.VProductName";

            try
            {
                var dt = _dataConnection.ExecuteQuery(query);
                var products = new List<Product>();

                foreach (DataRow row in dt.Rows)
                {
                    products.Add(MapRowToProduct(row));
                }

                return products;
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting all products", ex);
            }
        }

        public List<Product> SearchByName(string searchTerm)
        {
            /*
            string spName = "ars.SP_Product_SearchByName";
            var parameters = new[] { new SqlParameter("@VProductName", "%" + searchTerm + "%") };
            */

            string query = "SELECT p.*, c.VCategoryName FROM ars.Product p LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID WHERE p.VProductName LIKE @VProductName";
            var parameters = new[] { new SqlParameter("@VProductName", "%" + searchTerm + "%") };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                var products = new List<Product>();

                foreach (DataRow row in dt.Rows)
                {
                    products.Add(MapRowToProduct(row));
                }

                return products;
            }
            catch (Exception ex)
            {
                throw new Exception("Error searching products by name", ex);
            }
        }

        public List<Product> GetByCategory(int categoryId)
        {
            /*
            string spName = "ars.SP_Product_GetByCategory";
            var parameters = new[] { new SqlParameter("@ICategoryID", categoryId) };
            */

            string query = "SELECT p.*, c.VCategoryName FROM ars.Product p LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID WHERE p.ICategoryID = @ICategoryID";
            var parameters = new[] { new SqlParameter("@ICategoryID", categoryId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                var products = new List<Product>();

                foreach (DataRow row in dt.Rows)
                {
                    products.Add(MapRowToProduct(row));
                }

                return products;
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting products by category", ex);
            }
        }

        public List<Category> GetAllCategories()
        {
            /*
            string spName = "ars.SP_Category_GetAll";
            */

            string query = "SELECT * FROM ars.Category ORDER BY VCategoryName";

            try
            {
                var dt = _dataConnection.ExecuteQuery(query);
                var categories = new List<Category>();

                foreach (DataRow row in dt.Rows)
                {
                    categories.Add(new Category
                    {
                        ICategoryID = (int)row["ICategoryID"],
                        VCategoryName = (string)row["VCategoryName"],
                        BIsActive = (bool)row["BIsActive"]
                    });
                }

                return categories;
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting categories", ex);
            }
        }

        public Category GetCategoryById(int categoryId)
        {
            /*
            string spName = "ars.SP_Category_GetByID";
            var parameters = new[] { new SqlParameter("@ICategoryID", categoryId) };
            */

            string query = "SELECT * FROM ars.Category WHERE ICategoryID = @ICategoryID";
            var parameters = new[] { new SqlParameter("@ICategoryID", categoryId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;

                var row = dt.Rows[0];
                return new Category
                {
                    ICategoryID = (int)row["ICategoryID"],
                    VCategoryName = (string)row["VCategoryName"],
                    BIsActive = (bool)row["BIsActive"]
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting category by ID", ex);
            }
        }

        private Product MapRowToProduct(DataRow row)
        {
            return new Product
            {
                IProductID = (int)row["IProductID"],
                VProductName = (string)row["VProductName"],
                VBrand = row["VBrand"] == DBNull.Value ? null : (string)row["VBrand"],
                ICategoryID = row["ICategoryID"] == DBNull.Value ? (int?)null : (int)row["ICategoryID"],
                VCategoryName = row.Table.Columns.Contains("VCategoryName") && row["VCategoryName"] != DBNull.Value ? (string)row["VCategoryName"] : null,
                VSubCategory = row["VSubCategory"] == DBNull.Value ? null : (string)row["VSubCategory"],
                VFlavor = row["VFlavor"] == DBNull.Value ? null : (string)row["VFlavor"],
                VPackSize = row["VPackSize"] == DBNull.Value ? null : (string)row["VPackSize"],
                VUnit = (string)row["VUnit"],
                DVDefaultUnitPrice = (decimal)row["DVDefaultUnitPrice"],
                BIsActive = (bool)row["BIsActive"],
                DTCreatedDate = (DateTime)row["DTCreatedDate"],
                DTUpdatedDate = (DateTime)row["DTUpdatedDate"],
                ICreatedBy = (int)row["ICreatedBy"],
                IUpdatedBy = (int)row["IUpdatedBy"]
            };
        }

        public int CreateProduct(Product product)
        {
            /*
            string spName = "ars.SP_Product_Create";
            var parameters = new[]
            {
                new SqlParameter("@VProductName",       product.VProductName),
                new SqlParameter("@ICategoryID",        product.ICategoryID.HasValue ? (object)product.ICategoryID.Value : DBNull.Value),
                new SqlParameter("@DVDefaultUnitPrice", product.DVDefaultUnitPrice),
                new SqlParameter("@VUnit",              string.IsNullOrEmpty(product.VUnit) ? "PCS" : product.VUnit),
                new SqlParameter("@ICreatedBy",         product.ICreatedBy),
                new SqlParameter("@IUpdatedBy",         product.IUpdatedBy)
            };
            */

            string query = "INSERT INTO ars.Product (VProductName, ICategoryID, DVDefaultUnitPrice, VUnit, ICreatedBy, IUpdatedBy, DTCreatedDate, DTUpdatedDate) " +
                           "VALUES (@VProductName, @ICategoryID, @DVDefaultUnitPrice, @VUnit, @ICreatedBy, @IUpdatedBy, GETDATE(), GETDATE()); SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@VProductName",       product.VProductName),
                new SqlParameter("@ICategoryID",        product.ICategoryID.HasValue ? (object)product.ICategoryID.Value : DBNull.Value),
                new SqlParameter("@DVDefaultUnitPrice", product.DVDefaultUnitPrice),
                new SqlParameter("@VUnit",              string.IsNullOrEmpty(product.VUnit) ? "PCS" : product.VUnit),
                new SqlParameter("@ICreatedBy",         product.ICreatedBy),
                new SqlParameter("@IUpdatedBy",         product.IUpdatedBy)
            };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating product: " + ex.Message, ex);
            }
        }

        public bool UpdateProduct(Product product)
        {
            /*
            string spName = "ars.SP_Product_Update";
            var parameters = new[]
            {
                new SqlParameter("@IProductID",          product.IProductID),
                new SqlParameter("@VProductName",        product.VProductName),
                new SqlParameter("@ICategoryID",         product.ICategoryID.HasValue ? (object)product.ICategoryID.Value : DBNull.Value),
                new SqlParameter("@DVDefaultUnitPrice",  product.DVDefaultUnitPrice)
            };
            */

            string query = "UPDATE ars.Product SET VProductName = @VProductName, ICategoryID = @ICategoryID, " +
                           "DVDefaultUnitPrice = @DVDefaultUnitPrice, DTUpdatedDate = GETDATE() WHERE IProductID = @IProductID";

            var parameters = new[]
            {
                new SqlParameter("@IProductID",          product.IProductID),
                new SqlParameter("@VProductName",        product.VProductName),
                new SqlParameter("@ICategoryID",         product.ICategoryID.HasValue ? (object)product.ICategoryID.Value : DBNull.Value),
                new SqlParameter("@DVDefaultUnitPrice",  product.DVDefaultUnitPrice)
            };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating product: " + ex.Message, ex);
            }
        }

        public bool DeleteProduct(int productId)
        {
            /*
            string spName = "ars.SP_Product_Delete";
            var parameters = new[] { new SqlParameter("@IProductID", productId) };
            */

            string checkQuery = "SELECT COUNT(*) FROM ars.ShopProduct WHERE IProductID = @IProductID";
            var checkParams = new[] { new SqlParameter("@IProductID", productId) };

            try
            {
                var count = _dataConnection.ExecuteScalar(checkQuery, checkParams);
                if (count != null && Convert.ToInt32(count) > 0)
                    throw new Exception("Cannot delete: product is used by one or more shops");

                string query = "DELETE FROM ars.Product WHERE IProductID = @IProductID";
                var parameters = new[] { new SqlParameter("@IProductID", productId) };
                return _dataConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public bool ProductExists(string productName, int? categoryId)
        {
            /*
            string spName = "ars.SP_Product_CheckExists";
            var parameters = new[]
            {
                new SqlParameter("@VProductName", productName),
                new SqlParameter("@ICategoryID",    categoryId.HasValue ? (object)categoryId.Value : DBNull.Value)
            };
            */

            string query = "SELECT COUNT(*) FROM ars.Product WHERE VProductName = @VProductName";
            if (categoryId.HasValue) query += " AND ICategoryID = @ICategoryID";

            var parameters = new List<SqlParameter> { new SqlParameter("@VProductName", productName) };
            if (categoryId.HasValue) parameters.Add(new SqlParameter("@ICategoryID", categoryId.Value));

            try
            {
                var result = _dataConnection.ExecuteScalar(query, parameters.ToArray());
                return result != null && Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking product existence", ex);
            }
        }
        public int CreateCategory(string categoryName)
        {
            /*
            string spName = "ars.SP_Category_Create";
            var parameters = new[] { new SqlParameter("@VCategoryName", categoryName) };
            */

            string query = "INSERT INTO ars.Category (VCategoryName) VALUES (@VCategoryName); SELECT SCOPE_IDENTITY();";
            var parameters = new[] { new SqlParameter("@VCategoryName", categoryName) };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating category", ex);
            }
        }
    }
}