using Xunit;
using PagePulse.Services;

namespace PagePulse.Tests
{
    public class UnitTest1
    {
        private readonly HtmlParser parser = new HtmlParser();

        [Fact]
        public void ParseHtml_ShouldExtractCorrectValues()
        {
            // Arrange
            string html = """
            <html>
                <head>
                    <title>My Website</title>
                    <meta name="description" content="Demo site">
                </head>
                <body>
                    <h1>Heading</h1>
                    <img src="a.jpg">
                    <img src="b.jpg" alt="Image">
                    <p>Hello world this is a test.</p>
                </body>
            </html>
            """;

            // Act
            var result = parser.Parse(html);

            // Assert
            Assert.Equal("My Website", result.PageTitle);
            Assert.Equal("Demo site", result.MetaDescription);
            Assert.Equal(1, result.H1Count);
            Assert.Equal(1, result.ImagesWithoutAlt);
            Assert.True(result.WordCount > 0);
        }

        [Fact]
        public void ParseHtml_ShouldHandleMissingTitle()
        {
            // Arrange
            string html = """
            <html>
                <head>
                    <meta name="description" content="Demo site">
                </head>
                <body>
                    <h1>Hello</h1>
                </body>
            </html>
            """;

            // Act
            var result = parser.Parse(html);

            // Assert
            Assert.Null(result.PageTitle);
            Assert.Equal("Demo site", result.MetaDescription);
            Assert.Equal(1, result.H1Count);
        }

        [Fact]
        public void ParseHtml_ShouldHandleNoImages()
        {
            // Arrange
            string html = """
            <html>
                <head>
                    <title>My Website</title>
                </head>
                <body>
                    <h1>Hello</h1>
                    <p>This page has no images.</p>
                </body>
            </html>
            """;

            // Act
            var result = parser.Parse(html);

            // Assert
            Assert.Equal("My Website", result.PageTitle);
            Assert.Equal(0, result.ImagesWithoutAlt);
            Assert.Equal(1, result.H1Count);
        }
    }
}