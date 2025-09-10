using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Blocks;
using Sage.CRM.Controls;
using Sage.CRM.Data;
using Sage.CRM.HTML;
using Sage.CRM.Utils;
using Sage.CRM.Graphics;
using System.ComponentModel;
using System.Security.Policy;
using System;
using Sage.CRM.Wrapper;
using Sage.CRM.UI;

namespace PersonEntity
{
    public class personclientList : DataPage
    {
        private string _personId;

        public personclientList()
            : base("", "", "")
        {
            _personId = GetContextInfo("Person", fieldname: "Pers_PersonId");
            ContinueButton = false;

            var ClientRecord = FindCurrentRecord("Person");

            int ClientId = ClientRecord.GetFieldAsInt("Pers_PersonId");


            QuerySelect query = new QuerySelect();
            query.SQLCommand = "SELECT Pers_FirstName FROM Person WHERE Pers_PersonId = " + ClientId;
            query.ExecuteReader();

            string ClientName = query.FieldValue("Pers_FirstName").ToString();
            AddContent("<h1>Here is your Clients : <span style='color:red; font-weight: bold; font-size: 24px;'>" + ClientName + "</span></h1>");

            AddContent(HTML.Form()); AddContent(HTML.InputHidden("HiddenMode", ((int)Sage.Mode.Save).ToString()));
        }

        public override void BuildContents()
        {


            HorizontalPanel listPannel = new HorizontalPanel();
            List ClientAdvLinkList = new List("ClientList");
            ClientAdvLinkList.Filter = $"pers_advisor = {_personId}";
            ClientAdvLinkList.PadBottom = true;
            ClientAdvLinkList.RowsPerScreen = 10;
            listPannel.Add(ClientAdvLinkList);
            listPannel.AddAttribute(name: "width", "100%");
            AddContent(listPannel);

            base.BuildContents();
        }
    }
}

