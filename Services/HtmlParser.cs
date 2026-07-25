using HtmlAgilityPack;
using PagePulse.Models;
using System.Text.RegularExpressions;

namespace PagePulse.Services
{
    public class HtmlParser
    {
        public AuditReport Parse(string html)
        {
            var report = new AuditReport();

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            report.PageTitle = doc.DocumentNode
                .SelectSingleNode("//title")
                ?.InnerText
                .Trim();

            report.MetaDescription = doc.DocumentNode
                .SelectSingleNode("//meta[@name='description']")
                ?.GetAttributeValue("content", "");

            report.H1Count = doc.DocumentNode
                .SelectNodes("//h1")
                ?.Count ?? 0;

            report.ImagesWithoutAlt = doc.DocumentNode
                .SelectNodes("//img[not(@alt) or normalize-space(@alt)='']")
                ?.Count ?? 0;

            var text = HtmlEntity.DeEntitize(doc.DocumentNode.InnerText);

            report.WordCount = Regex.Matches(text, @"\b\w+\b").Count;

            return report;
        }
    }
}