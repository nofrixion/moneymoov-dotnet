//  -----------------------------------------------------------------------------
//   Filename: PaymentRequestExportTests.cs
// 
//   Description: Unit tests for PaymentRequest CSV export.
// 
//   Author(s):
//   Constantine Nalimov (constantine.nalimov@nofrixion.com)
// 
//   History:
//   13 May 2026  Constantine Nalimov  Created.
// 
//   License:
//   MIT.
//  -----------------------------------------------------------------------------

using NoFrixion.MoneyMoov.Extensions;
using NoFrixion.MoneyMoov.Models;
using NoFrixion.MoneyMoov.Models.PaymentRequests;

namespace MoneyMoov.UnitTests.Models;

public class PaymentRequestExportTests
{
    [Fact]
    public void PaymentRequest_CsvExport_IncludesHostedPayCheckoutUrl()
    {
        var hostedPayCheckoutUrl = "https://api.test.nofrixion.com/pay/testmerchant/order123";
        var paymentRequest = new PaymentRequest
        {
            HostedPayCheckoutUrl = hostedPayCheckoutUrl
        };

        var header = paymentRequest.CsvHeader();
        var row = paymentRequest.ToCsvRow();

        Assert.Contains("HostedPayCheckoutUrl", header);
        Assert.Contains(hostedPayCheckoutUrl, row);
        Assert.Equal("HostedPayCheckoutUrl", header.Split(',').Last());
    }

    [Fact]
    public void PaymentRequest_CsvHeader_ColumnCount_Matches_ToCsvRow()
    {
        var paymentRequest = new PaymentRequest();

        var headerColumnCount = PaymentRequestExtensions.GetCsvHeader().Split(',').Length;
        var rowColumnCount = paymentRequest.ToCsvRow().Split(',').Length;

        Assert.Equal(headerColumnCount, rowColumnCount);
    }

    /// <summary>
    /// The portal sends an empty custom fields list when none are filled in. That used to throw
    /// and make the whole export fail.
    /// </summary>
    [Theory]
    [MemberData(nameof(PaymentRequestCustomFieldsCases))]
    public void PaymentRequest_CsvExport_CustomFields(List<PaymentRequestCustomField>? customFields, string expected)
    {
        var paymentRequest = new PaymentRequest { CustomFields = customFields };

        var header = PaymentRequestExtensions.GetCsvHeader().Split(',');
        var row = paymentRequest.ToCsvRow().Split(',');

        Assert.Equal(expected, row[Array.IndexOf(header, "CustomFields")]);
    }

    public static TheoryData<List<PaymentRequestCustomField>?, string> PaymentRequestCustomFieldsCases => new()
    {
        { null, "" },
        { [], "" },
        { [new PaymentRequestCustomField { Name = "Order", Value = "123" }], "\"Order: 123\"" },
    };

    [Theory]
    [MemberData(nameof(TransactionCustomFieldsCases))]
    public void Transaction_CsvExport_PaymentRequestCustomFields(Dictionary<string, string>? customFields, string expected)
    {
        var transaction = new Transaction { PaymentRequestCustomFields = customFields! };

        var header = transaction.CsvHeader().Split(',');
        var row = transaction.ToCsvRow().Split(',');

        Assert.Equal(expected, row[Array.IndexOf(header, "PaymentRequestCustomFields")]);
    }

    public static TheoryData<Dictionary<string, string>?, string> TransactionCustomFieldsCases => new()
    {
        { null, "" },
        { new Dictionary<string, string>(), "" },
        { new Dictionary<string, string> { ["Order"] = "123" }, "\"Order: 123\"" },
    };
}
