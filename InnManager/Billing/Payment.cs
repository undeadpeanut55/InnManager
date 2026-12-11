using InnManager.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace InnManager.Billing
{
    /// <summary>
    /// Represents a payment on an invoice
    /// </summary>
    public class Payment : BillingRecord, INotifyPropertyChanged
    {
        public new event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// A number assigned to the payment
        /// </summary>
        public string ReferenceNumber
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ReferenceNumber)));
            }
        } = string.Empty;

        /// <summary>
        /// What method was used for the payment
        /// </summary>
        public PaymentMethod PaymentMethod
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PaymentMethod)));
            }
        } = PaymentMethod.Cash;

        public override bool IsProcessed
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsProcessed)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            }
        } = false;

        public string Status
        {
            get
            {
                if (IsProcessed)
                {
                    return "Completed";
                }
                return "Refunded";
            }
        }

        /// <summary>
        /// The amount but with its sign
        /// </summary>
        public override decimal SignedAmount => -Amount;

        public override string ToString()
        {
            return ReferenceNumber;
        }

    }
}
