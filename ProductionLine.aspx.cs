using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.EntitySql;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TrackingMeasurementsApp
{
    public partial class ProductionLine : System.Web.UI.Page
    {

        #region ViewState Objects

        /// <summary>
        /// The current object in ViewState
        /// </summary>
        internal ProductionLine_class currentEntry
        {
            get { return (ViewState["ProductionLineInstance"] == null ? new ProductionLine_class() : (ProductionLine_class)ViewState["ProductionLineInstance"]); }
            set { ViewState["ProductionLineInstance"] = value; }
        }

        #endregion ViewState Objects

        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!IsPostBack)
            //{
            //    PopulateGridViewProduction();
            //}
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateGridViewProduction();
            }
        }


        void PopulateGridViewProduction(int? productionLineId = null)
        {
            System.Diagnostics.Debug.WriteLine("PopulateGridViewProduction() called");

            var lines = ProductionLine_class.GetAll(productionLineId);

            if (lines.Count > 0)
            {
                gridViewProductionLine.DataSource = lines;
                gridViewProductionLine.DataBind();
            }
            else
            {
                gridViewProductionLine.DataSource = new List<ProductionLine_class>();
                gridViewProductionLine.DataBind();
            }
        }


        protected void gridViewProductionLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                bool isEnabled = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsEnabled"));
                if (!isEnabled)
                {
                    e.Row.BackColor = System.Drawing.Color.LightGray;
                }
            }
        }


        protected void gridViewProductionLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("EditLine"))
            {
                System.Diagnostics.Debug.WriteLine($"RowCommand triggered: {e.CommandName}");

                ScriptManager.RegisterStartupScript(this, this.GetType(), "DebugAlert", "alert('RowCommand triggered!');", true);
                
                currentEntry = new ProductionLine_class(Convert.ToInt32(e.CommandArgument));
                txtEditLineName.Text = currentEntry.LineName;

                hfEditLineId.Value = currentEntry.ProductionLineId.ToString();

                // Show the modal
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowEditModal",
                "var myModal = new bootstrap.Modal(document.getElementById('editLineModal')); myModal.show();", true);


            }
        }


        // Edit Production Line
        protected void btnSaveEditLine_Click(object sender, EventArgs e)
        {
            try
            {
                currentEntry.LineName = txtEditLineName.Text.Trim();
                if (currentEntry.Save())
                {
                    // Close modal and show success alert
                    string script = @"
                        var editModal = bootstrap.Modal.getInstance(document.getElementById('editLineModal'));
                        if(editModal) editModal.hide();
                        alert('Production line updated successfully!');
                    ";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseEditLineModal", script, true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ErrorAlert",
                        "alert('Failed to save production line.');", true);
                }

                System.Diagnostics.Debug.WriteLine(">>> RowCommand reached!");

                PopulateGridViewProduction();
                //upProduction.Update();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ExceptionAlert",
                    $"alert('An error occurred: {ex.Message}');", true);
            }
        }

        private ProductionLine_class CreateNewProductionLine()
        {
            return new ProductionLine_class
            {
                LineName = txtAddLineName.Text.Trim()
            };
        }

        // Save button in the add new production Line modal
        protected void btnSaveAddLine_Click(object sender, EventArgs e)
        {
            try
            {
                // Trim the input and check for empty
                string lineName = txtAddLineName.Text.Trim();

                if (string.IsNullOrWhiteSpace(lineName))
                {
                    // Show alert if the name is empty
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ValidationError",
                        "alert('Production line name cannot be empty.');", true);
                    return;
                }

                ProductionLine_class newLine = new ProductionLine_class
                {
                    LineName = lineName
                };

                if (newLine.Save())
                {
                    PopulateGridViewProduction();
                    //upProduction.Update();

                    // Clear field
                    txtAddLineName.Text = string.Empty;

                    // Close modal via client script
                    string closeModalScript = "var addModal = bootstrap.Modal.getInstance(document.getElementById('addLineModal')); if(addModal) addModal.hide();";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseAddLineModal", closeModalScript, true);

                    // Success alert
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SuccessAlert",
                        "alert('Production line added successfully!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ErrorAlert",
                        "alert('Failed to add production line.');", true);
                }   
            }
            catch (ValidationException ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ValidationError",
                    $"alert('Validation error: {ex.Message}');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ExceptionAlert",
                    $"alert('An error occurred: {ex.Message}');", true);
            }
        }

        private void ValidatePagePostback()
        {
            if (!Page.IsValid)
                throw new ValidationException("Invalid postback.");
        }

        // Disabling a production Line
        protected void gridViewProductionLine_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int productionLineId = Convert.ToInt32(gridViewProductionLine.DataKeys[e.RowIndex].Value);
            bool success = false;

            try
            {
                ProductionLine_class line = new ProductionLine_class(productionLineId);

                success = line.Disable();

                if (success)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Production Line set to disabled successfully!');", true);
                    PopulateGridViewProduction(); // Refresh table
                    //upProduction.Update();
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Failed to disable Production Line.');", true);
                }
            }
            catch (SqlException ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                $"alert('Error: {ex.Message}');", true);
            }
        }
    }
}