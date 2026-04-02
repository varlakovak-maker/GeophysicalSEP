using System;

namespace GeophysicalSEP.Models
{
    public class Contract
    {
        public int ContractId { get; set; }
        public int CustomerId { get; set; }
        public string ContractNumber { get; set; }
        public DateTime ContractDate { get; set; }
        public string ContractName { get; set; }
        public string CustomerName { get; set; }

        public Contract()
        {
            ContractNumber = "";
            ContractName = "";
            CustomerName = "";
        }

        public string DisplayName => $"{ContractNumber} - {ContractName}";
    }
}