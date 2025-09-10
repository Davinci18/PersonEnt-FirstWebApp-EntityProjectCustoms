using System;
using System.Collections.Generic;
using System.Text;
using EntityProjectCustoms.DataPages;
using Sage.CRM.WebObject;

/********************************************* 
 * Sage CRM Application Extension for Entity: 
 * 
 * Name      : EntityProjectCustoms  
 * Created On: 4/29/2025 2:54:20 PM
 * Created By: Administrator
 * 
 ************************************/

namespace EntityProjectCustoms
{
    //REQURED - static class AppFactory is required!
    public static class AppFactory
    {
        public static void RunSearchPage(ref Web AretVal)
        {
            AretVal = new InvestmentProductFinalSearchPage();
        }

        public static void RunListPage(ref Web AretVal)
        {
            AretVal = new InvestmentProductFinalListPage();
        }

        public static void RunDataPage(ref Web AretVal)
        {
            AretVal = new InvestmentProductFinalDataPage();
        }

        public static void RunDataPageEdit(ref Web AretVal)
        {
            AretVal = new InvestmentProductFinalDataPageEdit();
        }

        public static void RunDataPageNew(ref Web AretVal)
        {
            AretVal = new InvestmentProductFinalDataPageNew();
        }

        public static void RunDataPageDelete(ref Web AretVal)
        {
            AretVal = new InvestmentProductFinalDataPageDelete();
        }
    }
}