using HtmlToPdf;
using PuppeteerSharp;
using System.IO;
using System.Threading.Tasks;

try
{
    Console.WriteLine("Starting..");

    //Convert HTML string to PDF bytes and save to file
    await Converters.ConvertHtmlToPdfBytes("<!DOCTYPE html>\r\n<html lang=\"en\">\r\n<head>\r\n  <meta charset=\"UTF-8\" />\r\n  <title>Competitor Price Comparison</title>\r\n  <script src=\"https://cdn.jsdelivr.net/npm/chart.js\"></script>\r\n  <style>\r\n    body {\r\n      font-family: system-ui, -apple-system, BlinkMacSystemFont, \"Segoe UI\", sans-serif;\r\n      margin: 20px;\r\n    }\r\n    h1 {\r\n      margin-bottom: 5px;\r\n    }\r\n    .chart-container {\r\n      width: 100%;\r\n      max-width: 900px;\r\n      margin-bottom: 40px;\r\n    }\r\n  </style>\r\n</head>\r\n<body>\r\n  <h1>Competitor Price Comparison</h1>\r\n  <p>Sample visuals based on CSV data (my store vs competitors).</p>\r\n\r\n  <div class=\"chart-container\">\r\n    <h2>Prices by Product</h2>\r\n    <canvas id=\"priceChart\"></canvas>\r\n  </div>\r\n\r\n  <div class=\"chart-container\">\r\n    <h2>Price Difference vs Competitors</h2>\r\n    <canvas id=\"diffChart\"></canvas>\r\n  </div>\r\n\r\n  <script>\r\n    const products = [\r\n      \"Stainless Steel Water Bottle 1L\",\r\n      \"Wireless Bluetooth Earbuds\",\r\n      \"Organic Arabica Coffee Beans 1kg\",\r\n      \"Kids Backpack - Blue\",\r\n      \"LED Desk Lamp\"\r\n    ];\r\n\r\n    const myStorePrice = [24.99, 79.00, 29.50, 34.00, 49.99];\r\n    const competitorA = [22.50, 85.00, 31.00, 33.50, 52.00];\r\n    const competitorB = [25.00, 75.00, 28.00, 36.00, 47.00];\r\n    const competitorC = [23.95, 82.00, 30.00, 32.00, 50.00];\r\n\r\n    const diffVsA = [2.49, -6.00, -1.50, 0.50, -2.01];\r\n    const diffVsB = [-0.01, 4.00, 1.50, -2.00, 2.99];\r\n    const diffVsC = [1.04, -3.00, -0.50, 2.00, -0.01];\r\n\r\n    const priceCtx = document.getElementById('priceChart').getContext('2d');\r\n    new Chart(priceCtx, {\r\n      type: 'bar',\r\n      data: {\r\n        labels: products,\r\n        datasets: [\r\n          { label: 'My Store', data: myStorePrice, backgroundColor: 'rgba(54, 162, 235, 0.7)' },\r\n          { label: 'Competitor A', data: competitorA, backgroundColor: 'rgba(255, 99, 132, 0.7)' },\r\n          { label: 'Competitor B', data: competitorB, backgroundColor: 'rgba(255, 206, 86, 0.7)' },\r\n          { label: 'Competitor C', data: competitorC, backgroundColor: 'rgba(75, 192, 192, 0.7)' }\r\n        ]\r\n      },\r\n      options: {\r\n        responsive: true,\r\n        scales: {\r\n          x: { ticks: { autoSkip: false } },\r\n          y: { beginAtZero: true, title: { display: true, text: 'Price ($)' } }\r\n        },\r\n        plugins: {\r\n          legend: { position: 'top' },\r\n          tooltip: { mode: 'index', intersect: false }\r\n        }\r\n      }\r\n    });\r\n\r\n    const diffCtx = document.getElementById('diffChart').getContext('2d');\r\n    new Chart(diffCtx, {\r\n      type: 'line',\r\n      data: {\r\n        labels: products,\r\n        datasets: [\r\n          { label: 'Diff vs Competitor A', data: diffVsA, borderColor: 'rgba(255, 99, 132, 1)', backgroundColor: 'rgba(255, 99, 132, 0.2)', tension: 0.2 },\r\n          { label: 'Diff vs Competitor B', data: diffVsB, borderColor: 'rgba(255, 206, 86, 1)', backgroundColor: 'rgba(255, 206, 86, 0.2)', tension: 0.2 },\r\n          { label: 'Diff vs Competitor C', data: diffVsC, borderColor: 'rgba(75, 192, 192, 1)', backgroundColor: 'rgba(75, 192, 192, 0.2)', tension: 0.2 }\r\n        ]\r\n      },\r\n      options: {\r\n        responsive: true,\r\n        scales: {\r\n          x: { ticks: { autoSkip: false } },\r\n          y: { title: { display: true, text: 'Price Difference ($) (My Store - Competitor)' } }\r\n        },\r\n        plugins: {\r\n          legend: { position: 'top' },\r\n          tooltip: { mode: 'index', intersect: false }\r\n        }\r\n      }\r\n    });\r\n  </script>\r\n</body>\r\n</html>"
        , @"C:\Users\amink\Downloads\output.pdf");

    //Convert URL to PDF and save to file
    await Converters.ConvertUrlToPdf("https://google.com", @"C:\Users\amink\Downloads\google.pdf");
    Console.WriteLine("Done converting");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
    throw;
}



