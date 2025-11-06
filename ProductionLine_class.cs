using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Migrations.Model;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace TrackingMeasurementsApp
{
    public class ProductionLine_class
    {
        #region Properties

        public int ProductionLineId
        { get; private set; }

        public string LineName
        { get; set; }

        public bool IsEnabled { get; set; } = true;

        #endregion Properties

        #region Constructors
        public ProductionLine_class() { }

        public ProductionLine_class(int productionLineId)
        {
            ProductionLineId = productionLineId;
            RefreshObject();
        }

        #endregion Constructors

        #region Methods

        private void RefreshObject()
        {
            using(SqlConnection cn = new SqlConnection(SiteConfig.ConnectionString))
            {
                using (SqlCommand cm = new SqlCommand("spProductionLine_list", cn))
                {
                    cm.CommandType = CommandType.StoredProcedure;
                    cm.Parameters.AddWithValue("@ProductionLineId", ProductionLineId);
                    cn.Open();
                    SqlDataReader rd = cm.ExecuteReader();

                    if (rd.Read())
                    {
                        LineName = rd["LineName"].ToString();
                        IsEnabled = (bool)rd["IsEnabled"];
                    }
                    cn.Close();
                }
            }
        }

        /// <summary>
        /// Performs both insert and update operations based on where the ProductionLineId is set.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ApplicationException"></exception>
        public bool Save()
        {
            bool _returnValue = false;

            //if (Validation_General())
            //{
                if (ProductionLineId == 0)
                {
                    // INSERT new record
                    try
                    {
                        using (SqlConnection cn = new SqlConnection(SiteConfig.ConnectionString))
                        {
                            using (SqlCommand cm = new SqlCommand("spProductionLine_insert", cn))
                            {
                                cm.CommandType = CommandType.StoredProcedure;
                                cm.Parameters.AddWithValue("@LineName", LineName);

                                SqlParameter productionLineParam = new SqlParameter("@ProductionLineId", SqlDbType.Int)
                                {
                                    Direction = ParameterDirection.Output
                                };
                                cm.Parameters.Add(productionLineParam);

                                cn.Open();
                                cm.ExecuteNonQuery();

                                // Capture the new ID from the output parameter
                                ProductionLineId = Convert.ToInt32(productionLineParam.Value);
                                _returnValue = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Catch other unexpected errors
                        throw new ApplicationException("Unexpected error while adding production line: " + ex.Message, ex);
                    }
                }
                else
                {
                    // UPDATE existing record
                    try
                    {
                        using (SqlConnection cn = new SqlConnection(SiteConfig.ConnectionString))
                        {
                            using (SqlCommand cm = new SqlCommand("spProductionLine_update", cn))
                            {
                                cm.CommandType = CommandType.StoredProcedure;
                                cm.Parameters.AddWithValue("@ProductionLineId", ProductionLineId);
                                cm.Parameters.AddWithValue("@LineName", LineName);

                                cn.Open();
                                cm.ExecuteNonQuery();
                                _returnValue = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new ApplicationException("Unexpected error while updating production line: " + ex.Message, ex);
                    }
                }
            //}
            return _returnValue;
        }

        #region Validation

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        private bool Validation_General()
        {
            bool _returnValue = false;

            // checks if the production line name is empty
            if (string.IsNullOrWhiteSpace(LineName))
            {
                throw new ValidationException("Validation: Production line name cannot be empty.");
            }   
            else if (LineName.Length < 3) // checks the length of the production line name
            {
                throw new ValidationException("Validation: Production line name must be at least 3 characters long.");
            }
            else if (LineName.Length > 50)
            {
                throw new ValidationException("Validation: Production line name cannot exceed 50 characters.");
            }
            else if (LineName.Any(ch => !char.IsLetterOrDigit(ch) && !char.IsWhiteSpace(ch) && ch != '-' && ch != '_')) // checks for invalid characters in the production line name
            {
                throw new ValidationException("Validation: Production line name contains invalid characters. Only letters, numbers, spaces, hyphens, and underscores are allowed.");
            }
            else if (GetAll().Any(pl => pl.LineName.Equals(LineName, StringComparison.OrdinalIgnoreCase) && pl.ProductionLineId != this.ProductionLineId))
            {
                throw new ValidationException("Validation: A production line with the same name already exists."); // checks for duplicate production line name
            }
            else if (LineName.All(ch => char.IsDigit(ch) || char.IsWhiteSpace(ch))) // check for numeric-only names
            {
                throw new ValidationException("Validation: Production line name cannot be numeric only.");
            }
            else
            {
                _returnValue = true; // if all validations pass
            }

            return _returnValue;
        }

        #endregion Validation

        // Load all production lines from the database
        public static List<ProductionLine_class> GetAll(int? productionLineId = null)
        {
            List<ProductionLine_class> lines = new List<ProductionLine_class>();

            using (SqlConnection sqlCon = new SqlConnection(SiteConfig.ConnectionString))
            {
                sqlCon.Open();
                using (SqlCommand cmd = new SqlCommand("spProductionLine_list", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductionLineId", (object)productionLineId ?? DBNull.Value);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductionLine_class line = new ProductionLine_class
                            {
                                ProductionLineId = Convert.ToInt32(reader["ProductionLineId"]),
                                LineName = reader["LineName"].ToString(),
                                IsEnabled = Convert.ToBoolean(reader["IsEnabled"])
                            };
                            lines.Add(line);
                        }
                    }
                }
            }

            return lines;
        }

        // Disable a productionline
        public bool Disable()
        {
            using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spProductionLine_delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductionLineId", this.ProductionLineId);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    con.Close();

                    return rowsAffected > 0;
                }
            }
        }
        #endregion Methods
    }
}