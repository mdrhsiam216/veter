using System;

namespace VeterinarianManagement.Model
{
    public class Payment
    {
        private int id;
        private int ownerId;
        private int petId;
        private decimal amount;
        private DateTime paymentDate;
        private string note;

        public Payment()
        {
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int OwnerId
        {
            get { return ownerId; }
            set { ownerId = value; }
        }

        public int PetId
        {
            get { return petId; }
            set { petId = value; }
        }

        public decimal Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        public DateTime PaymentDate
        {
            get { return paymentDate; }
            set { paymentDate = value; }
        }

        public string Note
        {
            get { return note; }
            set { note = value; }
        }
    }
}