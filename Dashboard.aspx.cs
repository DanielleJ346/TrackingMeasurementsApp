using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TrackingMeasurementsApp
{
    public partial class Dashboard : System.Web.UI.Page
    {
        //Connection string for database
        string connectionString = SiteConfig.ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateGridView(); // Load all measurements into GridView
                LoadProductionLines(); // Load production lines for Add and Edit modals
                LoadMeasurementStatistics(); // Load measurement statistics for dashboard
            }
        }

        /// Loads all production lines and populates both Add and Edit dropdowns.
        private void LoadProductionLines()
        {
            try
            {
                using (SqlConnection sqlCon = new SqlConnection(SiteConfig.ConnectionString))
                {
                    sqlCon.Open();

                    using (SqlCommand cmd = new SqlCommand("spProductionLine_list", sqlCon))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                ClientScript.RegisterStartupScript(this.GetType(), "NoDataAlert",
                                    "alert('No production lines found.');", true);
                                return;
                            }

                            // Populate Add Measurement dropdown
                            ddlAddProductionLine.DataSource = dt;
                            ddlAddProductionLine.DataTextField = "LineName";
                            ddlAddProductionLine.DataValueField = "ProductionLineId";
                            ddlAddProductionLine.DataBind();
                            ddlAddProductionLine.Items.Insert(0, new ListItem("Select Production Line", ""));

                            // Populate Edit Measurement dropdown
                            ddlEditProductionLine.DataSource = dt.Copy(); // copy to avoid shared reference issues
                            ddlEditProductionLine.DataTextField = "LineName";
                            ddlEditProductionLine.DataValueField = "ProductionLineId";
                            ddlEditProductionLine.DataBind();
                            ddlEditProductionLine.Items.Insert(0, new ListItem("Select Production Line", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert",
                    $"alert('Failed to load production lines: {ex.Message}');", true);
            }
        }

        // Loads measurement statistics into the dashboard statistics GridView.
        private void LoadMeasurementStatistics()
        {
            using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spMeasurements_Statistics", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gridViewStats.DataSource = dt;
                    gridViewStats.DataBind();
                }
            }
        }

        // Populates the main measurements GridView.
        void PopulateGridView(int? measurementId = null, string capturedBy = null)
        {
            DataTable dtbl = new DataTable();
            using (SqlConnection sqlCon = new SqlConnection(SiteConfig.ConnectionString))
            {
                sqlCon.Open();
                using (SqlCommand cmd = new SqlCommand("spMeasurements_list", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters only if they have values
                    if (measurementId.HasValue)
                        cmd.Parameters.AddWithValue("@MeasurementId", measurementId.Value);
                    else
                        cmd.Parameters.AddWithValue("@MeasurementId", DBNull.Value);

                    if (!string.IsNullOrEmpty(capturedBy))
                        cmd.Parameters.AddWithValue("@CapturedBy", capturedBy);
                    else
                        cmd.Parameters.AddWithValue("@CapturedBy", DBNull.Value);

                    // Fill the DataTable
                    SqlDataAdapter sqlDa = new SqlDataAdapter(cmd);
                    sqlDa.Fill(dtbl);
                }

            }

            // bind data to gridview
            if (dtbl.Rows.Count > 0)
            {
                gridViewMeasurments.DataSource = dtbl;
                gridViewMeasurments.DataBind();
            }
            else
            {
                dtbl.Rows.Add(dtbl.NewRow());
                gridViewMeasurments.DataSource = dtbl;
                gridViewMeasurments.DataBind();
                gridViewMeasurments.Rows[0].Cells.Clear();
                gridViewMeasurments.Rows[0].Cells.Add(new TableCell());
                gridViewMeasurments.Rows[0].Cells[0].ColumnSpan = dtbl.Columns.Count;
                gridViewMeasurments.Rows[0].Cells[0].Text = "No Data Found";
                gridViewMeasurments.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
            }
        }

        protected void gridViewMeasurments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("EditMeasurement"))
                {
                    int rowIndex = Convert.ToInt32(e.CommandArgument);
                    int measurementId = Convert.ToInt32(gridViewMeasurments.DataKeys[rowIndex].Value);
                    string currentUserId = Context.User.Identity.GetUserId();

                    // Get CapturedBy using stored procedure
                    string capturedBy;
                    using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("spGetMeasurementCapturedBy", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MeasurementId", measurementId);
                            con.Open();
                            capturedBy = (string)cmd.ExecuteScalar();

                            if (capturedBy != currentUserId)
                            {
                                ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert",
                                "alert('You can only edit your own records.');", true);
                                return;
                            }
                        }
                    }

                    // Get Measurement Details using stored procedure
                    using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("spGetMeasurementDetails", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MeasurementId", measurementId);
                            con.Open();
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.Read())
                            {
                                hfEditMeasurementId.Value = measurementId.ToString();
                                txtEditTemperature.Text = reader["Temperature"].ToString();
                                txtEditHumidity.Text = reader["Humidity"].ToString();
                                txtEditWeight.Text = reader["Weight"].ToString();
                                txtEditWidth.Text = reader["Width"].ToString();
                                txtEditLength.Text = reader["Length"].ToString();
                                txtEditDepth.Text = reader["Depth"].ToString();
                                chkEditPassFail.Checked = Convert.ToBoolean(reader["PassFail"]);

                                // Load production lines dropdown
                                LoadProductionLines();
                                ddlEditProductionLine.SelectedValue = reader["ProductionLineId"].ToString();
                            }
                        }
                    }

                    // Show the modal
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowEditModal",
                        "var myModal = new bootstrap.Modal(document.getElementById('editMeasurementModal')); myModal.show();", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "ExceptionAlert",
                $"alert('An error occurred: {ex.Message}');", true);
            }
        }


        // Deleting a measurement
        protected void gridViewMeasurments_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int measurementId = Convert.ToInt32(gridViewMeasurments.DataKeys[e.RowIndex].Value);
            string currentUserId = Context.User.Identity.GetUserId();
            bool success = false;

            using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spMeasurements_delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MeasurementId", measurementId);
                    cmd.Parameters.AddWithValue("@CapturedBy", currentUserId);

                    SqlParameter outputParam = new SqlParameter("@RowsAffected", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    int rowsAffected = (int)outputParam.Value;
                    success = rowsAffected > 0;
                }
            }

            if (success)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Record deleted successfully!');", true);
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('You can only delete your own records.');", true);
            }

            PopulateGridView();
            LoadMeasurementStatistics();
        }

        // Edit Measurements
        // Save changes from the Edit Measurement modal
        protected void btnSaveEdit_Click(object sender, EventArgs e)
        {
            try
            {
                int measurementId = int.Parse(hfEditMeasurementId.Value);
                string currentUserId = Context.User.Identity.GetUserId();
                int selectedProductionLineId = int.Parse(ddlEditProductionLine.SelectedValue);

                using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("spMeasurements_update", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MeasurementId", measurementId);
                        cmd.Parameters.AddWithValue("@CapturedBy", currentUserId);
                        cmd.Parameters.AddWithValue("@Temperature", decimal.Parse(txtEditTemperature.Text));
                        cmd.Parameters.AddWithValue("@Humidity", decimal.Parse(txtEditHumidity.Text));
                        cmd.Parameters.AddWithValue("@Weight", decimal.Parse(txtEditWeight.Text));
                        cmd.Parameters.AddWithValue("@Width", decimal.Parse(txtEditWidth.Text));
                        cmd.Parameters.AddWithValue("@Length", decimal.Parse(txtEditLength.Text));
                        cmd.Parameters.AddWithValue("@Depth", decimal.Parse(txtEditDepth.Text));
                        cmd.Parameters.AddWithValue("@PassFail", chkEditPassFail.Checked);
                        cmd.Parameters.AddWithValue("@ProductionLineId", selectedProductionLineId);

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "SuccessAlert",
                                "alert('Record updated successfully!');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert",
                                "alert('You can only edit your own records.');", true);
                        }
                    }
                }

                // Refresh data on the page
                PopulateGridView();
                LoadMeasurementStatistics();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "ExceptionAlert",
                    $"alert('An error occurred: {ex.Message}');", true);
            }
        }


        // Save new measurement from the Add Measurement modal
        protected void btnSaveAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlCon = new SqlConnection(SiteConfig.ConnectionString))
                {
                    sqlCon.Open();

                    using (SqlCommand cmd = new SqlCommand("spMeasurements_insert", sqlCon))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Validate inputs
                        if (string.IsNullOrWhiteSpace(txtAddTemperature.Text) ||
                            string.IsNullOrWhiteSpace(txtAddHumidity.Text) ||
                            string.IsNullOrWhiteSpace(txtAddWeight.Text) ||
                            string.IsNullOrWhiteSpace(txtAddWidth.Text) ||
                            string.IsNullOrWhiteSpace(txtAddLength.Text) ||
                            string.IsNullOrWhiteSpace(txtAddDepth.Text) ||
                            string.IsNullOrEmpty(ddlAddProductionLine.SelectedValue))
                        {
                            // Client-side alert for missing fields
                            ClientScript.RegisterStartupScript(this.GetType(), "ValidationError",
                                "alert('Please fill in all fields and select a production line.');", true);
                            return;
                        }

                        // Get values
                        decimal temperature = Convert.ToDecimal(txtAddTemperature.Text.Trim());
                        decimal humidity = Convert.ToDecimal(txtAddHumidity.Text.Trim());
                        decimal weight = Convert.ToDecimal(txtAddWeight.Text.Trim());
                        decimal width = Convert.ToDecimal(txtAddWidth.Text.Trim());
                        decimal length = Convert.ToDecimal(txtAddLength.Text.Trim());
                        decimal depth = Convert.ToDecimal(txtAddDepth.Text.Trim());
                        bool passFail = chkAddPassFail.Checked;

                        string capturedBy = System.Web.HttpContext.Current.User.Identity.GetUserId();
                        int productionLineId = Convert.ToInt32(ddlAddProductionLine.SelectedValue);

                        // Pass parameters for stored procedure
                        cmd.Parameters.AddWithValue("@Temperature", temperature);
                        cmd.Parameters.AddWithValue("@Humidity", humidity);
                        cmd.Parameters.AddWithValue("@Weight", weight);
                        cmd.Parameters.AddWithValue("@Width", width);
                        cmd.Parameters.AddWithValue("@Length", length);
                        cmd.Parameters.AddWithValue("@Depth", depth);
                        cmd.Parameters.AddWithValue("@PassFail", passFail);
                        cmd.Parameters.AddWithValue("@CapturedBy", capturedBy);
                        cmd.Parameters.AddWithValue("@ProductionLineId", productionLineId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Refresh GridView
                            PopulateGridView();
                            LoadMeasurementStatistics();

                            // Clear modal fields
                            ClearAddModalFields();

                            // Close modal
                            string closeModalScript = "var addModal = bootstrap.Modal.getInstance(document.getElementById('addMeasurementModal')); if(addModal) addModal.hide();";
                            ClientScript.RegisterStartupScript(this.GetType(), "CloseAddModal", closeModalScript, true);

                            // Show client-side success alert
                            ClientScript.RegisterStartupScript(this.GetType(), "SuccessAlert",
                                "alert('Measurement added successfully!');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert",
                                "alert('Failed to add measurement.');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "ExceptionAlert",
                    $"alert('An error occurred: {ex.Message}');", true);
            }
        }

        // Clears the Add Measurement modal fields
        private void ClearAddModalFields()
        {
            txtAddTemperature.Text = string.Empty;
            txtAddHumidity.Text = string.Empty;
            txtAddWeight.Text = string.Empty;
            txtAddWidth.Text = string.Empty;
            txtAddLength.Text = string.Empty;
            txtAddDepth.Text = string.Empty;
            chkAddPassFail.Checked = false;
            ddlAddProductionLine.SelectedIndex = 0;
        }
    }
}

