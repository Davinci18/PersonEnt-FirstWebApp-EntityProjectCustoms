using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace PersonEntity
{
    //static class AppFactory is REQUIRED!
    public static class AppFactory
    {

        public static void RunpersonclientList(ref Web AretVal)
        {
            AretVal = new personclientList();
        }

        public static void runclientAnswer(ref Web AretVal)
        {
            AretVal = new clientAnswers();
        }

        public static void runclientRiskAnswer(ref Web AretVal)
        {
            AretVal = new clientRiskAnswers();
        }
    }
}