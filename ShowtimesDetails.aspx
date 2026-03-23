<%@ Page Title="Showtime Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ShowtimesDetails.aspx.cs" Inherits="kumaricinemas.ShowtimesDetails" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3 class="mb-4"><i class="bi bi-clock-fill text-success"></i> Showtime Management</h3>
        <div class="row">
            <div class="col-md-4 d-flex">
                <div class="card shadow-sm w-100">
                    <div class="card-header bg-primary text-white">
                        <h5 class="mb-0"><i class="bi bi-plus-circle-fill"></i> <asp:Label ID="lblFormTitle" runat="server" Text="Add New Show" /></h5>
                    </div>
                    <div class="card-body">
                        <asp:HiddenField ID="hfShowID" runat="server" />
                        <div class="mb-3">
                            <label class="form-label">Movie</label>
                            <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlMovie" InitialValue="" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Hall</label>
                            <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlHall" InitialValue="" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Show Date</label>
                            <asp:TextBox ID="txtShowDate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtShowDate" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Show Time (e.g. 10:00 AM)</label>
                            <asp:TextBox ID="txtShowTime" runat="server" CssClass="form-control" MaxLength="20" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtShowTime" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Show Type</label>
                            <asp:TextBox ID="txtShowType" runat="server" CssClass="form-control" MaxLength="20" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtShowType" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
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
                        <h5 class="mb-0"><i class="bi bi-table"></i> All Shows</h5>
                    </div>
                    <div class="card-body">
                <div class="table-responsive">
                <asp:GridView ID="gvShows" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false"
                    AllowPaging="true" PageSize="10" OnRowCommand="gvShows_RowCommand" OnPageIndexChanging="gvShows_PageIndexChanging" DataKeyNames="SHOWID">
                    <Columns>
                        <asp:BoundField DataField="SHOWID" HeaderText="ID" />
                        <asp:BoundField DataField="MOVIETITLE" HeaderText="Movie" />
                        <asp:BoundField DataField="HALLNAME" HeaderText="Hall" />
                        <asp:BoundField DataField="HALLTYPE" HeaderText="Hall Type" />
                        <asp:BoundField DataField="HALLCAPACITY" HeaderText="Capacity" />
                        <asp:BoundField DataField="SHOWDATE" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="SHOWTIME" HeaderText="Time" />
                        <asp:BoundField DataField="SHOWTYPE" HeaderText="Type" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemStyle Wrap="false" />
                            <ItemTemplate>
                                <div class="d-flex gap-1">
                                    <asp:LinkButton runat="server" CommandName="EditShow" CommandArgument='<%# Eval("SHOWID") %>' CssClass="btn btn-sm btn-warning" CausesValidation="false">Edit</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="DeleteShow" CommandArgument='<%# Eval("SHOWID") %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('Delete this show?');" CausesValidation="false">Delete</asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate><p class="text-muted">No shows found.</p></EmptyDataTemplate>
                </asp:GridView>
                </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
