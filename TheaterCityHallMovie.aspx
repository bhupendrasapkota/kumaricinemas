<%@ Page Title="Theater City Hall Movies" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallMovie.aspx.cs" Inherits="kumaricinemas.TheaterCityHallMovie" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3>Movies at Theater City Hall</h3>
        <div class="row mb-3">
            <div class="col-md-4">
                <label class="form-label">Select Theater City Hall</label>
                <asp:DropDownList ID="ddlTCH" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-2 d-flex align-items-end">
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" CausesValidation="false" />
            </div>
        </div>
        <asp:Label ID="lblResult" runat="server" Visible="false" CssClass="alert alert-info d-block mb-3" />
        <asp:GridView ID="gvTCHMovies" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false"
            AllowPaging="true" PageSize="10" OnPageIndexChanging="gvTCHMovies_PageIndexChanging">
            <Columns>
                <asp:BoundField DataField="MOVIETITLE" HeaderText="Movie" />
                <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                <asp:BoundField DataField="DURATION" HeaderText="Duration (min)" />
                <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                <asp:BoundField DataField="HALLNAME" HeaderText="Hall" />
                <asp:BoundField DataField="HALLCAPACITY" HeaderText="Capacity" />
                <asp:BoundField DataField="SHOWDATE" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField DataField="SHOWTIME" HeaderText="Time" />
            </Columns>
            <EmptyDataTemplate><p class="text-muted">No shows to display.</p></EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:Content>
