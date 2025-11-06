<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="TrackingMeasurementsApp.Dashboard" %>

<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Measurement Dashboard</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1>Measurement Dashboard</h1>
        <p>This is where users can view and manage their measurements.</p>

        <asp:UpdatePanel ID="upDashboard" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <!-- Gridview table for statistics -->
                <asp:GridView ID="gridViewStats" runat="server" AutoGenerateColumns="False" 
                    BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
                    CellPadding="3" ForeColor="Black" GridLines="Vertical" Width="1097px">
                    <AlternatingRowStyle BackColor="#CCCCCC" />
                    <Columns>
                        <asp:BoundField DataField="Metric" HeaderText="Metric" />
                        <asp:BoundField DataField="Highest" HeaderText="Highest" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Lowest" HeaderText="Lowest" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Variance" HeaderText="Variance" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Mean" HeaderText="Mean" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="SumTotal" HeaderText="Sum" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="StdDev" HeaderText="Std. Dev" DataFormatString="{0:N2}" />
                    </Columns>
                    <FooterStyle BackColor="#CCCCCC" />
                    <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                    <SortedAscendingHeaderStyle BackColor="#808080" />
                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                    <SortedDescendingHeaderStyle BackColor="#383838" />
                </asp:GridView>

                <div class="m-5"></div>

                <!-- GridView Table for measurements -->
                <asp:GridView id="gridViewMeasurments" runat="server" AutoGenerateColumns="False" 
                    BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
                    CellPadding="3" ForeColor="Black" GridLines="Vertical"
                    ShowFooter="true" DataKeyNames="MeasurementId" ShowHeaderWhenEmpty="true"
                    OnRowCommand ="gridViewMeasurments_RowCommand"
                    OnRowDataBound="gridViewMeasurments_RowDataBound"
                    OnRowDeleting="gridViewMeasurments_RowDeleting" Width="1098px">
                    <AlternatingRowStyle BackColor="#CCCCCC" />

                    <FooterStyle BackColor="#CCCCCC" />
                    <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                    <SortedAscendingHeaderStyle BackColor="#808080" />
                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                    <SortedDescendingHeaderStyle BackColor="#383838" />

                    <Columns>
                        <asp:BoundField DataField="MeasurementId" HeaderText="ID" ReadOnly="true"/>
                        <asp:TemplateField HeaderText="Temperature (°C)">
                            <ItemTemplate>
                                <%# Eval("Temperature") %>
                            </ItemTemplate>
        
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Humidity">
                            <ItemTemplate>
                                <%# Eval("Humidity") %>
                            </ItemTemplate>
        
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Weight (g)">
                            <ItemTemplate>
                                <%# Eval("Weight") %>
                            </ItemTemplate>
        
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Width (cm)">
                            <ItemTemplate>
                                <%# Eval("Width") %>
                            </ItemTemplate>
        
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Length (cm)">
                            <ItemTemplate>
                                <%# Eval("Length") %>
                            </ItemTemplate>
        
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Depth (cm)">
                            <ItemTemplate>
                                <%# Eval("Depth") %>
                            </ItemTemplate>
        
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Pass/Fail">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("PassFail")) ? "Pass" : "Fail" %>
                            </ItemTemplate>
        
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Production Line">
                            <ItemTemplate>
                                <asp:Label ID="lblProductionLine" runat="server"
                                    Text='<%# Eval("ProductionLineName") %>'
                                    ForeColor='<%# Convert.ToBoolean(Eval("IsEnabled")) ? System.Drawing.Color.Green : System.Drawing.Color.Red %>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="CapturedByName" HeaderText="Captured By" />

                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="editButton" runat="server" ImageUrl="~/Icon Images/edit-button.png" 
                                    CommandArgument="<%# Container.DataItemIndex %>" CommandName="EditMeasurement" 
                                    ToolTip="Edit" Width="20px" Height="20px"/>

                                <asp:HiddenField ID="hfDeleteMeasurementId" runat="server" />

                                <asp:ImageButton ID="deleteButton" runat="server" ImageUrl="~/Icon Images/delete-button.png" 
                                    CommandName="Delete" CommandArgument='<%# Eval("MeasurementId") %>' 
                                    ToolTip="Delete" Width="20px" Height="20px"
                                    OnClientClick="return confirm('Are you sure you want to delete this record?');"/>
                            </ItemTemplate> 
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                    <!-- Button to open Add modal for Measurements -->
                    <button type="button" class="btn btn-primary mt-2 mb-2" data-bs-toggle="modal" data-bs-target="#addMeasurementModal">
                        Add New Measurement
                    </button>

                <!-- Edit Modal for Measurements -->
                <div class="modal fade" id="editMeasurementModal" tabindex="-1" aria-labelledby="editMeasurementModalLabel" aria-hidden="true">
                    <div class="modal-dialog modal-dialog-centered">
                        <div class="modal-content">
                            <div class="modal-header bg-primary text-white">
                            <h5 class="modal-title" id="editMeasurementModalLabel">Edit Measurement</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                            <asp:HiddenField ID="hfEditMeasurementId" runat="server" />

                            <div class="mb-2">
                                <label for="txtEditTemperature">Temperature</label>
                                <asp:TextBox ID="txtEditTemperature" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="mb-2">
                                <label for="txtEditHumidity">Humidity</label>
                                <asp:TextBox ID="txtEditHumidity" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="mb-2">
                                <label for="txtEditWeight">Weight</label>
                                <asp:TextBox ID="txtEditWeight" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="mb-2">
                                <label for="txtEditWidth">Width</label>
                                <asp:TextBox ID="txtEditWidth" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="mb-2">
                                <label for="txtEditLength">Length</label>
                                <asp:TextBox ID="txtEditLength" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="mb-2">
                                <label for="txtEditDepth">Depth</label>
                                <asp:TextBox ID="txtEditDepth" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="mb-2">
                                <label for="chkEditPassFail">Pass / Fail</label><br />
                                <asp:CheckBox ID="chkEditPassFail" runat="server" />
                            </div>

                            <div class="mb-2">
                                <label for="ddlEditProductionLine">Production Line</label>
                                <asp:DropDownList ID="ddlEditProductionLine" runat="server" CssClass="form-select" />
                            </div>
                            </div>

                            <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnSaveEdit" runat="server" CssClass="btn btn-success" Text="Save Changes" OnClick="btnSaveEdit_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>

            <triggers>
                <asp:AsyncPostBackTrigger ControlID="btnSaveAdd" EventName="Click" />
