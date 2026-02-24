using Otterwink.Shared.Extensions;

namespace Otterwink.Shared.Tests.Extensions
{
    [TestClass]
    public class StringExtensionsTests
    {
        [TestMethod]
        [DataRow("Conversation", "CONVERSATION")]
        [DataRow("AssistantPersona", "ASSISTANT_PERSONA")]
        [DataRow("IPV6Adress", "IPV6_ADRESS")]
        [DataRow("", "")]
        [DataRow(null, null)]
        public void ToSnakeCaseUpper_Should_Convert_Correctly(string input, string expected)
        {
            string result = input.ToSnakeCaseUpper();

            Assert.AreEqual(expected, result);
        }
    }
}
