<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="kumaricinemas._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <!-- Summary Stats -->
        <div class="row text-center mb-4">
            <div class="col-md-2 col-4 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body py-3">
                        <i class="bi bi-people-fill fs-3 text-primary"></i>
                        <h3 class="fw-bold mb-0 mt-1"><asp:Label ID="lblUserCount" runat="server" Text="0" /></h3>
                        <small class="text-muted">Users</small>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-4 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body py-3">
                        <i class="bi bi-camera-reels-fill fs-3 text-danger"></i>
                        <h3 class="fw-bold mb-0 mt-1"><asp:Label ID="lblMovieCount" runat="server" Text="0" /></h3>
                        <small class="text-muted">Movies</small>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-4 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body py-3">
                        <i class="bi bi-building-fill fs-3 text-info"></i>
                        <h3 class="fw-bold mb-0 mt-1"><asp:Label ID="lblTheaterCount" runat="server" Text="0" /></h3>
                        <small class="text-muted">Theaters</small>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-4 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body py-3">
                        <i class="bi bi-clock-fill fs-3 text-success"></i>
                        <h3 class="fw-bold mb-0 mt-1"><asp:Label ID="lblShowCount" runat="server" Text="0" /></h3>
                        <small class="text-muted">Shows</small>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-4 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body py-3">
                        <i class="bi bi-journal-check fs-3 text-warning"></i>
                        <h3 class="fw-bold mb-0 mt-1"><asp:Label ID="lblBookingCount" runat="server" Text="0" /></h3>
                        <small class="text-muted">Bookings</small>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-4 mb-3">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body py-3">
                        <i class="bi bi-ticket-perforated-fill fs-3 text-secondary"></i>
                        <h3 class="fw-bold mb-0 mt-1"><asp:Label ID="lblTicketCount" runat="server" Text="0" /></h3>
                        <small class="text-muted">Tickets</small>
                    </div>
                </div>
            </div>
        </div>

        <!-- Charts Row -->
        <div class="row mb-4">
            <div class="col-md-6 mb-3">
                <div class="card shadow-sm h-100">
                    <div class="card-body">
                        <h5 class="card-title"><i class="bi bi-pie-chart-fill text-primary"></i> Movies by Genre</h5>
                        <canvas id="genreChart"></canvas>
                    </div>
                </div>
            </div>
            <div class="col-md-6 mb-3">
                <div class="card shadow-sm h-100">
                    <div class="card-body">
                        <h5 class="card-title"><i class="bi bi-clipboard-data-fill text-success"></i> Booking Status</h5>
                        <canvas id="bookingChart"></canvas>
                    </div>
                </div>
            </div>
        </div>
        <div class="row mb-4">
            <div class="col-md-12 mb-3">
                <div class="card shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title"><i class="bi bi-bar-chart-fill text-info"></i> Tickets Sold by Theater</h5>
                        <canvas id="theaterChart" style="max-height: 350px;"></canvas>
                    </div>
                </div>
            </div>
        </div>

        <!-- Hidden fields for chart data -->
        <asp:HiddenField ID="hfGenreLabels" runat="server" />
        <asp:HiddenField ID="hfGenreData" runat="server" />
        <asp:HiddenField ID="hfBookingLabels" runat="server" />
        <asp:HiddenField ID="hfBookingData" runat="server" />
        <asp:HiddenField ID="hfTheaterLabels" runat="server" />
        <asp:HiddenField ID="hfTheaterData" runat="server" />

        <!-- Quick Links -->
        <h4 class="mt-4 mb-3"><i class="bi bi-grid-3x3-gap-fill text-primary"></i> Quick Links</h4>
        <div class="row mb-4">
            <div class="col-md-4 mb-2"><a href="UserDetails" class="btn btn-outline-primary w-100 py-3"><i class="bi bi-people-fill"></i> User Management</a></div>
            <div class="col-md-4 mb-2"><a href="MovieDetails" class="btn btn-outline-danger w-100 py-3"><i class="bi bi-camera-reels-fill"></i> Movie Management</a></div>
            <div class="col-md-4 mb-2"><a href="TheaterCityHallDetails" class="btn btn-outline-info w-100 py-3"><i class="bi bi-building-fill"></i> Theater City Halls</a></div>
        </div>
        <div class="row mb-4">
            <div class="col-md-4 mb-2"><a href="ShowtimesDetails" class="btn btn-outline-success w-100 py-3"><i class="bi bi-clock-fill"></i> Showtimes</a></div>
            <div class="col-md-4 mb-2"><a href="TicketDetails" class="btn btn-outline-warning w-100 py-3"><i class="bi bi-ticket-perforated-fill"></i> Tickets</a></div>
            <div class="col-md-4 mb-2"><a href="UserTicket" class="btn btn-outline-secondary w-100 py-3"><i class="bi bi-person-lines-fill"></i> User Ticket History</a></div>
        </div>
        <div class="row mb-4">
            <div class="col-md-4 mb-2"><a href="TheaterCityHallMovie" class="btn btn-outline-dark w-100 py-3"><i class="bi bi-collection-play-fill"></i> Theater Movies</a></div>
            <div class="col-md-4 mb-2"><a href="MovieOccupancy" class="btn btn-outline-dark w-100 py-3"><i class="bi bi-graph-up-arrow"></i> Movie Occupancy</a></div>
        </div>
    </main>

    <!-- Chart.js CDN -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.7/dist/chart.umd.min.js"></script>
    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function () {
            var chartColors = [
                '#667eea', '#f5576c', '#4facfe', '#43e97b', '#fa709a',
                '#a18cd1', '#fccb90', '#30cfd0', '#ff6b6b', '#feca57',
                '#48dbfb', '#ff9ff3', '#54a0ff', '#5f27cd', '#01a3a4'
            ];

            // Genre Doughnut Chart
            var genreLabels = JSON.parse(document.getElementById('<%= hfGenreLabels.ClientID %>').value || '[]');
            var genreData = JSON.parse(document.getElementById('<%= hfGenreData.ClientID %>').value || '[]');
            if (genreLabels.length > 0) {
                new Chart(document.getElementById('genreChart'), {
                    type: 'doughnut',
                    data: {
                        labels: genreLabels,
                        datasets: [{
                            data: genreData,
                            backgroundColor: chartColors.slice(0, genreLabels.length),
                            borderWidth: 2,
                            borderColor: '#fff'
                        }]
                    },
                    options: {
                        responsive: true,
                        plugins: {
                            legend: { position: 'right' }
                        }
                    }
                });
            }

            // Booking Status Pie Chart
            var bookingLabels = JSON.parse(document.getElementById('<%= hfBookingLabels.ClientID %>').value || '[]');
            var bookingData = JSON.parse(document.getElementById('<%= hfBookingData.ClientID %>').value || '[]');
            if (bookingLabels.length > 0) {
                new Chart(document.getElementById('bookingChart'), {
                    type: 'pie',
                    data: {
                        labels: bookingLabels,
                        datasets: [{
                            data: bookingData,
                            backgroundColor: ['#43e97b', '#f5576c', '#feca57', '#4facfe', '#a18cd1'],
                            borderWidth: 2,
                            borderColor: '#fff'
                        }]
                    },
                    options: {
                        responsive: true,
                        plugins: {
                            legend: { position: 'right' }
                        }
                    }
                });
            }

            // Theater Bar Chart
            var theaterLabels = JSON.parse(document.getElementById('<%= hfTheaterLabels.ClientID %>').value || '[]');
            var theaterData = JSON.parse(document.getElementById('<%= hfTheaterData.ClientID %>').value || '[]');
            if (theaterLabels.length > 0) {
                new Chart(document.getElementById('theaterChart'), {
                    type: 'bar',
                    data: {
                        labels: theaterLabels,
                        datasets: [{
                            label: 'Tickets Sold',
                            data: theaterData,
                            backgroundColor: chartColors.slice(0, theaterLabels.length),
                            borderRadius: 6
                        }]
                    },
                    options: {
                        responsive: true,
                        scales: {
                            y: { beginAtZero: true, ticks: { stepSize: 1 } }
                        },
                        plugins: {
                            legend: { display: false }
                        }
                    }
                });
            }
        });
    </script>

</asp:Content>
