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
//   14 Dec 2026  Constantine Nalimov  Cover empty and populated custom fields.
// 
//   License:
//   MIT.
//  -----------------------------------------------------------------------------

using NoFrixion.MoneyMoov.Extensions;
using NoFrixion.MoneyMoov.Models;

namespace MoneyMoov.UnitTests.Models;

public class PaymentRequestExportTests
{
    [Fact]
    public void PaymentRequest_CsvExport_EmptyCustomFields_MatchMissingCustomFields()
    {
        var paymentRequest = new PaymentRequest { HostedPayCheckoutUrl = "https://example.com/pay/123" };
        var rowWithoutFields = paymentRequest.ToCsvRow();

        paymentRequest.CustomFields = [];

        Assert.Equal(rowWithoutFields, paymentRequest.ToCsvRow());
        Assert.EndsWith(",,\"https://example.com/pay/123\"", rowWithoutFields);
    }

    [Fact]
    public void PaymentRequest_CsvExport_CustomFields_AreQuotedAsOneColumn()
    {
        var paymentRequest = new PaymentRequest
        {
            CustomFields =
            [
                new() { Name = "Building", Value = "A, West" },
                new() { Name = "Unit", Value = "\"12\"" }
            ],
            HostedPayCheckoutUrl = "https://example.com/pay/123"
        };

        Assert.EndsWith("\"Building: A, West, Unit: \"\"12\"\"\",\"https://example.com/pay/123\"", paymentRequest.ToCsvRow());
    }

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
}
