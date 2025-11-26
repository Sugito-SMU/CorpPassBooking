using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using EnterpriseApplicationComponent.Helpers;
using CorporatePassBooking.Models;
using System.Configuration;

namespace CorporatePassBooking
{
    public partial class AdmCancelPass : System.Web.UI.Page
    {
        private string loginusername ;

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["init"] = 0;
            //loginusername = Utility.GetUserId();
            EntraId entraId = new EntraId();
            loginusername = entraId.GetEntraUserId(Request, Page);
            //AdfsSsoNet35.Helper.WriteAccessLog("Page Load");

            if (!Page.IsPostBack)
            {
                LoadFilter();
            }
        }

        private void LoadFilter()
        {            
            cboPassTypeFilter.DataSource = BusinessRules.CorporatePasses.GetCorporatePassesSelectCurr(DateTime.Now.Date);
            cboPassTypeFilter.DataBind();
            cboPassTypeFilter.Items.Insert(0, new ListItem("All", "0"));
        }

        [System.Web.Services.WebMethodAttribute(EnableSession = true), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] SuggestStaffEmailID(string prefixText, int count, string contextKey)
        {
            if (contextKey != CorporatePassBooking.Utility.GetSessionRandomKey())
                throw new ArgumentException("Invalid request");
            BusinessRules.Staff stf = new CorporatePassBooking.BusinessRules.Staff();
            System.Collections.ArrayList alstStaff = stf.SuggestStaffByID(prefixText);
            return (String[])alstStaff.ToArray(typeof(string));
        }

        [System.Web.Services.WebMethodAttribute(EnableSession = true), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] SuggestStaffName(string prefixText, int count, string contextKey)
        {
            if (contextKey != CorporatePassBooking.Utility.GetSessionRandomKey())
                throw new ArgumentException("Invalid request");
            BusinessRules.Staff stf = new CorporatePassBooking.BusinessRules.Staff();
            System.Collections.ArrayList alstStaff = stf.SuggestStaffByName(prefixText);
            return (String[])alstStaff.ToArray(typeof(string));
        }

        protected void OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdvwCorporatePasses.PageIndex = e.NewPageIndex;
            string strStaffID = txtStaffEmailID.Text.Trim();

