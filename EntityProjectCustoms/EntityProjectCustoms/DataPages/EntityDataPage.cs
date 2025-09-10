using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace EntityProjectCustoms.DataPages
{
    public class InvestmentProductFinalDataPage : DataPage
    {

        public InvestmentProductFinalDataPage()
            : base("InvestmentProductFinal", "InvP_InvestmentProductFinalID", "InvestmentProductFinalDetailBox")
        {
        }

        public override void BuildContents()
        {
            try
            {

                AddInfo(GetContextInfo("user","user_lastname"));
                AddInfo(GetContextInfo("selecteduser","user_lastname"));

                base.BuildContents();
            }
            catch (Exception error)
            {
                this.AddError(error.Message);
            }
        }
    }
}