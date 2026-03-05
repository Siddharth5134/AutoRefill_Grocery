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
            string spName = "ars.SP_GetProductById";
            var p = new[] { new SqlParameter("@IProductID", productId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                return dt.Rows.Count == 0 ? null : MapRowToProduct(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting product: " + ex.Message, ex); }
        }

        public List<Product> GetAllProducts()
        {
            string spName = "ars.SP_GetAllProducts";
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName);
                var list = new List<Product>();
                foreach (DataRow row in dt.Rows) list.Add(MapRowToProduct(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting products: " + ex.Message, ex); }
        }

        public List<Product> SearchByName(string searchTerm)
        {
            string spName = "ars.SP_SearchByName";
            var p = new[] { new SqlParameter("@SearchTerm", searchTerm) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<Product>();
                foreach (DataRow row in dt.Rows) list.Add(MapRowToProduct(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error searching products: " + ex.Message, ex); }
        }

        public List<Product> GetByCategory(int categoryId)
        {
            string spName = "ars.SP_GetByCategory";
            var p = new[] { new SqlParameter("@ICategoryID", categoryId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<Product>();
                foreach (DataRow row in dt.Rows) list.Add(MapRowToProduct(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error filtering products: " + ex.Message, ex); }
        }

        public PagedResult<Product> GetProductsPaged(int pageNumber, int pageSize, string search, int? categoryId, int? subCategoryId)
        {
            string spName = "ars.SP_GetProductsPaged";
            var p = new[]
            {
                new SqlParameter("@PageNumber", pageNumber),
                new SqlParameter("@PageSize",   pageSize),
                new SqlParameter("@SearchTerm", (object)search ?? DBNull.Value),
                new SqlParameter("@CategoryID", categoryId.HasValue ? (object)categoryId.Value : DBNull.Value),
                new SqlParameter("@SubCategoryID", subCategoryId.HasValue ? (object)subCategoryId.Value : DBNull.Value)
            };

            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<Product>();
                int totalCount = 0;

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapRowToProduct(row));
                    if (totalCount == 0 && row.Table.Columns.Contains("TotalCount") && row["TotalCount"] != DBNull.Value)
                    {
                        totalCount = Convert.ToInt32(row["TotalCount"]);
                    }
                }
                
                return new PagedResult<Product>(list, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex) { throw new Exception("Error getting paged products: " + ex.Message, ex); }
        }

        public List<SubCategory> GetAllSubCategories()
        {
            string spName = "ars.SP_GetAllSubCategories";
            try {
                var dt = _dataConnection.ExecuteQuery(spName);
                var list = new List<SubCategory>();
                foreach (DataRow row in dt.Rows) list.Add(MapRowToSubCategory(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting subcategories: " + ex.Message, ex); }
        }

        public List<SubCategory> GetSubCategoriesByCategory(int categoryId)
        {
            string spName = "ars.SP_GetSubCategoriesByCategory";
            var p = new[] { new SqlParameter("@ICategoryID", categoryId) };
            try {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<SubCategory>();
                foreach (DataRow row in dt.Rows) list.Add(MapRowToSubCategory(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting subcategories: " + ex.Message, ex); }
        }

        public SubCategory GetSubCategoryById(int subCategoryId)
        {
            string spName = "ars.SP_GetSubCategoryById";
            var p = new[] { new SqlParameter("@ISubCategoryID", subCategoryId) };
            try {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                if (dt.Rows.Count > 0) return MapRowToSubCategory(dt.Rows[0]);
                return null;
            }
            catch (Exception ex) { throw new Exception("Error getting subcategory: " + ex.Message, ex); }
        }

        public List<Category> GetAllCategories()
        {
            string spName = "ars.SP_GetAllCategories";
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName);
                var list = new List<Category>();
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new Category
                    {
                        ICategoryID = (int)row["ICategoryID"],
                        VCategoryName = (string)row["VCategoryName"]
                    });
                }
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting categories: " + ex.Message, ex); }
        }

        public Category GetCategoryById(int categoryId)
        {
            string spName = "ars.SP_GetCategoryById";
            var p = new[] { new SqlParameter("@ICategoryID", categoryId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                if (dt.Rows.Count == 0) return null;
                return new Category
                {
                    ICategoryID = (int)dt.Rows[0]["ICategoryID"],
                    VCategoryName = (string)dt.Rows[0]["VCategoryName"]
                };
            }
            catch (Exception ex) { throw new Exception("Error getting category: " + ex.Message, ex); }
        }

        public int CreateProduct(Product product)
        {
            string spName = "ars.SP_CreateProduct";
            var p = new[]
            {
                new SqlParameter("@VProductName",       product.VProductName),
                new SqlParameter("@ICategoryID",        product.ICategoryID.HasValue ? (object)product.ICategoryID.Value : DBNull.Value),
                new SqlParameter("@VSubCategory",       product.VSubCategory ?? (object)DBNull.Value),
                new SqlParameter("@VBrand",             product.VBrand ?? (object)DBNull.Value),
                new SqlParameter("@VFlavor",            product.VFlavor ?? (object)DBNull.Value),
                new SqlParameter("@VPackSize",          product.VPackSize ?? (object)DBNull.Value),
                new SqlParameter("@VUnit",              product.VUnit ?? "PCS"),
                new SqlParameter("@DVDefaultUnitPrice", product.DVDefaultUnitPrice),
                new SqlParameter("@BIsActive",          product.BIsActive),
                new SqlParameter("@ICreatedBy",         product.ICreatedBy),
                new SqlParameter("@IUpdatedBy",         product.IUpdatedBy)
            };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating product: " + ex.Message, ex); }
        }

        public bool UpdateProduct(Product product)
        {
            string spName = "ars.SP_UpdateProduct";
            var p = new[]
            {
                new SqlParameter("@IProductID",         product.IProductID),
                new SqlParameter("@VProductName",       product.VProductName),
                new SqlParameter("@VBrand",             product.VBrand ?? (object)DBNull.Value),
                new SqlParameter("@ICategoryID",        product.ICategoryID.HasValue ? (object)product.ICategoryID.Value : DBNull.Value),
                new SqlParameter("@VSubCategory",       product.VSubCategory ?? (object)DBNull.Value),
                new SqlParameter("@VFlavor",            product.VFlavor ?? (object)DBNull.Value),
                new SqlParameter("@VPackSize",          product.VPackSize ?? (object)DBNull.Value),
                new SqlParameter("@DVDefaultUnitPrice", product.DVDefaultUnitPrice),
                new SqlParameter("@VUnit",              product.VUnit ?? "PCS"),
                new SqlParameter("@IUpdatedBy",         product.IUpdatedBy)
            };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error updating product: " + ex.Message, ex); }
        }

        public bool DeleteProduct(int productId)
        {
            string spName = "ars.SP_DeleteProduct";
            var p = new[] { new SqlParameter("@IProductID", productId) };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error deleting product: " + ex.Message, ex); }
        }

        public bool ProductExists(string productName, int? categoryId)
        {
            string spName = "ars.SP_ProductExists";
            var p = new[]
            {
                new SqlParameter("@VProductName", productName),
                new SqlParameter("@ICategoryID",    categoryId.HasValue ? (object)categoryId.Value : DBNull.Value)
            };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null && Convert.ToInt32(result) > 0;
            }
            catch (Exception ex) { throw new Exception("Error checking product: " + ex.Message, ex); }
        }

        public int CreateCategory(string categoryName)
        {
            string spName = "ars.SP_CreateCategory";
            var p = new[] { new SqlParameter("@VCategoryName", categoryName) };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating category: " + ex.Message, ex); }
        }

        private Product MapRowToProduct(DataRow row)
        {
            return new Product
            {
                IProductID = (int)row["IProductID"],
                VProductName = (string)row["VProductName"],
                VBrand = row["VBrand"] == DBNull.Value ? null : (string)row["VBrand"],
                ICategoryID = row["ICategoryID"] == DBNull.Value ? (int?)null : (int)row["ICategoryID"],
                VCategoryName = row.Table.Columns.Contains("VCategoryName") ? row["VCategoryName"].ToString() : null,
                
                ISubCategoryID = row.Table.Columns.Contains("ISubCategoryID") && row["ISubCategoryID"] != DBNull.Value ? (int?)row["ISubCategoryID"] : null,
                VSubCategoryName = row.Table.Columns.Contains("VSubCategoryName") && row["VSubCategoryName"] != DBNull.Value ? row["VSubCategoryName"].ToString() : null,
                VSubCategory = row.Table.Columns.Contains("VSubCategory") && row["VSubCategory"] != DBNull.Value ? row["VSubCategory"].ToString() : null,
                
                VFlavor = row["VFlavor"] == DBNull.Value ? null : (string)row["VFlavor"],
                VPackSize = row["VPackSize"] == DBNull.Value ? null : (string)row["VPackSize"],
                VUnit = row["VUnit"] == DBNull.Value ? "PCS" : row["VUnit"].ToString(),
                DVDefaultUnitPrice = (decimal)row["DVDefaultUnitPrice"],
                BIsActive = (bool)row["BIsActive"],
                DTCreatedDate = (DateTime)row["DTCreatedDate"],
                DTUpdatedDate = (DateTime)row["DTUpdatedDate"],
                ICreatedBy = (int)row["ICreatedBy"],
                IUpdatedBy = (int)row["IUpdatedBy"]
            };
        }
        private SubCategory MapRowToSubCategory(DataRow row)
        {
            return new SubCategory
            {
                ISubCategoryID = (int)row["ISubCategoryID"],
                VSubCategoryName = (string)row["VSubCategoryName"],
                ICategoryID = (int)row["ICategoryID"],
                BIsActive = (bool)row["BIsActive"]
            };
        }
    }
}