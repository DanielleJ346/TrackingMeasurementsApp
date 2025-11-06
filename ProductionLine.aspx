<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductionLine.aspx.cs" Inherits="TrackingMeasurementsApp.ProductionLine" UnobtrusiveValidationMode="None" %>

<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Production Line Dashboard</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1>Production Line Dashboard</h1>
        <p>This is where users can view and manage their production lines.</p>
                <!-- GridView Table for production Line -->
                <asp:GridView id="gridViewProductionLine" runat="server" AutoGenerateColumns="False" 
                    BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
                    CellPadding="3" ForeColor="Black" GridLines="Vertical"
                    ShowFooter="true" DataKeyNames="ProductionLineId" ShowHeaderWhenEmpty="true"
                    OnRowCommand="gridViewProductionLine_RowCommand"
                    OnRowDataBound="gridViewProductionLine_RowDataBound"
                    OnRowDeleting="gridViewProductionLine_RowDeleting" Width="566px"
                    UseAccessibleHeader="true"
                    EnableViewState="true"
                    >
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
                        <asp:BoundField DataField="ProductionLineId" HeaderText="ID" ReadOnly="true"/>

                        <asp:TemplateField HeaderText="Production Line Name">
                            <ItemTemplate>
                                <%# Eval("LineName") %>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtLineName" runat="server" CssClass="form-control"
                                    Text='<%# Bind("LineName") %>'></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:Label ID="lblIsEnabled" runat="server"
                                    Text='<%# (Convert.ToBoolean(Eval("IsEnabled")) ? "Enabled" : "Disabled") %>'
                                    ForeColor='<%# (Convert.ToBoolean(Eval("IsEnabled")) ? System.Drawing.Color.Green : System.Drawing.Color.Red) %>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField>
                            <ItemTemplate>
                                <%--<asp:ImageButton ID="editButton" runat="server" ImageUrl="~/Icon Images/edit-button.png" 
                                    CommandName="EditLine" CommandArgument='<%# Eval("ProductionLineId") %>' 
                                    ToolTip="Edit" Width="20px" Height="20px"/>--%>

                                <asp:LinkButton ID="editButton" runat="server" CommandName="EditLine" CommandArgument='<%# Eval("ProductionLineId") %>' CssClass="btn btn-link">
                                    <img src='<%# ResolveUrl("~/Icon Images/edit-button.png") %>' style="height:20px;width:20px;" />
                                </asp:LinkButton>



                                <asp:HiddenField ID="hfDeleteLineId" runat="server" />

                                <asp:ImageButton ID="deleteButton" runat="server" ImageUrl="~/Icon Images/delete-button.png" 
                                    CommandName="Delete" CommandArgument='<%# Eval("ProductionLineId") %>' 
                                    ToolTip="Delete" Width="20px" Height="20px"
                                    OnClientClick="return confirm('Are you sure you want to delete this record?');"/>
                            </ItemTemplate> 
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                <!-- Button to open Add modal for ProductionLine -->
                <button type="button" class="btn btn-primary mt-2 mb-2" data-bs-toggle="modal" data-bs-target="#addLineModal">
                    Add New Production Line
                </button>

                <!-- Edit Modal for Production Line -->
                <div class="modal fade" id="editLineModal" tabindex="-1" aria-labelledby="editLineModalLabel" aria-hidden="true">
                    <div class="modal-dialog modal-dialog-centered">
                        <div class="modal-content">
                            <div class="modal-header bg-primary text-white">
                                <h5 class="modal-title" id="editLineModalLabel">Edit Production Line</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                                <asp:HiddenField ID="hfEditLineId" runat="server" />

                                <div class="mb-2">
                                    <label for="txtEditLineName">Production Line Name</label>
                                    <asp:TextBox ID="txtEditLineName" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <asp:RequiredFieldValidator ID="rfvLineName" runat="server"
                                    ControlToValidate="txtEditLineName"
                                    ErrorMessage="Production line name is required."
                                    ForeColor="Red"
                                    Display="Dynamic" />

                                <div class="modal-footer">
                                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                                    <asp:Button ID="btnSaveEditLine" runat="server" CssClass="btn btn-success" Text="Save Changes" OnClick="btnSaveEditLine_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Add Production Line Modal -->
                <div class="modal fade" id="addLineModal" tabindex="-1" aria-labelledby="addLineModalLabel" aria-hidden="true">
                    <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header bg-primary text-white">
                        <h5 class="modal-title" id="addLineModalLabel">Add Production Line</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>

                        <div class="modal-body">
                        <asp:HiddenField ID="hfLineId" runat="server" />
                        <div class="mb-3">
                            <label for="txtAddLineName" class="form-label">Production Line Name</label>
                            <asp:TextBox ID="txtAddLineName" runat="server" CssClass="form-control" placeholder="Enter line name"></asp:TextBox>
                        </div>
                        </div>

                        <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                        <asp:Button ID="btnSaveAddLine" runat="server" CssClass="btn btn-success" Text="Save" OnClick="btnSaveAddLine_Click" />
                        </div>
                    </div>
                    </div>
                </div>

    </div>
</asp:Content>
