using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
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

        /// Loads all production lines and populates both Add and Edit dropdowns, only including enabled lines for selection.
        private DataTable LoadProductionLines()
        {
            DataTable dt = new DataTable();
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
                            da.Fill(dt);
                        }
                    }
                }

                if (dt.Rows.Count == 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "NoDataAlert",
                        "alert('No production lines found.');", true);
                    return dt;
                }

                // Populate Add dropdown
                DataView enabledLines = new DataView(dt);
                enabledLines.RowFilter = "IsEnabled = 1";
                ddlAddProductionLine.DataSource = enabledLines;
                ddlAddProductionLine.DataTextField = "LineName";
                ddlAddProductionLine.DataValueField = "ProductionLineId";
                ddlAddProductionLine.DataBind();
                ddlAddProductionLine.Items.Insert(0, new ListItem("Select Production Line", ""));

                // Populate Edit dropdown
                ddlEditProductionLine.DataSource = dt; // all lines
                ddlEditProductionLine.DataTextField = "LineName";
                ddlEditProductionLine.DataValueField = "ProductionLineId";
                ddlEditProductionLine.DataBind();
                ddlEditProductionLine.Items.Insert(0, new ListItem("Select Production Line", ""));

                // Disable inactive lines visually
                foreach (ListItem item in ddlEditProductionLine.Items)
                {
                    if (item.Value == "") continue; // skip placeholder
                    DataRow[] rows = dt.Select("ProductionLineId = " + item.Value);
                    if (rows.Length > 0 && !(bool)rows[0]["IsEnabled"])
                    {
                        item.Attributes["disabled"] = "disabled";
                        item.Text += " (Inactive)";
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert",
                    $"alert('Failed to load production lines: {ex.Message}');", true);
            }

            return dt;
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
            // Get all measurements from the class
            var measurements = Measurements.GetAll(measurementId);

            // bind data to gridview
            if (measurements.Count > 0)
            {
                gridViewMeasurments.DataSource = measurements;
                gridViewMeasurments.DataBind();
            }
            else
            {
                // Show "No Data Found" row
                gridViewMeasurments.DataSource = new List<Measurements>();
                gridViewMeasurments.DataBind();
            }
        }

        // Done:
        // Show USers name and Production Line name in grid as columns
        // ONly show Edit/Delete buttons on rows you can edit
        // spMeasurement_List > REFACTOR - Single SP to populate
        // Tell the user the ID of the record that was successfully INSERTED (No extra DB calls)
        // Ability to remove a production line selection from the dropdownlist of production lines
        // Use UpdatePanel control to improve UI experience - BEWARE
        // Create ProductionLine class with properties and methods to make working with them easier and more intuative (HINT: Encapsulation)

        // TODO: |Object powered gridview - Bind a list of Measurement objects to the gridview instead of a datatable
        // do the same with measurements
        protected void gridViewMeasurments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            { 
                if (e.CommandName.Equals("EditMeasurement"))
                {
                    int rowIndex = Convert.ToInt32(e.CommandArgument);
                    int measurementId = Convert.ToInt32(gridViewMeasurments.DataKeys[rowIndex].Value);
                    string currentUserId = Context.User.Identity.GetUserId();

                    using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("spMeasurements_list", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MeasurementId", measurementId);
                            con.Open();
                            SqlDataReader reader = cmd.ExecuteReader();

                            if (reader.Read())
                            {
                                // Fill modal fields
                                hfEditMeasurementId.Value = measurementId.ToString();
                                txtEditTemperature.Text = reader["Temperature"].ToString();
                                txtEditHumidity.Text = reader["Humidity"].ToString();
                                txtEditWeight.Text = reader["Weight"].ToString();
                                txtEditWidth.Text = reader["Width"].ToString();
                                txtEditLength.Text = reader["Length"].ToString();
                                txtEditDepth.Text = reader["Depth"].ToString();
                                chkEditPassFail.Checked = Convert.ToBoolean(reader["PassFail"]);

                                string prodLineId = reader["ProductionLineId"].ToString();
                                // Load dropdowns and get DataTable
                                DataTable dt = LoadProductionLines();

                                // Select current production line (even if inactive)
                                if (!string.IsNullOrEmpty(prodLineId) && ddlEditProductionLine.Items.FindByValue(prodLineId) != null)
                                {
                                    ddlEditProductionLine.SelectedValue = prodLineId;
                                }
                                else
                                {
                                    ddlEditProductionLine.SelectedIndex = 0;
                                }

                                // Disable inactive lines visually
                                foreach (ListItem item in ddlEditProductionLine.Items)
                                {
                                    if (item.Value == "") continue; // skip placeholder
                                    DataRow[] rows = dt.Select("ProductionLineId = " + item.Value);
                                    if (rows.Length > 0 && !(bool)rows[0]["IsEnabled"])
                                    {
                                        item.Attributes["disabled"] = "disabled";
                                        item.Text += " (Inactive)";
                                    }
                                }
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(this.GetType(), "NotFoundAlert",
                                    "alert('Measurement not found.');", true);
                                return;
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

        protected void gridViewMeasurments_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get current logged-in user ID
                string currentUserId = Context.User.Identity.GetUserId();

                // Get CapturedBy value from the current data row
                string capturedBy = DataBinder.Eval(e.Row.DataItem, "CapturedBy")?.ToString();

                // Find the Edit and Delete buttons in this row
                ImageButton btnEdit = (ImageButton)e.Row.FindControl("editButton");
                ImageButton btnDelete = (ImageButton)e.Row.FindControl("deleteButton");

                // If this row doesn't belong to the current user, hide Edit and Delete buttons
                if (!string.Equals(capturedBy, currentUserId, StringComparison.OrdinalIgnoreCase))
                {
                    if (btnEdit != null) btnEdit.Visible = false;
                    if (btnDelete != null) btnDelete.Visible = false;
                }

                var measurement = (Measurements)e.Row.DataItem;
                if (!measurement.IsEnabled)
                {
                    e.Row.BackColor = System.Drawing.Color.LightGray; // disabled
                }
            }

            
        }



        // Deleting a measurement
        protected void gridViewMeasurments_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int measurementId = Convert.ToInt32(gridViewMeasurments.DataKeys[e.RowIndex].Value);
                string currentUserId = Context.User.Identity.GetUserId();

                Measurements m = new Measurements(measurementId);

                bool success = m.Delete(currentUserId);

                if (success)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "alert('Measurement deleted successfully!');", true);


                    PopulateGridView();
                    LoadMeasurementStatistics();
                    upDashboard.Update(); // refresh dashboard panel
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert",
                        "alert('Failed to delete record.');", true);
                }

                
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    $"alert('Error: {ex.Message}');", true);
            }
        }

        // Edit Measurements
        // Save changes from the Edit Measurement modal
        protected void btnSaveEdit_Click(object sender, EventArgs e)
        {
            try
            {
                int measurementId = Convert.ToInt32(hfEditMeasurementId.Value); // get ID
                Measurements m = new Measurements(measurementId);

                m.CapturedBy = Context.User.Identity.GetUserId();
                m.Temperature = decimal.Parse(txtEditTemperature.Text);
                m.Humidity = decimal.Parse(txtEditHumidity.Text);
                m.Weight = decimal.Parse(txtEditWeight.Text);
                m.Width = decimal.Parse(txtEditWidth.Text);
                m.Length = decimal.Parse(txtEditLength.Text);
                m.Depth = decimal.Parse(txtEditDepth.Text);
                m.PassFail = chkEditPassFail.Checked;
                m.ProductionLineId = int.Parse(ddlEditProductionLine.SelectedValue);

                bool success = m.Save();

                string alertMsg = success ? "Measurement updated successfully!" : "Failed to update measurement.";
                ScriptManager.RegisterStartupScript(this, GetType(), "UpdateAlert",
                    $"alert('{alertMsg}');", true);

                // Refresh GridView and dashboard
                PopulateGridView();
                LoadMeasurementStatistics();
                upDashboard.Update();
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
                    ScriptManager.RegisterStartupScript(this, GetType(), "ValidationError",
                    "alert('Please fill in all fields and select a production line.');", true);
                    return;
                }

                Measurements m = new Measurements()
                {
                    // Get values
                    Temperature = decimal.Parse(txtAddTemperature.Text.Trim()),
                    Humidity = decimal.Parse(txtAddHumidity.Text.Trim()),
                    Weight = decimal.Parse(txtAddWeight.Text.Trim()),
                    Width = decimal.Parse(txtAddWidth.Text.Trim()),
                    Length = decimal.Parse(txtAddLength.Text.Trim()),
                    Depth = decimal.Parse(txtAddDepth.Text.Trim()),
                    PassFail = chkAddPassFail.Checked,
                    CapturedBy = Context.User.Identity.GetUserId(),
                    ProductionLineId = int.Parse(ddlAddProductionLine.SelectedValue)
                };

                bool success = m.Save();

                string alertMsg = success
                    ? $"Measurement added successfully! New Record ID: {m.MeasurementId}"
                    : "Failed to add measurement.";

                // Close modal if successful
                if (success)
                {
                    ClearAddModalFields();
                    ScriptManager.RegisterStartupScript(this, GetType(), "CloseAddModal",
                        "var addModal = bootstrap.Modal.getInstance(document.getElementById('addMeasurementModal')); if(addModal) addModal.hide();", true);

                    // Refresh
                    PopulateGridView();
                    LoadMeasurementStatistics();
                    upDashboard.Update();
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "SaveAlert",
                $"alert('{alertMsg}');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ExceptionAlert",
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

