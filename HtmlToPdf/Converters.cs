using PuppeteerSharp;
using PuppeteerSharp.Media;
using System;
using System.Collections.Generic;
using System.Text;

namespace HtmlToPdf
{
    internal class Converters
    {
        public static async Task ConvertUrlToPdf(string url, string outputPath)
        {
            // Download the Chromium browser executable if it is not already present
            await new BrowserFetcher().DownloadAsync();

            // Launch a headless instance of the Chromium browser
            await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true });

            // Open a new page (tab)
            await using var page = await browser.NewPageAsync();

            // Navigate to the specified URL and wait until the page is fully loaded
            await page.GoToAsync(url, WaitUntilNavigation.Networkidle0);

            // Generate the PDF and save it to the specified output path
            await page.PdfAsync(outputPath);
        }


        public static async Task<byte[]> ConvertHtmlToPdfBytes(string htmlContent, string? outputPath)
        {
            // Download the Chromium browser executable if it is not already present
            await new BrowserFetcher().DownloadAsync();

            // Launch a headless instance of the Chromium browser
            await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true });

            // Open a new page (tab)
            await using var page = await browser.NewPageAsync();

            // Set the page content to your HTML string
            await page.SetContentAsync(htmlContent);

            // Optional: Wait for custom fonts or dynamic content to load
            // await page.EvaluateExpressionHandleAsync("document.fonts.ready"); 

            // Generate the PDF data as a byte array with options
            byte[] pdfBytes = await page.PdfDataAsync(new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                MarginOptions = new MarginOptions { Top = "1cm", Right = "1cm", Bottom = "1cm", Left = "1cm" }
            });

            if(!string.IsNullOrEmpty(outputPath))
            {
                var directory = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                await File.WriteAllBytesAsync(outputPath, pdfBytes);
            }
            return pdfBytes;
        }

    }
}
