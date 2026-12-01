// -----------------------------------------------------------------------------
//  Filename: TransactionTypesEnum.cs
// 
//  Description: List of the types of transactions that can recorded on the
//  MoneyMoov ledger, represented by the Transactions table.
//
//  Author(s):
//  Donal O'Connor (donal@nofrixion.com)
// 
//  History:
//  21 10 2021  Donal O'Connor   Created, Carmichael House, Dublin, Ireland.
//
//  License:
//  MIT.
// -----------------------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace NoFrixion.MoneyMoov;

public enum TransactionTypesEnum
{
    /// <summary>
    /// An internal transaction between accounts using the same ledger.
    /// </summary>
    [Display(Name = "Internal")]
    Internal = 0,

    /// <summary>
    /// The European Union, SEPA Credit Transfer settlement network.
    /// </summary>
    [Display(Name = "SEPA Credit Transfer")]
    SEPA_CT = 1,

    /// <summary>
    /// The European Union, SEPA Instant settlement network.
    /// </summary>
    [Display(Name = "SEPA Instant")]
    SEPA_INST = 2,

    /// <summary>
    /// The UK, Faster Payments settlement network.
    /// </summary>
    [Display(Name = "Faster Payments")]
    UK_FAST = 3,

    /// <summary>
    /// The UK, Bankers Automated Clearing House network.
    /// </summary>
    [Display(Name = "Bankers Automated Clearing House")]
    UK_BACS = 4,

    /// <summary>
    /// A reversal of a previous payout.
    /// </summary>
    [Display(Name = "Reversal")]
    Reversal = 5,

    [Display(Name = "Bitcoin")]
    BTC = 6,

    [Display(Name = "Bitcoin Testnet")]
    BTC_TEST = 7,

    [Display(Name = "Lightning Bitcoin")]
    LBTC = 8,

    [Display(Name = "Lightning Bitcoin Testnet")]
    LBTC_TEST = 9,
    
    /// <summary>
    /// The European Union, SEPA Direct Debit network.
    /// </summary>
    [Display(Name = "SEPA Direct Debit")]
    SEPA_DD = 10,

    /// <summary>
    /// Payment was sent, or received, over a SEPA scheme but the exact one is unknown.
    /// </summary>
    [Display(Name = "SEPA")]
    SEPA = 11,

    /// <summary>
    /// The transaction type was not recognised.
    /// </summary>
    [Display(Name = "Unknown type")]
    Unknown = 12,

    [Display(Name = "TARGET2")]
    TARGET2 = 13,
    
    [Display(Name = "SEPA Direct Debit Rejection / Chargeback")]
    SEPA_DD_REJECT = 14,

    [Display(Name = "Cross Border")]
    CROSS_BORDER = 15,

    /// <summary>
    /// The UK, Clearing House Automated Payment System network.
    /// </summary>
    [Display(Name = "CHAPS")]
    UK_CHAPS = 16,

    /// <summary>
    /// Banking Circle Kronos2 clearing rail. Used for DKK and other Nordic FX payments where BC
    /// performs currency conversion before crediting the destination account.
    /// </summary>
    [Display(Name = "Kronos2")]
    Kronos2 = 17,

    /// <summary>UK BACS Direct Debit.</summary>
    [Display(Name = "BACS Direct Debit")]
    UK_BACS_DD = 18,

    /// <summary>UK BACS Direct Debit Return or Chargeback.</summary>
    [Display(Name = "BACS Direct Debit Return / Chargeback")]
    UK_BACS_DD_RETURN = 19,

    /// <summary>Australian Bulk Electronic Clearing System.</summary>
    [Display(Name = "BECS")]
    BECS = 20,

    /// <summary>Australian BECS Direct Debit.</summary>
    [Display(Name = "BECS Direct Debit")]
    BECS_DD = 21,

    /// <summary>Hong Kong Clearing House Automated Transfer System.</summary>
    [Display(Name = "CHATS")]
    CHATS = 22,

    /// <summary>Danish krone instant payment clearing.</summary>
    [Display(Name = "DKK Instant")]
    DKK_INST = 23,

    /// <summary>US Federal Reserve Wire Network.</summary>
    [Display(Name = "Fedwire USD")]
    FEDWIRE_USD = 24,

    /// <summary>Hungarian Real-Time Gross Settlement.</summary>
    [Display(Name = "HUF-RTGS")]
    HUF_RTGS = 25,

    /// <summary>Banking Circle IntraRegional payment rail.</summary>
    [Display(Name = "IntraRegional")]
    INTRA_REGIONAL = 26,

    /// <summary>
    /// Local clearing. Maps all Banking Circle "Local Clearing &lt;CCY&gt;" variants
    /// (CHF, CZK, DKK, HUF, NOK, PLN, RON, SEK, SGD). The transaction currency already
    /// captures which currency was used; a single enum value avoids combinatorial growth.
    /// </summary>
    [Display(Name = "Local Clearing")]
    LOCAL_CLEARING = 27,

    /// <summary>SWIFT MT202 inter-bank funds transfer.</summary>
    [Display(Name = "MT202")]
    MT202 = 28,

    /// <summary>Norwegian krone Real-Time Gross Settlement.</summary>
    [Display(Name = "NOK-RTGS")]
    NOK_RTGS = 29,

    /// <summary>
    /// Australian New Payments Platform. Covers both "NPP" and "NPP Osko"
    /// </summary>
    [Display(Name = "NPP")]
    NPP = 30,

    /// <summary>
    /// Reserve Bank Information and Transfer System (Australia).
    /// Covers both "RITS" and "RITS - AUD RTGS".
    /// </summary>
    [Display(Name = "RITS")]
    RITS = 31,

    /// <summary>Swedish Riksbank instant payment rail.</summary>
    [Display(Name = "RIX Instant")]
    RIX_INST = 32,

    /// <summary>Swedish Riksbank Real-Time Gross Settlement.</summary>
    [Display(Name = "RIX-RTGS")]
    RIX_RTGS = 33,

    /// <summary>Swiss Interbank Clearing instant payment.</summary>
    [Display(Name = "SIC Instant")]
    SIC_INST = 34,

    /// <summary>Swiss Interbank Clearing ACH batch.</summary>
    [Display(Name = "SIC-ACH")]
    SIC_ACH = 35,

    /// <summary>Swiss Interbank Clearing Real-Time Gross Settlement.</summary>
    [Display(Name = "SIC-RTGS")]
    SIC_RTGS = 36,

    /// <summary>Swedish mobile payment network.</summary>
    [Display(Name = "Swish")]
    SWISH = 37,

    /// <summary>Banking Circle USDCOL payment rail.</summary>
    [Display(Name = "USDCOL")]
    USDCOL = 38,
}
