using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class PaymentController
    {
        public void Add(Payment p)
        {
            Payments payments = new Payments();
            payments.Add(p);
        }

        public void Update(Payment p)
        {
            Payments payments = new Payments();
            payments.Update(p);
        }

        public void Delete(int id)
        {
            Payments payments = new Payments();
            payments.Delete(id);
        }

        public Payment GetById(int id)
        {
            Payments payments = new Payments();
            return payments.GetById(id);
        }

        public List<Payment> GetByOwnerId(int ownerId)
        {
            Payments payments = new Payments();
            return payments.GetByOwnerId(ownerId);
        }

        public List<Payment> GetAll()
        {
            Payments payments = new Payments();
            return payments.GetAll();
        }
    }
}