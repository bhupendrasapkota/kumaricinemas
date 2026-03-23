<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="kumaricinemas.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <div class="py-4">
            <h2 id="title"><i class="bi bi-info-circle-fill text-primary"></i> About Kumari Cinemas</h2>
            <hr />
            <div class="row">
                <div class="col-md-8">
                    <p class="lead">Kumari Cinemas is Nepal's premier cinema chain dedicated to delivering a revolutionizing movie watching experience across the nation.</p>
                    <p>Established to address the challenges facing the cinema industry in Nepal including location management, hall capacity optimization, and operational efficiency. Kumari Cinemas provides a centralized system for sophisticated ticket management, seamless communication, and automated operations.</p>
                    <h4 class="mt-4"><i class="bi bi-star-fill text-warning"></i> Our Mission</h4>
                    <p>To build sophisticated cinema halls and a centralized system that improves ticket management efficiently, resolves communication issues, and implements automation for the best customer experience.</p>
                    <h4 class="mt-4"><i class="bi bi-gear-fill text-secondary"></i> Key Features</h4>
                    <ul>
                        <li>Centralized movie ticketing management across multiple theater locations</li>
                        <li>Real-time seat occupancy tracking and reporting</li>
                        <li>Automated ticket cancellation for unconfirmed bookings</li>
                        <li>Dynamic pricing for holidays and new movie releases</li>
                        <li>Comprehensive user and booking management</li>
                    </ul>
                </div>
                <div class="col-md-4">
                    <div class="card bg-light">
                        <div class="card-body text-center">
                            <i class="bi bi-film" style="font-size: 4rem; color: #0f3460;"></i>
                            <h5 class="mt-3">Kumari Cinemas</h5>
                            <p class="text-muted">Movie Ticketing System</p>
                            <span class="badge bg-success">Version 1.0</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
