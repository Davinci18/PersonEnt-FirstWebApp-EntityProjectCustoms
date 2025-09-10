using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace EntityProjectCustoms.DataPages
{
    public class InvestmentProductFinalDataPageNew : DataPageNew
    {
        public InvestmentProductFinalDataPageNew()
            : base("InvestmentProductFinal", "InvP_InvestmentProductFinalID", "InvestmentProductFinalDetailBox")
        {
        }

        public override void BuildContents()
        {
            try
            {

                /* Add your code here */

                base.BuildContents();
            }
            catch (Exception error)
            {
                this.AddError(error.Message);
            }
        }
    }
}