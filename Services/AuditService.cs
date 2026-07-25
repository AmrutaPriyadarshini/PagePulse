using HtmlAgilityPack;
using PagePulse.Models;
using PagePulse.Services;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace SeoAuditTool.Services
{
    public class AuditService : IAuditService
    {
        private readonly HttpClient _httpClient;

        public AuditService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        public async Task<AuditReport> AuditAsync(string url)
        {
            var report = new AuditReport();

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
            {
                report.Error = "Invalid URL.";
                return report;
            }

            try
            {
                var stopwatch = Stopwatch.StartNew();

                var response = await _httpClient.GetAsync(uri);

                stopwatch.Stop();

                report.HttpStatus = (int)response.StatusCode;
                report.ResponseTime = stopwatch.ElapsedMilliseconds;

                if (!response.Content.Headers.ContentType?.MediaType!
                    .Contains("html") ?? true)
                {
                    report.Error = "URL does not return HTML.";
                    return report;
                }

                var html = await response.Content.ReadAsStringAsync();

                var doc = new HtmlDocument();

                doc.LoadHtml(html);

                report.PageTitle =
                    doc.DocumentNode.SelectSingleNode("//title")?.InnerText.Trim();

                report.MetaDescription =
                    doc.DocumentNode
                    .SelectSingleNode("//meta[@name='description']")
                    ?.GetAttributeValue("content", "");

                report.H1Count =
                    doc.DocumentNode.SelectNodes("//h1")?.Count ?? 0;

                report.ImagesWithoutAlt =
                    doc.DocumentNode
                    .SelectNodes("//img[not(@alt) or normalize-space(@alt)='']")
                    ?.Count ?? 0;

                var text = HtmlEntity.DeEntitize(doc.DocumentNode.InnerText);

                report.WordCount =
                    Regex.Matches(text, @"\b\w+\b").Count;

                return report;
            }

            catch (TaskCanceledException)
            {
                report.Error = "Request timed out.";
                return report;
            }

            catch (HttpRequestException)
            {
                report.Error = "Unable to reach website.";
                return report;
            }

            catch (Exception)
            {
                report.Error = "Unexpected server error.";
                return report;
            }
        }
    }
}