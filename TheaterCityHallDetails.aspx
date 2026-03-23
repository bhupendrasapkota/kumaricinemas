<%@ Page Title="Theater City Hall Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallDetails.aspx.cs" Inherits="kumaricinemas.TheaterCityHallDetails" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3 class="mb-4"><i class="bi bi-building-fill text-info"></i> Theater City Hall Management</h3>
        <div class="row">
            <div class="col-md-4 d-flex">
                <div class="card shadow-sm w-100">
                    <div class="card-header bg-primary text-white">
                        <h5 class="mb-0"><i class="bi bi-plus-circle-fill"></i> <asp:Label ID="lblFormTitle" runat="server" Text="Add New City Hall" /></h5>
                    </div>
                    <div class="card-body">
                        <asp:HiddenField ID="hfTCHID" runat="server" />
                        <div class="mb-3">
                            <label class="form-label">City Hall Name</label>
                            <asp:TextBox ID="txtCityHallName" runat="server" CssClass="form-control" MaxLength="100" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCityHallName" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">City</label>
                            <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" MaxLength="50" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCity" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Theater</label>
                            <asp:DropDownList ID="ddlTheater" runat="server" CssClass="form-select" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlTheater" InitialValue="" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary me-2" OnClick="btnSave_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click" CausesValidation="false" />
                        <div class="mt-3">
                            <asp:Label ID="lblStatus" runat="server" Visible="false" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-8 d-flex">
                <div class="card shadow-sm w-100">
                    <div class="card-header bg-dark text-white">
                        <h5 class="mb-0"><i class="bi bi-table"></i> All Theater City Halls</h5>
                    </div>
                    <div class="card-body">
                    <div class="table-responsive">
                <asp:GridView ID="gvTCH" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false"
                    AllowPaging="true" PageSize="10" OnRowCommand="gvTCH_RowCommand" OnPageIndexChanging="gvTCH_PageIndexChanging" DataKeyNames="THEATERCITYHALLID">
                    <Columns>
                        <asp:BoundField DataField="THEATERCITYHALLID" HeaderText="ID" />
                        <asp:BoundField DataField="THEATERNAME" HeaderText="Theater" />
                        <asp:BoundField DataField="CITYHALLNAME" HeaderText="City Hall" />
                        <asp:BoundField DataField="CITY" HeaderText="City" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="EditTCH" CommandArgument='<%# Eval("THEATERCITYHALLID") %>' CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="DeleteTCH" CommandArgument='<%# Eval("THEATERCITYHALLID") %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('Delete this city hall?');" CausesValidation="false">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate><p class="text-muted">No theater city halls found.</p></EmptyDataTemplate>
                </asp:GridView>
                    </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
