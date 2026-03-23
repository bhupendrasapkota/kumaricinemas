<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="kumaricinemas.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <div class="py-4">
            <h2 id="title"><i class="bi bi-telephone-fill text-primary"></i> Contact Us</h2>
            <hr />
            <div class="row">
                <div class="col-md-6">
                    <div class="card mb-3">
                        <div class="card-body">
                            <h5><i class="bi bi-geo-alt-fill text-danger"></i> Head Office</h5>
                            <address>
                                Kumari Cinemas Pvt. Ltd.<br />
                                Durbar Marg, Kathmandu 44600<br />
                                Nepal
                            </address>
                        </div>
                    </div>
                    <div class="card mb-3">
                        <div class="card-body">
                            <h5><i class="bi bi-phone-fill text-success"></i> Phone</h5>
                            <p>+977-01-4123456</p>
                        </div>
                    </div>
                    <div class="card mb-3">
                        <div class="card-body">
                            <h5><i class="bi bi-clock-fill text-warning"></i> Office Hours</h5>
                            <p>Sunday - Friday: 10:00 AM - 6:00 PM<br />Saturday: Closed</p>
                        </div>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="card mb-3">
                        <div class="card-body">
                            <h5><i class="bi bi-envelope-fill text-primary"></i> Email</h5>
                            <p>
                                General: info@kumaricinemas.com.np<br />
                                Support: support@kumaricinemas.com.np<br />
                                Marketing: marketing@kumaricinemas.com.np
                            </p>
                        </div>
                    </div>
                    <div class="card mb-3">
                        <div class="card-body">
                            <h5><i class="bi bi-globe text-info"></i> Connect With Us</h5>
                            <p>
                                <i class="bi bi-facebook"></i> /KumariCinemas<br />
                                <i class="bi bi-instagram"></i> @kumaricinemas<br />
                                <i class="bi bi-tiktok"></i> @kumaricinemas
                            </p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
