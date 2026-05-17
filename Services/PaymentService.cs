using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Backend.Dto;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository ipr;
        private readonly IMapper mapper;
        public PaymentService(IPaymentRepository _ipr , IMapper _mapper)
        {
            this.ipr = _ipr;
            this.mapper = _mapper;
        }
        string IPaymentService.gatwaytopayment(PaymentDto dto)
        {
            var existingpayment = ipr.getbyid(dto.OrderId);
            if(existingpayment != null)
            {
                return "payment done already";
            }
            var payment = mapper.Map<Payment>(dto);
            ipr.Addtopayment(payment);

            return "payment done successfully";
        }

        PaymentDto IPaymentService.searchbyid(int OrderId)
        {
            var payment = ipr.getbyid(OrderId);
            return mapper.Map<PaymentDto>(payment);
        }
    }
}