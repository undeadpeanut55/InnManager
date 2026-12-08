using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace InnManager.Billing
{
    /// <summary>
    /// Represents an invoice for a guest
    /// </summary>
    public class Invoice : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// An auto generated number used to uniquely identify an invoice
        /// </summary>
        public string InvoiceNumber
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InvoiceNumber)));
            }
        } = string.Empty;

        /// <summary>
        /// The time the invoice was created
        /// </summary>
        public DateTime InvoiceDate
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InvoiceDate)));
            }
        } = DateTime.Now;

        /// <summary>
        /// Name of the guest responsible for the invoice
        /// </summary>
        public string GuestName
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(GuestName)));
            }
        } = string.Empty;

        /// <summary>
        /// Room number that is responsible for the invoice
        /// </summary>
        public string RoomNumber
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RoomNumber)));
            }
        } = string.Empty;

        /// <summary>
        /// When the invoice is due
        /// </summary>
        public DateTime DueDate
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DueDate)));
            }
        } = DateTime.Now;

        /// <summary>
        /// A list of billing records on the invoice
        /// </summary>
        public List<BillingRecord> BillingRecords { get; } = new List<BillingRecord>();

        public void AddRecord(BillingRecord record)
        {
            BillingRecords.Add(record);
            if (record is Billing.Payment)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BalanceDue)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalPayments)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            }
            else if (record is Billing.Charge)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BalanceDue)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalCharges)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            }

        }



        /// <summary>
        /// Total charges on the invoice
        /// </summary>
        public decimal TotalCharges
        {
            get
            {
                decimal total = 0;
                foreach (BillingRecord record in BillingRecords)
                {
                    if (record is Charge && record.IsProcessed)
                    {
                        total += record.Amount;
                    }
                }
                return total;
            }
        }

        /// <summary>
        /// Total payments on the invoice
        /// </summary>
        public decimal TotalPayments
        {
            get
            {
                decimal total = 0;
                foreach (BillingRecord record in BillingRecords)
                {
                    if (record is Payment && record.IsProcessed)
                    {
                        total += record.Amount;
                    }
                }
                return total;
            }
        }

        /// <summary>
        /// Balance due on the invoice
        /// </summary>
        public decimal BalanceDue
        {
            get
            {
                decimal balance = 0;
                foreach (BillingRecord record in BillingRecords)
                {
                    if (record.IsProcessed)
                    {
                        balance += record.SignedAmount;
                    }
                }
                return balance;
            }
        }


        /// <summary>
        /// Status of the invoice
        /// </summary>
        public string Status
        {
            get
            {
                if (BalanceDue <= 0) return "Paid";
                return "Unpaid";
            }
        }

        public override string ToString()
        {
            return InvoiceNumber;
        }


    }
}
