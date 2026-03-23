<%@ Page Title="Ticket Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="kumaricinemas.TicketDetails" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3 class="mb-4"><i class="bi bi-ticket-perforated-fill text-warning"></i> Ticket Management</h3>
        <div class="row">
            <div class="col-md-4 d-flex">
                <div class="card shadow-sm w-100">
                    <div class="card-header bg-primary text-white">
                        <h5 class="mb-0"><i class="bi bi-plus-circle-fill"></i> <asp:Label ID="lblFormTitle" runat="server" Text="Add New Ticket" /></h5>
                    </div>
                    <div class="card-body">
                        <asp:HiddenField ID="hfTicketID" runat="server" />
                        <div class="mb-3">
                            <label class="form-label">Booking</label>
                            <asp:DropDownList ID="ddlBooking" runat="server" CssClass="form-select" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlBooking" InitialValue="" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Show</label>
                            <asp:DropDownList ID="ddlShow" runat="server" CssClass="form-select" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlShow" InitialValue="" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Seat</label>
                            <asp:DropDownList ID="ddlSeat" runat="server" CssClass="form-select" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlSeat" InitialValue="" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Pricing</label>
                            <asp:DropDownList ID="ddlPricing" runat="server" CssClass="form-select" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlPricing" InitialValue="" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Payment Type</label>
                            <asp:TextBox ID="txtPaymentType" runat="server" CssClass="form-control" MaxLength="20" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPaymentType" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Ticket Type</label>
                            <asp:TextBox ID="txtTicketType" runat="server" CssClass="form-control" MaxLength="20" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTicketType" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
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
                        <h5 class="mb-0"><i class="bi bi-table"></i> All Tickets</h5>
                    </div>
                    <div class="card-body">
                    <div class="table-responsive">
                <asp:GridView ID="gvTickets" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false"
                    AllowPaging="true" PageSize="10" OnRowCommand="gvTickets_RowCommand" OnPageIndexChanging="gvTickets_PageIndexChanging" DataKeyNames="TICKETID">
                    <Columns>
                        <asp:BoundField DataField="TICKETID" HeaderText="ID" />
                        <asp:BoundField DataField="BOOKINGID" HeaderText="Booking" />
                        <asp:BoundField DataField="MOVIETITLE" HeaderText="Movie" />
                        <asp:BoundField DataField="SEATINFO" HeaderText="Seat" />
                        <asp:BoundField DataField="PAYMENTTYPE" HeaderText="Payment" />
                        <asp:BoundField DataField="TICKETTYPE" HeaderText="Type" />
                        <asp:BoundField DataField="BASEPRICE" HeaderText="Price (Rs.)" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="EditTicket" CommandArgument='<%# Eval("TICKETID") %>' CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="DeleteTicket" CommandArgument='<%# Eval("TICKETID") %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('Delete this ticket?');" CausesValidation="false">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate><p class="text-muted">No tickets found.</p></EmptyDataTemplate>
                </asp:GridView>
                    </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
