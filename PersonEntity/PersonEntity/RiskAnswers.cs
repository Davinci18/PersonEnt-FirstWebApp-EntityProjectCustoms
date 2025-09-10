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
    public class clientRiskAnswers : DataPage
    {
        private string _clientId;

        public clientRiskAnswers()
            : base("", "", "")
        {

            GetTabs();
            _clientId = GetContextInfo("Person", fieldname: "Pers_PersonId");
            ContinueButton = false;

            var ResponseRecord = FindCurrentRecord("Person");
            //Record ResponseRecord = FindRecord("ResponseTable", "resp_ClientPerson=" + _clientId);
            int ResponseClientID = ResponseRecord.GetFieldAsInt("Pers_PersonId");
            //int ResponseClientID = ResponseRecord.GetFieldAsInt("resp_ClientPerson");


            QuerySelect query = new QuerySelect();
            query.SQLCommand = "SELECT Pers_FirstName FROM Person WHERE Pers_PersonId =" + ResponseClientID;
            query.ExecuteReader(); // Runs the query against the database

            string ClientName = query.FieldValue("Pers_FirstName").ToString();
            AddContent("<h1>Here are <span style='color: red; font-weight: bold; font-size: 24px;'>" + ClientName + "</span> answers: </h1>");

            AddContent(HTML.Form());
            AddContent(HTML.InputHidden("HiddenMode", ((int)Sage.Mode.Save).ToString()));
        }

        public override void BuildContents()
        {
            HorizontalPanel listPannel = new HorizontalPanel();
            List ResponseQuestionList = new List("QuestionnaireAnswers");
            ResponseQuestionList.Filter = $"resp_ClientPerson = {_clientId} AND resp_primaryQuesGroupMasterID IS NOT NULL";
            ResponseQuestionList.PadBottom = false;
            ResponseQuestionList.RowsPerScreen = 15;
            listPannel.Add(ResponseQuestionList);
            listPannel.AddAttribute(name: "width", "100%");
            AddContent(listPannel);


            base.BuildContents();
        }

    }
}


