using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace EntityProjectCustoms.DataPages
{
    public class InvestmentProductFinalListPage : ListPage
    {
        public InvestmentProductFinalListPage()
            : base("InvestmentProductFinal", "InvestmentProductFinalList", "InvestmentProductFinalFilterBox")
        {
            //FilterByField = "";
            //FilterByContextId = (int)Sage.KeyList.UserId;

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