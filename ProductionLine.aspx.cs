using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TrackingMeasurementsApp
{
    public partial class ProductionLine : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateGridViewProduction();
            }
        }

        private void ShowModalMessage(string title, string message, string headerClass)
        {
            string script = $@"
            var modalTitle = document.getElementById('confirmDeleteModalLabel');
            modalTitle.textContent = '{title}';
            modalTitle.parentElement.className = 'modal-header text-white {headerClass}';
            document.querySelector('#confirmDeleteModal .modal-body').textContent = '{message}';
            var myModal = new bootstrap.Modal(document.getElementById('confirmDeleteModal'));
            myModal.show();";

            ClientScript.RegisterStartupScript(this.GetType(), "ShowMessageModal", script, true);
        }

        void PopulateGridViewProduction(int? productionLineId = null)
        {
            DataTable dtbl2 = new DataTable();
            using (SqlConnection sqlCon = new SqlConnection(SiteConfig.ConnectionString))
            {
                sqlCon.Open();
                using (SqlCommand cmd = new SqlCommand("spProductionLine_list", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (productionLineId.HasValue)
                        cmd.Parameters.AddWithValue("@ProductionLineId", productionLineId.Value);
                    else
                        cmd.Parameters.AddWithValue("@ProductionLineId", DBNull.Value);

                    SqlDataAdapter sqlDa = new SqlDataAdapter(cmd);
                    sqlDa.Fill(dtbl2);

                    System.Diagnostics.Debug.WriteLine("Rows returned: " + dtbl2.Rows.Count);
                }
            }

            if (dtbl2.Rows.Count > 0)
            {
                gridViewProductionLine.DataSource = dtbl2;
                gridViewProductionLine.DataBind();
            }
            else
            {
                dtbl2.Rows.Add(dtbl2.NewRow());
                gridViewProductionLine.DataSource = dtbl2;
                gridViewProductionLine.DataBind();
                gridViewProductionLine.Rows[0].Cells.Clear();
                gridViewProductionLine.Rows[0].Cells.Add(new TableCell());
                gridViewProductionLine.Rows[0].Cells[0].ColumnSpan = dtbl2.Columns.Count;
                gridViewProductionLine.Rows[0].Cells[0].Text = "No Data Found";
                gridViewProductionLine.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
            }
        }


        protected void gridViewProductionLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("EditLine"))
            {
                int productionLineId = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("spProductionLine_list", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProductionLineId", productionLineId);

                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // Fill modal fields
                            hfEditLineId.Value = reader["ProductionLineId"].ToString();
                            txtEditLineName.Text = reader["LineName"].ToString();
                        }
                        con.Close();
                    }
                }

                // Open the modal on the client side
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowEditModal",
                    "var editModal = new bootstrap.Modal(document.getElementById('editLineModal')); editModal.show();", true);
            }
        }


        // Edit Production Line
        protected void btnSaveEditLine_Click(object sender, EventArgs e)
        {
            int productionLineId = Convert.ToInt32(hfEditLineId.Value);
            string lineName = txtEditLineName.Text.Trim();

            if (string.IsNullOrEmpty(lineName))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "AlertEmpty",
                    "alert('Please enter a Production Line Name.');", true);
                return;
            }

            using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spProductionLine_update", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductionLineId", productionLineId);
                    cmd.Parameters.AddWithValue("@LineName", lineName);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rowsAffected > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "HideModal",
                            "var modal = bootstrap.Modal.getInstance(document.getElementById('editLineModal')); if(modal) modal.hide(); alert('Production line updated successfully!');", true);
                        PopulateGridViewProduction();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ErrorAlert",
                            "alert('Failed to update Production Line.');", true);
                    }
                }
            }
        }


        // Save button in the add new production Line modal
        protected void btnSaveAddLine_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtAddLineName.Text))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "ValidationError",
                        "alert('Please enter a production line name.');", true);
                    return;
                }

                using (SqlConnection sqlCon = new SqlConnection(SiteConfig.ConnectionString))
                {
                    sqlCon.Open();

                    using (SqlCommand cmd = new SqlCommand("spProductionLine_insert", sqlCon))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@LineName", txtAddLineName.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            PopulateGridViewProduction();

                            // Clear field
                            txtAddLineName.Text = string.Empty;

                            // Close modal via client script
                            string closeModalScript = "var addModal = bootstrap.Modal.getInstance(document.getElementById('addLineModal')); if(addModal) addModal.hide();";
                            ClientScript.RegisterStartupScript(this.GetType(), "CloseAddLineModal", closeModalScript, true);

                            // Success alert
                            ClientScript.RegisterStartupScript(this.GetType(), "SuccessAlert",
                                "alert('Production line added successfully!');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert",
                                "alert('Failed to add production line.');", true);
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

        // Deleting a production Line
        protected void gridViewProductionLine_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int productionLineId = Convert.ToInt32(gridViewProductionLine.DataKeys[e.RowIndex].Value);
            bool success = false;
            string errorMessage = "";

            using (SqlConnection con = new SqlConnection(SiteConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("spProductionLine_delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductionLineId", productionLineId);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        success = true;
                    }
                    catch (SqlException ex)
                    {
                        // This catches the RAISERROR message from your stored procedure
                        errorMessage = ex.Message;
                    }
                }
            }

            if (success)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Production Line deleted successfully!');", true);
                PopulateGridViewProduction(); // Refresh table
            }
            else
            {
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{errorMessage.Replace("'", "\\'")}');", true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error deleting Production Line.');", true);
                }
            }
        }

    }
}