using ModularisTest;
using Xunit;

namespace ModularisTest.Test
{
    public class DirectoryProviderTest
    {
        
        [Fact(Skip = "Temporarily disabled")]
        public void GetDirectory_ReturnsValueFromAppConfig()
        {
            // Arrange + Act
            var sut = new DirectoryProvider();
            var result = sut.GetDirectory();

            // Assert
            Assert.Equal(@"C:\Logs", result);
        }

        [Fact]
        public void GetDirectory_FallsBackCurrentDirectory_CurrentDirectory()
        {
            // Arrange
            var expected = Environment.CurrentDirectory;

            // Act
            var sut = new DirectoryProvider();
            var result = sut.GetDirectory();

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
