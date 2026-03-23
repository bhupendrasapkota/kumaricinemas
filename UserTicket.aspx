<%@ Page Title="User Tickets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs" Inherits="kumaricinemas.UserTicket" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3>User Ticket History (Last 6 Months)</h3>
        <div class="row mb-3">
            <div class="col-md-4">
                <label class="form-label">Select User</label>
                <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-2 d-flex align-items-end">
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" CausesValidation="false" />
            </div>
        </div>
        <asp:Label ID="lblResult" runat="server" Visible="false" CssClass="alert alert-info d-block mb-3" />
        <asp:GridView ID="gvUserTickets" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false"
            AllowPaging="true" PageSize="10" OnPageIndexChanging="gvUserTickets_PageIndexChanging">
            <Columns>
                <asp:BoundField DataField="TICKETID" HeaderText="Ticket ID" />
                <asp:BoundField DataField="BOOKINGID" HeaderText="Booking" />
                <asp:BoundField DataField="MOVIETITLE" HeaderText="Movie" />
                <asp:BoundField DataField="HALLNAME" HeaderText="Hall" />
                <asp:BoundField DataField="THEATERNAME" HeaderText="Theater" />
                <asp:BoundField DataField="CITY" HeaderText="City" />
                <asp:BoundField DataField="SEATINFO" HeaderText="Seat" />
                <asp:BoundField DataField="SHOWDATE" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField DataField="SHOWTIME" HeaderText="Time" />
                <asp:BoundField DataField="PAYMENTTYPE" HeaderText="Payment" />
                <asp:BoundField DataField="TICKETTYPE" HeaderText="Type" />
                <asp:BoundField DataField="BASEPRICE" HeaderText="Price (Rs.)" />
            </Columns>
            <EmptyDataTemplate><p class="text-muted">No tickets to display.</p></EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:Content>
