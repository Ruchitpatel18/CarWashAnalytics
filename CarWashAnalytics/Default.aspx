<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CarWashAnalytics._Default" EnableEventValidation="false" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
        body { 
        background: linear-gradient(rgba(0, 0, 0, 0.5), rgba(0, 0, 0, 0.5)), 
                    url('images/washbg.jpg') no-repeat center center fixed; 
        background-size: cover;
        font-family: 'Segoe UI', sans-serif; 
        color: white; 
        margin: 0;
        padding: 0;

    }
        .dashboard-wrapper { padding: 30px; }
        .glass { background: rgba(255, 255, 255, 0.05); backdrop-filter: blur(5px); border: 1px solid rgba(255, 255, 255, 0.1); border-radius: 15px; padding: 20px; margin-bottom: 20px; }
        .search-container { display: flex; justify-content: center; gap: 20px; align-items: center; }
        .total-box { text-align: center; }
        .total-number { font-size: 5rem; font-weight: bold; margin: 10px 0; color: #fff; }
        .grid-container { display: grid; grid-template-columns: repeat(4, 0.5fr); gap: 80px; }
        .card { text-align: center; padding: 0px; border-radius: 10px; font-weight: bold; color: white; }
        .basic { background: #1e3c72; } .deluxe { background: #2d5a27; } 
        .interior { background: #8e441d; } .premium { background: #5a2d82; }
        .btn-search { background: #3498db; color: white; border: none; padding: 8px 20px; border-radius: 5px; cursor: pointer; }
    </style>

    <div class="dashboard-wrapper">
        <div class="glass search-container">
    From: <input type="date" id="txtFrom" runat="server" class="form-control" />
    To: <input type="date" id="txtTo" runat="server" class="form-control" />
    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn-search" OnClick="btnSearch_Click" />
    
    <asp:Button ID="btnExport" runat="server" Text="Export to Excel" CssClass="btn-search" 
                Style="background-color: #27ae60;" OnClick="btnExport_Click" />
   </div>

        <div class="glass total-box">
            <h6 style="color: #ccc;">Total Services Completed</h6>
            <div class="total-number"><asp:Literal ID="litTotal" runat="server">0</asp:Literal></div>
        </div>

        <div class="glass">
            <h6 style="text-align:center; color: #ccc;">Services in Last</h6>
            <canvas id="serviceChart" height="100"></canvas>
        </div>

        <div class="grid-container">
    <div class="card basic glass">
        <img src="images/iconbasic.png" class="service-icon" />
        <p>Basic Wash</p>
        <h2 class="card-number"><asp:Literal ID="litBasic" runat="server">0</asp:Literal></h2>
    </div>

        <div class="card deluxe glass">
        <img src="images/icondeluxe.png" class="service-icon" />
        <p>Deluxe Wash</p>
        <h2 class="card-number"><asp:Literal ID="litDeluxe" runat="server">0</asp:Literal></h2>
        </div>

             <div class="card interior glass">
     <img src="images/iconinterior.png" class="service-icon" />
     <p>Interior Wash</p>
     <h2 class="card-number"><asp:Literal ID="litInterior" runat="server">0</asp:Literal></h2>
            </div>

             <div class="card premium glass">
     <img src="images/iconpremium.png" class="service-icon" />
     <p>Premium Wash</p>
     <h2 class="card-number"><asp:Literal ID="litPremium" runat="server">0</asp:Literal></h2>
            </div>

    </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        function renderDashboardChart(dataPoints) {
            const ctx = document.getElementById('serviceChart').getContext('2d');
            new Chart(ctx, {
                type: 'line',
                data: {
                    labels: ['1 Hour', '3 Hours', '9 Hours', '12 Hours', '24 Hours'],
                    datasets: [{
                        label: 'Services',
                        data: dataPoints,
                        borderColor: '#00d2ff',
                        backgroundColor: 'rgba(0, 210, 255, 0.1)',
                        fill: true,
                        tension: 0.4,
                        pointBackgroundColor: '#fff'
                    }]
                },
                options: { 
                    plugins: { legend: { display: false } }, 
                    scales: { 
                        y: { beginAtZero: true, ticks: { color: '#fff' } }, 
                        x: { ticks: { color: '#fff' } } 
                    } 
                }
            });
        }
    </script>
  <asp:GridView ID="gvExport" runat="server" AutoGenerateColumns="true" style="display:none;"></asp:GridView>
</asp:Content>