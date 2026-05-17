using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;

namespace Backend.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext abc;
        public PaymentRepository(AppDbContext _abc)
        {
            this.abc = _abc;
        }
        int IPaymentRepository.Addtopayment(Payment payment)
        {
            abc.Payments.Add(payment);
            var item = abc.SaveChanges();
            return item;
        }

        Payment IPaymentRepository.getbyid(int Orderid)
        {
            var payment= abc.Payments.FirstOrDefault(t=>t.OrderId == Orderid);
            return payment;
        }
    }
}