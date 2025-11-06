using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace TrackingMeasurementsApp
{
    public class Measurements
    {
        #region Properties
        public int MeasurementId 
        { get; private set; }
        public decimal Temperature { get; set; }
        public decimal Humidity { get; set; }
        public decimal Weight { get; set; }
        public decimal Width { get; set; }
        public decimal Length{ get; set; }
        public decimal Depth{ get; set; }
        public bool PassFail { get; set; }
        public DateTime TimeStampUTC{ get; set; }
        public string CapturedBy { get; set; }
        public int ProductionLineId { get; set; }
        public string ProductionLineName { get; set; }
        public bool IsEnabled { get; set; }
        public string CapturedByName { get; set; }

        #endregion Properties

        #region Constructors
        public Measurements() { }

        public Measurements(int measurementId)
        {
            MeasurementId = measurementId;
        }

        public Measurements(int measurementId, decimal temperature, decimal humidity, decimal weight, decimal width,
            decimal length, decimal depth, bool passFail, DateTime timeStampUTC, string capturedBy, int productionLineId)
        {
            MeasurementId = measurementId;
            Temperature = temperature;
            Humidity = humidity;
            Weight = weight;
            Width = width;
            Length = length;
            Depth = depth;
            PassFail = passFail;
            TimeStampUTC = timeStampUTC;
            CapturedBy = capturedBy;
            ProductionLineId = productionLineId;
        }

        #endregion Constructors

        #region Methods

        // Loads all Measurement Lines from the database
        public static List<Measurements> GetAll(int? measurementId = null)
        {
            List<Measurements> list = new List<Measurements>();

            using (SqlConnection sqlCon = new SqlConnection(SiteConfig.ConnectionString))
            {
                sqlCon.Open();
                using (SqlCommand cmd = new SqlCommand("spMeasurements_list", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MeasurementId", (object)measurementId ?? DBNull.Value);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Measurements m = new Measurements
                            {
                                MeasurementId = Convert.ToInt32(reader["MeasurementId"]),
                                Temperature = Convert.ToDecimal(reader["Temperature"]),
                                Humidity = Convert.ToDecimal(reader["Humidity"]),
                                Width = Convert.ToDecimal(reader["Width"]),
                                Weight = Convert.ToDecimal(reader["Weight"]),
                                Length = Convert.ToDecimal(reader["Length"]),
                                Depth = Convert.ToDecimal(reader["Depth"]),
                                PassFail = Convert.ToBoolean(reader["PassFail"]),
                                TimeStampUTC = Convert.ToDateTime(reader["TimeStampUTC"]),
                                CapturedBy = reader["CapturedBy"].ToString(),
                                ProductionLineId = Convert.ToInt32(reader["ProductionLineId"]),
                                ProductionLineName = reader["ProductionLineName"].ToString(),
                                IsEnabled = Convert.ToBoolean(reader["IsEnabled"]),
                                CapturedByName = reader["CapturedByName"].ToString()
                            };
                            list.Add(m);
                        }
                    }
                }
            }

            return list;
        }


        // Save method
        public bool Save()
        {
            bool _returnValue = false;

            // Change to use validationexception
            if (CapturedBy == null)
                throw new ArgumentException("CapturedBy cannot be null");

            if (MeasurementId == 0)
            {
                try
                {
                    using (SqlConnection cn = new SqlConnection(SiteConfig.ConnectionString))
                    {
                        using (SqlCommand cm = new SqlCommand("spMeasurements_insert", cn))
                        {
                            // INSERT new measurement
                            cm.CommandType = CommandType.StoredProcedure;

                            cm.Parameters.AddWithValue("@Temperature", Temperature);
                            cm.Parameters.AddWithValue("@Humidity", Humidity);
                            cm.Parameters.AddWithValue("@Weight", Weight);
                            cm.Parameters.AddWithValue("@Width", Width);
                            cm.Parameters.AddWithValue("@Length", Length);
                            cm.Parameters.AddWithValue("@Depth", Depth);
                            cm.Parameters.AddWithValue("@PassFail", PassFail);
                            cm.Parameters.AddWithValue("@CapturedBy", CapturedBy);
                            cm.Parameters.AddWithValue("@ProductionLineId", ProductionLineId);

                            SqlParameter measurementParam = new SqlParameter("@MeasurementId", SqlDbType.Int)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cm.Parameters.Add(measurementParam);

                            cn.Open();
                            object result = cm.ExecuteScalar();

                            // Capture the new ID from the output parameter
                            MeasurementId = Convert.ToInt32(measurementParam.Value);
                            _returnValue = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Unexpected error while saving measurement: " + ex.Message, ex);
                }
            }
            else
            {
                // UPDATE existing measurement
                try
                {
                    using (SqlConnection cn = new SqlConnection(SiteConfig.ConnectionString))
                    {
                        using (SqlCommand cm = new SqlCommand("spMeasurements_update", cn))
                        {
                            cm.CommandType = CommandType.StoredProcedure;

                            cm.Parameters.AddWithValue("@MeasurementId", MeasurementId);
                            cm.Parameters.AddWithValue("@CapturedBy", CapturedBy); // ensures only owner can update
                            cm.Parameters.AddWithValue("@Temperature", Temperature);
                            cm.Parameters.AddWithValue("@Humidity", Humidity);
                            cm.Parameters.AddWithValue("@Weight", Weight);
                            cm.Parameters.AddWithValue("@Width", Width);
                            cm.Parameters.AddWithValue("@Length", Length);
                            cm.Parameters.AddWithValue("@Depth", Depth);
                            cm.Parameters.AddWithValue("@PassFail", PassFail);
                            cm.Parameters.AddWithValue("@ProductionLineId", ProductionLineId);

                            cn.Open();
                            int rowsAffected = cm.ExecuteNonQuery();

                            _returnValue = rowsAffected > 0; // true if update succeeded
                        }
                    }        
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Unexpected error while updating measurement: " + ex.Message, ex);
                }
            }
            return _returnValue;
        }


        // Add a new measurement
        public bool Add()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("spMeasurements_insert", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Temperature", Temperature);
                        cmd.Parameters.AddWithValue("@Humidity", Humidity);
                        cmd.Parameters.AddWithValue("@Weight", Weight);
                        cmd.Parameters.AddWithValue("@Width", Width);
                        cmd.Parameters.AddWithValue("@Length", Length);
                        cmd.Parameters.AddWithValue("@Depth", Depth);
                        cmd.Parameters.AddWithValue("@PassFail", PassFail);
                        cmd.Parameters.AddWithValue("@CapturedBy", CapturedBy);
                        cmd.Parameters.AddWithValue("@ProductionLineId", ProductionLineId);

                        con.Open();
                        object result = cmd.ExecuteScalar(); // returns newly inserted ID
                        con.Close();

                        if (result != null)
                        {
                            MeasurementId = Convert.ToInt32(result); // store new ID in object
                            return true;
                        }

                        return false;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // Edit a measurement
        public bool Update()
        {
            using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spMeasurements_update", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeasurementId", MeasurementId);
                    cmd.Parameters.AddWithValue("@CapturedBy", CapturedBy);
                    cmd.Parameters.AddWithValue("@Temperature", Temperature);
                    cmd.Parameters.AddWithValue("@Humidity", Humidity);
                    cmd.Parameters.AddWithValue("@Weight", Weight);
                    cmd.Parameters.AddWithValue("@Width", Width);
                    cmd.Parameters.AddWithValue("@Length", Length);
                    cmd.Parameters.AddWithValue("@Depth", Depth);
                    cmd.Parameters.AddWithValue("@PassFail", PassFail);
                    cmd.Parameters.AddWithValue("@ProductionLineId", ProductionLineId);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    con.Close();

                    return rowsAffected > 0; // true if update succeeded
                }
            }
        }

        // Delete a measurement
        public bool Delete(string capturedBy)
        {
            using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spMeasurements_delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MeasurementId", MeasurementId);

                    // Use the method parameter here
                    cmd.Parameters.AddWithValue("@CapturedBy", capturedBy);

                    SqlParameter outputParam = new SqlParameter("@RowsAffected", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    int rowsAffected = (int)outputParam.Value;

                    return rowsAffected > 0;
                }
            }
        }
        #endregion Methods
    }
}