            ListCorporatePasses(strStaffID, false, false);
        }
        protected void OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteCorporatePass")
            {
                Int32 BookingID = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                List<CSP_CorpPassReqSelectByReqADAcctResult> oSearchResults = BusinessRules.CorporatePasses.GetCorpPassReqSelectByReqADAcctPassIDStfName(txtStaffEmailID.Text.Trim(), Convert.ToInt32(cboPassTypeFilter.SelectedValue), txtStaffName.Text.Trim());
                List<CSP_CorpPassReqSelectByReqADAcctResult> oBooking = oSearchResults.FindAll(delegate(CSP_CorpPassReqSelectByReqADAcctResult d) { return d.CorpPassReqID == BookingID; });

                BusinessRules.CorporatePasses.DeleteCorporatePassRequest(BookingID);
                //Abbas new changes
                //sendConfirmationEmail(oBooking, BookingID, row.Cells[1].Text, row.Cells[2].Text, row.Cells[3].Text);
                sendConfirmationEmail(oBooking, BookingID, oBooking.First().CorpPassNm, oBooking.First().LoanDt.ToString("dd-MMM-yyyy"),
                    oBooking.First().ReqNoPass.ToString());
                string strStaffID = txtStaffEmailID.Text.Trim();

                ListCorporatePasses(strStaffID, false, false);
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string strStaffID = txtStaffEmailID.Text.Trim();

            ListCorporatePasses(strStaffID, false, false);
        }



        private void ListCorporatePasses(string StaffID, bool isForCollection, bool isForReturn)
        {
            lblMyBooking.Visible = false;
            DateTime dtNow = DateTime.Now ;
            DateTime collectDtFrom = DateTime.MinValue;
            DateTime collectDtTo = DateTime.MaxValue;
            DateTime returnDtFrom = DateTime.MinValue;
            DateTime returnDtTo = DateTime.MaxValue;

            //grdvwCorporatePasses.DataSource = BusinessRules.CorporatePasses.GetCorpPassReqSelectByReqADAcctPassIDStfName(StaffID, Convert.ToInt32(cboPassTypeFilter.SelectedValue), txtStaffName.Text.Trim()) ;  
            
            List<CSP_CorpPassReqSelectByReqADAcctResult> oResult = BusinessRules.CorporatePasses.GetCorpPassReqSelectByReqADAcctPassIDStfName(StaffID, Convert.ToInt32(cboPassTypeFilter.SelectedValue), txtStaffName.Text.Trim());
            if (rbtnCollectDate.Checked)
            {
                if (!string.IsNullOrEmpty(txtCollectDt.Text))
                {
                    DateTime.TryParse(txtCollectDt.Text, out collectDtFrom);
                }
                if (!string.IsNullOrEmpty(txtCollectDtTo.Text))
                {
                    DateTime.TryParse(txtCollectDtTo.Text, out collectDtTo);
                }
            }
            else if (rbtnReturnDate.Checked)
            {
                if (!string.IsNullOrEmpty(txtReturnDt.Text))
                {
                    DateTime.TryParse(txtReturnDt.Text, out returnDtFrom);
                }
                if (!string.IsNullOrEmpty(txtReturnDtTo.Text))
                {
                    DateTime.TryParse(txtReturnDtTo.Text, out returnDtTo);
                }
            }
            //oResult = oResult.Where(x => (x.ExpectedCollectDt >= collectDtFrom) && (x.ExpectedCollectDt <= collectDtTo) &&
            //                            (x.ExpectedReturnDt >= returnDtFrom) && (x.ExpectedReturnDt <= returnDtTo))
            //                .OrderBy(x => x.ReqNm)
            //                .ThenByDescending(x => x.ExpectedCollectDt).ToList();
            oResult = oResult.Where(x => (x.ExpectedCollectDt >= collectDtFrom) && (x.ExpectedCollectDt <= collectDtTo) &&
                                        (x.ExpectedReturnDt >= returnDtFrom) && (x.ExpectedReturnDt <= returnDtTo))
                            .OrderBy(x => x.ExpectedCollectDt).ToList();
                            //.ThenByDescending(x => x.ExpectedCollectDt).ToList();

            if ((rbtnCollectDate.Checked) && (collectDtFrom >= DateTime.Now.Date) && (oResult.Count > 0))
            {
                toggleCollectionButton(true);
                if (isForCollection || isForReturn)
                {
                    SendEmailReminder(oResult, isForCollection, isForReturn);
                }
            }
            else if ((rbtnReturnDate.Checked) && (returnDtFrom >= DateTime.Now.Date) && (oResult.Count > 0))
            {
                toggleReturnButton(true);
                if (isForCollection || isForReturn)
                {
                    SendEmailReminder(oResult, isForCollection, isForReturn);
                }
            }
            else
            {
                toggleCollectionButton(false);
                toggleReturnButton(false);
            }

            grdvwCorporatePasses.DataSource = oResult;
            grdvwCorporatePasses.DataBind();


            if (grdvwCorporatePasses.Rows.Count == 0)
            {
                lblMyBooking.Text = "No bookings.";
                lblMyBooking.Visible = true;
            }
        }



        private string sendConfirmationEmail(List<CSP_CorpPassReqSelectByReqADAcctResult> oBooking, Int32 BookingID, string PassName, string BookingDate, string NumPass)
        {
            MailMessage mail = new MailMessage();
            System.Text.StringBuilder emailMsg = new System.Text.StringBuilder();


            if (oBooking.Count == 0)
                return string.Empty;

            emailMsg.Append("<HTML>");
            emailMsg.Append("<HEAD>");
            emailMsg.Append("<title>Corporate Pass Cancellation (By Administrator)</title>");
            emailMsg.Append("<style type='text/css'>");
            emailMsg.Append("<!--");
            emailMsg.Append("BODY {");
            emailMsg.Append("FONT-WEIGHT: normal; FONT-SIZE: 13px; COLOR: #444444; FONT-FAMILY: Verdana, Arial, Helvetica, sans-serif; TEXT-DECORATION: none");
            emailMsg.Append("}");
            emailMsg.Append(".tableframe {");
            emailMsg.Append("border: 1px solid #666666;");
            emailMsg.Append("}");
            emailMsg.Append("-->");
            emailMsg.Append("</style></head>");
            emailMsg.Append("<BODY>");
            emailMsg.Append("<br>");
            emailMsg.Append("<table class=tableframe width=800 align=center border=0>");
            emailMsg.Append("<tr><td colspan=4>&nbsp;</td></tr>");
            emailMsg.Append("<tr><td colspan=4>&nbsp;</td></tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td colspan=2><br><br>");
            emailMsg.Append("Corporate Pass booking is cancelled.<br><br>");
            emailMsg.Append("<hr size=1 with=100%></td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("<td vAlign=top width=15%><b>Staff:</b></td>");
            emailMsg.Append("<td vAlign=top width=75%>" + oBooking[0].ReqNm + "<br></td>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("<td vAlign=top width=15%><b>Pass:</b></td>");
            emailMsg.Append("<td vAlign=top width=75%>" + PassName + "<br></td>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td vAlign=top><b>Quantity:</b></td>");
            emailMsg.Append("<td valign=top>" + NumPass + "</td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td vAlign=top><b>Visit Date:</b></td>");
            emailMsg.Append("<td valign=top>" + BookingDate + "</td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td vAlign=top><b>Cancelled By:</b></td>");
            emailMsg.Append("<td valign=top>" + loginusername + "</td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td colspan=2><hr size=1 with=100%></td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<br>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td colspan=2><br><br>");
            emailMsg.Append("<br>");
            emailMsg.Append("</td><td></td></tr>");
            emailMsg.Append("<tr><td>&nbsp;</td></tr>");
            emailMsg.Append("<tr><td>&nbsp;</td></tr>");
            emailMsg.Append("</table>");
            emailMsg.Append("</body>");
            emailMsg.Append("</HTML>");

            string sAdminBookOnBehalf_EmailTo = ConfigurationManager.AppSettings["AdminBookOnBehalf_EmailTo"];
            if (sAdminBookOnBehalf_EmailTo == "")
            {
                return "";
            }

            mail.IsBodyHtml = true;
            mail.From = new MailAddress(ConfigurationSettings.AppSettings["EmailFrm"]);
            mail.To.Clear();
            mail.To.Add(new MailAddress(sAdminBookOnBehalf_EmailTo));

            mail.Subject = "Corporate Pass Booking Cancellation : [" + PassName + "] for " + oBooking[0].ReqNm;
            mail.Body = emailMsg.ToString();
            Utility.SendEmail(mail);
            return "Sent";
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            cboPassTypeFilter.ClearSelection();
            cboPassTypeFilter.SelectedIndex = 0;
            txtStaffEmailID.Text = string.Empty;
            txtStaffName.Text = string.Empty;

            rbtnCollectDate.Checked = true;
            toggleCollectionDate(rbtnCollectDate.Checked);
            toggleCollectionButton(false);
            rbtnReturnDate.Checked = false;
            toggleReturnDate(rbtnReturnDate.Checked);
            toggleReturnButton(false);

            grdvwCorporatePasses.DataSource = null;
            grdvwCorporatePasses.DataBind();
        }

        private void SendEmailReminder(List<CSP_CorpPassReqSelectByReqADAcctResult> bookingRecords, bool isForCollection, bool isForReturn)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string emailTemplate = string.Empty;

            if (isForCollection)
            {
                emailTemplate = File.ReadAllText(basePath + "\\" + "collection_reminder_template.html");
            }
            else if (isForReturn)
            {
                emailTemplate = File.ReadAllText(basePath + "\\" + "return_reminder_template.html");
            }

            if (bookingRecords != null)
            {
                foreach (CSP_CorpPassReqSelectByReqADAcctResult bRec in bookingRecords)
                {
                    if (bRec.IsEpass != "Y")
                    {
                        CSP_CorpPassSelectSMUFacultyAdminResult m = BusinessRules.CorporatePasses.GetCorporatePassSelectSMUFacAdmin("smustf\\" + bRec.ReqADAcct);
                        if ((m != null) && (!string.IsNullOrEmpty(m.EMAIL_ADDRESS)))
                        {
                            string requestorEmailSubject = string.Empty;
                            string adminEmailSubject = string.Empty;
                            if (isForCollection)
                            {
                                requestorEmailSubject = ConfigurationManager.AppSettings["CollectionReminder_RequestorSubject"];
                                adminEmailSubject = ConfigurationManager.AppSettings["CollectionReminder_AdminSubject"];
                            }
                            else if (isForReturn)
                            {
                                requestorEmailSubject = ConfigurationManager.AppSettings["ReturnReminder_RequestorSubject"];
                                adminEmailSubject = ConfigurationManager.AppSettings["ReturnReminder_AdminSubject"];
                            }

                            string requestorEmailTo = m.EMAIL_ADDRESS;
                            requestorEmailSubject = requestorEmailSubject.Replace("{PassName}", bRec.CorpPassNm);
                            requestorEmailSubject = requestorEmailSubject.Replace("{CollectionDate}", string.Format("{0:dd-MMM-yyyy}", bRec.ExpectedCollectDt));
                            requestorEmailSubject = requestorEmailSubject.Replace("{ReturnDate}", string.Format("{0:dd-MMM-yyyy}", bRec.ExpectedReturnDt));

                            string adminEmailTo = ConfigurationManager.AppSettings["EmailReminderAdminTo"];
                            adminEmailSubject = adminEmailSubject.Replace("{PassName}", bRec.CorpPassNm);
                            adminEmailSubject = adminEmailSubject.Replace("{CollectionDate}", string.Format("{0:yyyy-MM-dd}", bRec.ExpectedCollectDt));
                            adminEmailSubject = adminEmailSubject.Replace("{ReturnDate}", string.Format("{0:yyyy-MM-dd}", bRec.ExpectedReturnDt));
                            adminEmailSubject = adminEmailSubject.Replace("{RequestedBy}", bRec.ReqNm);

                            string emailBody = string.Format("{0}", emailTemplate);
                            emailBody = emailBody.Replace("{SenderName}", bRec.ReqNm);
                            emailBody = emailBody.Replace("{PassName}", bRec.CorpPassNm);
                            emailBody = emailBody.Replace("{Quantity}", string.Format("{0}", bRec.ReqNoPass));
                            emailBody = emailBody.Replace("{BookingDate}", string.Format("{0:dd-MMM-yyyy}", bRec.LoanDt));
                            emailBody = emailBody.Replace("{CollectionDate}", string.Format("{0:dd-MMM-yyyy}", bRec.ExpectedCollectDt));
                            emailBody = emailBody.Replace("{ReturnDate}", string.Format("{0:dd-MMM-yyyy}", bRec.ExpectedReturnDt));

                            MailMessage requestorMail = new MailMessage();
                            requestorMail.From = new MailAddress(ConfigurationSettings.AppSettings["EmailFrm"]);
                            requestorMail.To.Add(new MailAddress(requestorEmailTo));
                            requestorMail.Subject = requestorEmailSubject;
                            requestorMail.IsBodyHtml = true;
                            requestorMail.Body = emailBody;
                            Utility.SendEmail(requestorMail);

                            MailMessage adminMail = new MailMessage();
                            adminMail.From = new MailAddress(ConfigurationSettings.AppSettings["EmailFrm"]);
                            adminMail.To.Add(new MailAddress(adminEmailTo));
                            adminMail.Subject = adminEmailSubject;
                            adminMail.IsBodyHtml = true;
                            adminMail.Body = emailBody;
                            Utility.SendEmail(adminMail);
                        }
                    }
                }
            }

        }

        protected void btnCollectEmail_Click(object sender, EventArgs e)
        {
            string strStaffID = txtStaffEmailID.Text.Trim();
            ListCorporatePasses(strStaffID, true, false);
        }

        protected void btnReturnEmail_Click(object sender, EventArgs e)
        {
            string strStaffID = txtStaffEmailID.Text.Trim();
            ListCorporatePasses(strStaffID, false, true);
        }


        private void toggleCollectionButton(bool isEnabled)
        {
            if (isEnabled)
            {
                btnCollectEmail.Enabled = true;
                btnCollectEmail.CssClass = "buttonDiv positive";
                btnCollectEmail.OnClientClick = "return confirm('Are you sure to send collection reminder to the requestors in the booking list?');";
            }
            else
            {
                btnCollectEmail.Enabled = false;
                btnCollectEmail.CssClass = "buttonDiv";
                btnCollectEmail.OnClientClick = string.Empty;
            }
        }

        private void toggleReturnButton(bool isEnabled)
        {
            if (isEnabled)
            {
                btnReturnEmail.Enabled = true;
                btnReturnEmail.CssClass = "buttonDiv positive";
                btnReturnEmail.OnClientClick = "return confirm('Are you sure to send return reminder to the requestors in the booking list?');"; ;
            }
            else
            {
                btnReturnEmail.Enabled = false;
                btnReturnEmail.CssClass = "buttonDiv";
                btnReturnEmail.OnClientClick = string.Empty;
            }
        }


        private void toggleCollectionDate(bool isEnabled)
        {
            if (isEnabled)
            {
                txtCollectDt.Enabled = true;
                calExtCollectDt.Enabled = true;
                txtCollectDtTo.Enabled = true;
                calExtCollectDtTo.Enabled = true;
                btnCollectEmail.Enabled = true;
            }
            else
            {
                txtCollectDt.Text = string.Empty;
                txtCollectDt.Enabled = false;
                calExtCollectDt.Enabled = false;
                txtCollectDtTo.Text = string.Empty;
                txtCollectDtTo.Enabled = false;
                calExtCollectDtTo.Enabled = false;
                btnCollectEmail.Enabled = false;
            }
        }

        private void toggleReturnDate(bool isEnabled)
        {
            if (isEnabled)
            {
                txtReturnDt.Enabled = true;
                calExtReturnDt.Enabled = true;
                txtReturnDtTo.Enabled = true;
                calExtReturnDtTo.Enabled = true;
                btnReturnEmail.Enabled = true;
            }
            else
            {
                txtReturnDt.Text = string.Empty;
                txtReturnDt.Enabled = false;
                calExtReturnDt.Enabled = false;
                txtReturnDtTo.Text = string.Empty;
                txtReturnDtTo.Enabled = false;
                calExtReturnDtTo.Enabled = false;
                btnReturnEmail.Enabled = false;
            }
        }

        protected void rbtnCollectDate_CheckedChanged(object sender, EventArgs e)
        {
            toggleCollectionDate(rbtnCollectDate.Checked);
            toggleCollectionButton(false);
            toggleReturnDate(rbtnReturnDate.Checked);
            toggleReturnButton(false);
        }

        protected void rbtnReturnDate_CheckedChanged(object sender, EventArgs e)
        {
            toggleCollectionDate(rbtnCollectDate.Checked);
            toggleCollectionButton(false);
            toggleReturnDate(rbtnReturnDate.Checked);
            toggleReturnButton(false);
        }
    }
}
