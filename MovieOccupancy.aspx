<%@ Page Title="Movie Occupancy" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieOccupancy.aspx.cs" Inherits="kumaricinemas.MovieOccupancy" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3>Top 3 Theaters by Movie Occupancy</h3>
        <div class="row mb-3">
            <div class="col-md-4">
                <label class="form-label">Select Movie</label>
                <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-2 d-flex align-items-end">
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" CausesValidation="false" />
            </div>
        </div>
        <asp:Label ID="lblResult" runat="server" Visible="false" CssClass="alert alert-info d-block mb-3" />
        <asp:GridView ID="gvOccupancy" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField DataField="RANK" HeaderText="Rank" />
                <asp:BoundField DataField="THEATERNAME" HeaderText="Theater" />
                <asp:BoundField DataField="CITY" HeaderText="City" />
                <asp:BoundField DataField="HALLNAME" HeaderText="Hall" />
                <asp:BoundField DataField="HALLCAPACITY" HeaderText="Capacity" />
                <asp:BoundField DataField="TICKETSSOLD" HeaderText="Tickets Sold" />
                <asp:BoundField DataField="OCCUPANCYPCT" HeaderText="Occupancy %" />
            </Columns>
            <EmptyDataTemplate><p class="text-muted">No data to display.</p></EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:Content>
