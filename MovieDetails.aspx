<%@ Page Title="Movie Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieDetails.aspx.cs" Inherits="kumaricinemas.MovieDetails" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3 class="mb-4"><i class="bi bi-camera-reels-fill text-danger"></i> Movie Management</h3>
        <div class="row">
            <div class="col-md-4 d-flex">
                <div class="card shadow-sm w-100">
                    <div class="card-header bg-primary text-white">
                        <h5 class="mb-0"><i class="bi bi-plus-circle-fill"></i> <asp:Label ID="lblFormTitle" runat="server" Text="Add New Movie" /></h5>
                    </div>
                    <div class="card-body">
                        <asp:HiddenField ID="hfMovieID" runat="server" />
                        <div class="mb-3">
                            <label class="form-label">Movie Title</label>
                            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="150" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Genre</label>
                            <asp:TextBox ID="txtGenre" runat="server" CssClass="form-control" MaxLength="50" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtGenre" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Duration (minutes)</label>
                            <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" TextMode="Number" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDuration" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Language</label>
                            <asp:TextBox ID="txtLanguage" runat="server" CssClass="form-control" MaxLength="50" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLanguage" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Release Date</label>
                            <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtReleaseDate" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Rating</label>
                            <asp:TextBox ID="txtRating" runat="server" CssClass="form-control" MaxLength="10" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Director</label>
                            <asp:TextBox ID="txtDirector" runat="server" CssClass="form-control" MaxLength="100" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDirector" CssClass="text-danger" ErrorMessage="Required" Display="Dynamic" />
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
                        <h5 class="mb-0"><i class="bi bi-table"></i> All Movies</h5>
                    </div>
                    <div class="card-body">
                <div class="table-responsive">
                <asp:GridView ID="gvMovies" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false"
                    AllowPaging="true" PageSize="10" OnRowCommand="gvMovies_RowCommand" OnPageIndexChanging="gvMovies_PageIndexChanging" DataKeyNames="MOVIEID">
                    <Columns>
                        <asp:BoundField DataField="MOVIEID" HeaderText="ID" />
                        <asp:BoundField DataField="MOVIETITLE" HeaderText="Title" />
                        <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                        <asp:BoundField DataField="DURATION" HeaderText="Duration" />
                        <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                        <asp:BoundField DataField="RELEASEDATE" HeaderText="Release Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="RATING" HeaderText="Rating" />
                        <asp:BoundField DataField="DIRECTOR" HeaderText="Director" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemStyle Wrap="false" />
                            <ItemTemplate>
                                <div class="d-flex gap-1">
                                    <asp:LinkButton runat="server" CommandName="EditMovie" CommandArgument='<%# Eval("MOVIEID") %>' CssClass="btn btn-sm btn-warning" CausesValidation="false">Edit</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="DeleteMovie" CommandArgument='<%# Eval("MOVIEID") %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('Delete this movie?');" CausesValidation="false">Delete</asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate><p class="text-muted">No movies found.</p></EmptyDataTemplate>
                </asp:GridView>
                </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