<%--                <asp:AsyncPostBackTrigger ControlID="btnSaveEdit" EventName="Click" />--%>
                <asp:PostBackTrigger ControlID="btnSaveEdit" />
            </triggers>
        </asp:UpdatePanel>
            <!-- Add measurement Modal -->
            <div class="modal fade" id="addMeasurementModal" tabindex="-1" aria-labelledby="addMeasurementModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header bg-primary text-white">
                    <h5 class="modal-title" id="addMeasurementModalLabel">Add Measurement</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                    <asp:HiddenField ID="HiddenField1" runat="server" />

                    <div class="mb-2">
                        <label for="txtAddTemperature">Temperature</label>
                        <asp:TextBox ID="txtAddTemperature" runat="server" CssClass="form-control"></asp:TextBox>
                        <div class="valid-feedback">Valid.</div>
                        <div class="invalid-feedback">Please fill out this field.</div>
                    </div>

                    <div class="mb-2">
                        <label for="txtAddHumidity">Humidity</label>
                        <asp:TextBox ID="txtAddHumidity" runat="server" CssClass="form-control"></asp:TextBox>
                        <div class="valid-feedback">Valid.</div>
                        <div class="invalid-feedback">Please fill out this field.</div>
                    </div>

                    <div class="mb-2">
                        <label for="txtAddWeight">Weight</label>
                        <asp:TextBox ID="txtAddWeight" runat="server" CssClass="form-control"></asp:TextBox>
                        <div class="valid-feedback">Valid.</div>
                        <div class="invalid-feedback">Please fill out this field.</div>
                    </div>

                    <div class="mb-2">
                        <label for="txtAddWidth">Width</label>
                        <asp:TextBox ID="txtAddWidth" runat="server" CssClass="form-control"></asp:TextBox>
                        <div class="valid-feedback">Valid.</div>
                        <div class="invalid-feedback">Please fill out this field.</div>
                    </div>

                    <div class="mb-2">
                        <label for="txtAddLength">Length</label>
                        <asp:TextBox ID="txtAddLength" runat="server" CssClass="form-control"></asp:TextBox>
                        <div class="valid-feedback">Valid.</div>
                        <div class="invalid-feedback">Please fill out this field.</div>
                    </div>

                    <div class="mb-2">
                        <label for="txtAddDepth">Depth</label>
                        <asp:TextBox ID="txtAddDepth" runat="server" CssClass="form-control"></asp:TextBox>
                        <div class="valid-feedback">Valid.</div>
                        <div class="invalid-feedback">Please fill out this field.</div>
                    </div>

                    <div class="mb-2">
                        <label for="chkAddPassFail">Pass / Fail</label><br />
                        <asp:CheckBox ID="chkAddPassFail" runat="server" />
                    </div>

                    <div class="mb-2">
                        <label for="ddlAddProductionLine">Production Line</label>
                        <asp:DropDownList 
                            ID="ddlAddProductionLine" 
                            runat="server" 
                            CssClass="form-select">
                        </asp:DropDownList>
                        </div>
                    </div>

                    <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveAdd" runat="server" CssClass="btn btn-success" Text="Save" OnClick="btnSaveAdd_Click" />
                    </div>
                </div>
                </div>
            </div>

    </div> 
</asp:Content>
 

