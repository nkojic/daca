using System;
using System.Collections.Generic;

namespace WpfAmsterdam;

public class Invoice
{
    public InvoiceRequest invoiceRequest { get; set; }
}

public class InvoiceRequest
{
    public DateTime? dateAndTimeOfIssue { get; set; }
    public string cashier { get; set; }
    public string buyerId { get; set; }
    public string buyerCostCenterId { get; set; }
    public string invoiceType { get; set; }
    public string transactionType { get; set; }
    public List<Payment> payment { get; set; }
    public string invoiceNumber { get; set; }
    public string referentDocumentNumber { get; set; }
    public DateTime? referentDocumentDT { get; set; }
    public List<Item> items { get; set; }
}

public enum InvoiceType
{
    Normal,
    ProForma,
    Copy,
    Training,
    Advance
}

public enum TransactionType
{
    Sale,
    Refund
}

public enum PaymentType
{
    Other,
    Cash,
    Card,
    Check,
    WireTransfer,
    Voucher,
    MobileMoney
}

public class Payment
{
    private decimal _amount;
    public decimal amount
    {
        get => _amount;
        set => _amount = decimal.Round(value, 4);
    }
    public string paymentType { get; set; }
}

public class Item
{
    //public string GTIN { get; set; }
    public string name { get; set; }
    public decimal? quantity { get; set; }
    public decimal? discount { get; set; }
    public List<char> labels { get; set; }
    public decimal? unitPrice { get; set; }
    public decimal? totalAmount { get; set; }
}

public class FiskalResponse
{
    public string requestedBy { get; set; }
    public DateTime? sdcDateTime { get; set; }
    public string invoiceCounter { get; set; }
    public string invoiceCounterExtension { get; set; }
    public string invoiceNumber { get; set; }
    public List<TaxItems> taxItems { get; set; }
    public string verificationUrl { get; set; }
    public string verificationQRCode { get; set; }
    public string journal { get; set; }
    public string messages { get; set; }
    public string signedBy { get; set; }
    public string encryptedInternalData { get; set; }
    public string signature { get; set; }
    public int? totalCounter { get; set; }
    public int? transactionTypeCounter { get; set; }
    public decimal? totalAmount { get; set; }
    public int? taxGroupRevision { get; set; }
    public string businessName { get; set; }
    public string tin { get; set; }
    public string locationName { get; set; }
    public string address { get; set; }
    public string district { get; set; }
    public string mrc { get; set; }
}

public class TaxItems
{
    public int? categoryType { get; set; }
    public string label { get; set; }
    public decimal? amount { get; set; }
    public decimal? rate { get; set; }
    public string categoryName { get; set; }
}
