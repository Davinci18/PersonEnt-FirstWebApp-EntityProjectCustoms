using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace EntityProjectCustoms.DataPages
{
    public class InvestmentProductFinalDataPageDelete : DataPageDelete
    {
        public InvestmentProductFinalDataPageDelete()
            : base("InvestmentProductFinal", "InvP_InvestmentProductFinalID", "InvestmentProductFinalDetailBox")
        {
        }
    }
}