using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using CorporatePassBooking.Models;
using System.Net.Mail;
using System.Configuration;
using System.Globalization;
using EnterpriseApplicationComponent.Helpers;
using System.Data;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using System.Security.Claims;


namespace CorporatePassBooking
{
    public partial class AdmBookPass : System.Web.UI.Page
    {
        public string STAFF_DOMAIN_PREFIX = "smustf\\";

        public DateTime currDay
        { get; set; }

        private string loginusername;
        private string[] loginusernameArr;

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["init"] = 0;
            // loginusername = Utility.GetUserId();
            EntraId entraId = new EntraId();
            loginusername = entraId.GetEntraUserId(Request, Page);
           
            loginusernameArr = loginusername.Split('\\');
            if (loginusernameArr.Length < 2)
            {
                loginusername = "smustf\\" + loginusername;
                loginusernameArr = loginusername.Split('\\');
            }             


            //AdfsSsoNet35.Helper.WriteAccessLog("Page Load");

            //check administrator role
            if (CheckIfAdmin() == false)
                {
                    Response.Clear();
                    Response.Write("You are not authorized to access this page.");
                    Response.End();
                    return;
                }

                ViewState["IsSysAdmin"] = "Y";

                if (!Page.IsPostBack)
                {
                    LoadFilter(); //ok
                    LoadCorpPassTotalAvail(); //ok
                                              //LoadViewCorpPassInfo();
                    currDay = DateTime.Now;
                    ViewState["currDay"] = currDay;
                    LoadNavigationNextMonth(new DateTime(currDay.Year, currDay.Month, 1));
                    RenderCalendar();
                }
                else
                {
                    currDay = (DateTime)ViewState["currDay"];
                }

                txtStaffEmailID.Attributes.Add("onblur", "GetStaffByEmailID();");
                txtStaffEmailID.Attributes.Add("onkeyup", "SetContextKey_aceStaffEmailID();");
                txtStaffName.Attributes.Add("onblur", "GetStaffByName();");
                txtStaffName.Attributes.Add("onkeyup", "SetContextKey_aceStaffName();");
            }         
        //}

        private void LoadFilter()
        {   
            List<CSP_CorpPassSelectAllResult> passes = BusinessRules.CorporatePasses.GetPassesForMonth(DateTime.Now.Date);
            cboPassTypeFilter.DataSource = passes;
            cboPassTypeFilter.DataBind();

            cboPassTypeNewBooking.DataSource = passes;
            cboPassTypeNewBooking.DataBind();
        }

        private void LoadNavigationNextMonth(DateTime CurrentMonth)
        {
            lnkBtnNextMonth.Enabled = true;
            lnkBtnNextMonth.ToolTip = string.Empty;          

            DateTime nextMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1).AddMonths(1);           
           if (BusinessRules.CorporatePasses.IsMonthHasPasses(nextMonth))
            {
                lnkBtnNextMonth.Visible = true;
                lnkBtnNextMonth.ToolTip = "";
            }
            else
            {
                lnkBtnNextMonth.Visible = false; //no passes available next month so disable navigation
                lnkBtnNextMonth.ToolTip = "No valid passes next month";
            }           

        }


        private void LoadFilterOnCalenderChange(DateTime CurrentMonth)
        {
            DateTime d = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1).AddMonths(1).AddDays(-1);

            string selectedKey = cboPassTypeFilter.SelectedItem.Value;

            List<CSP_CorpPassSelectAllResult> passes = BusinessRules.CorporatePasses.GetPassesForMonth(d);
            cboPassTypeFilter.DataSource = passes;
            cboPassTypeFilter.DataBind();

            cboPassTypeNewBooking.DataSource = passes;
            cboPassTypeNewBooking.DataBind();

           
            ListItem li = cboPassTypeFilter.Items.FindByValue(selectedKey);
            if (li != null)
                li.Selected = true;

            li = cboPassTypeNewBooking.Items.FindByValue(selectedKey);
            if (li != null)
                li.Selected = true;
        }


        private void LoadCorpPassTotalAvail()
        {
            cboTotalAvail.Items.Clear();
            CSP_CorpPassSelectByIDResult m = BusinessRules.CorporatePasses.GetCorporatePassById(int.Parse(cboPassTypeNewBooking.SelectedValue));
            string passName = "Entitlement" + "|" + m.CorpPassNm.Replace("&", "and");  
            string entitlementNoOfPass = ConfigurationManager.AppSettings[passName];        
            for (int i = 1; i <= m.MaxPerPax; i++)
            {
                string strEntitlement = string.Empty;
                string strPerson = string.Empty;
                if (Convert.ToInt32(entitlementNoOfPass) > 1)
                    strPerson = "Persons";
                else
                    strPerson = "Person";
                if (i == 1)
                    strEntitlement = i.ToString() + " " + "(" + i.ToString() + " Pass admits " + entitlementNoOfPass + " " + strPerson + ")";
                else
                    strEntitlement = i.ToString() + " " + "(" + i.ToString() + " Passes admit " + (i * Convert.ToInt32(entitlementNoOfPass)) + " " + "Persons" + ")";
   
                //if (i == 1)
                //    s = i.ToString() + " " + "(" + i.ToString() + " Pass admits " + entitlementNoOfPass + " " + "Person" + ")";
                //else
                //    s = i.ToString() + " " + "(" + i.ToString() + " Passes admits " + (i * Convert.ToInt32(entitlementNoOfPass)) + " " + "Persons" + ")";

                ListItem li = new ListItem();
                li.Text = strEntitlement;
                li.Value = i.ToString();
                cboTotalAvail.Items.Add(li);             
               
            }
        }

        private void RenderCalendar()
        {
            bool addMonth = false;
            currDay = new DateTime(currDay.Year, currDay.Month, 1);
            DateTime bookingDate = DateTime.Now.Date;
            int currMonth = currDay.Month;
            string bookedBy = "";
            int availPass = 0;
            string holidayNm = "";
            int selectedPass = 0;
            int.TryParse(cboPassTypeFilter.SelectedValue, out selectedPass);
            List<CSP_CorpPassAvailableNoResult> a = BusinessRules.CorporatePasses.GetCorporatePassAvailableNo(currDay.Month.ToString(), currDay.Year.ToString(), selectedPass);
            List<CSP_HolidaySelectResult> e = BusinessRules.CorporatePasses.GetHoliday(currDay.Month.ToString(), currDay.Year.ToString());
            CSP_CorpPassSelectByIDResult pass = BusinessRules.CorporatePasses.GetCorporatePassById(selectedPass);
            RenderCalendarNavigation(pass);

            switch (currDay.DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    break;
                case DayOfWeek.Monday:
                    currDay = currDay.AddDays(-1); break;
                case DayOfWeek.Tuesday:
                    currDay = currDay.AddDays(-2); break;
                case DayOfWeek.Wednesday:
                    currDay = currDay.AddDays(-3); break;
                case DayOfWeek.Thursday:
                    currDay = currDay.AddDays(-4); break;
                case DayOfWeek.Friday:
                    currDay = currDay.AddDays(-5); break;
                case DayOfWeek.Saturday:
                    currDay = currDay.AddDays(-6); break;
            }

            for (int i = 1; i <= 42; i++)
            {
                Panel pnl = (Panel)tblCalendar.FindControl("Panel" + i.ToString());
                if (pnl == null) continue;
                LinkButton lbl = (LinkButton)pnl.FindControl("lnkBtnDay" + i.ToString());
                if (lbl == null) continue;

                bookedBy = "Booked By :";
                holidayNm = "";
                availPass = 0;

                List<CSP_CorpPassAvailableNoResult> b = a.FindAll(delegate(CSP_CorpPassAvailableNoResult d) { return d.bookingDt == currDay.Date; });
                foreach (CSP_CorpPassAvailableNoResult c in b)
                {
                    if (c.availablePasses.HasValue)
                    {
                        availPass = c.availablePasses.Value;
                    }
                    if (c.reqADAcct == "NIL") break;
                    bookedBy += "<br>" + c.reqNm + " [ " + c.reqADAcct + " | " + c.reqTel + " ] " + "- " + c.reqNoPass + " Pass";
                }

                List<CSP_HolidaySelectResult> f = e.FindAll(delegate(CSP_HolidaySelectResult h) { return h.bookingDt == currDay.Date; });
                foreach (CSP_HolidaySelectResult g in f)
                {
                    holidayNm = "[" + holidayNm + g.HolidayNm + "] &nbsp;";
                }

                DateTime? passValidFrom = null;
                DateTime? passValidTo = null;
                if (pass != null)
                {
                    passValidFrom = pass.ValidFrom;
                    passValidTo = pass.ValidTo;
                }
                RenderPass(currDay, currMonth, ref pnl, availPass, bookedBy, bookingDate, passValidFrom, passValidTo, selectedPass);
                RenderDay(currDay, currMonth, ref lbl, ref pnl, holidayNm, bookingDate, availPass, passValidFrom, passValidTo);
                currDay = currDay.AddDays(1);
            }
        }

        private void RenderPass(DateTime currDay, int currMonth, ref Panel pnl, int availPass, string bookedBy, DateTime bookingDate, DateTime? passValidFrom, DateTime? passValidTo, int selectedPass)
        {
            //if (currDay.Month == currMonth && (ViewState["IsSysAdmin"].ToString() == "Y" || currDay >= bookingDate))
            if ((currDay.Month == currMonth) && 
                (ViewState["IsSysAdmin"].ToString() == "Y" || currDay >= bookingDate) &&
                (currDay >= passValidFrom.Value.Date) &&
                (currDay <= passValidTo.Value.Date))
            {
                HyperLink lbl = new HyperLink();

                lbl.Width = 113;

                 //Abbas CR-31523 Part 2
                if (BusinessRules.CorporatePasses.GetCorporatePassBlockoutExists(currDay, currDay.AddDays(1), selectedPass).Value)
                    availPass = 0;
                // End

                lbl.Text = "Available - " + availPass;
                lbl.CssClass = "CalEvent";

                if (bookedBy == "Booked By :")
                    bookedBy = "No bookings made";

                if (ViewState["IsSysAdmin"].ToString() == "Y")
                    lbl.Attributes.Add("Available", bookedBy);

                pnl.Controls.Add(lbl);

                
            }
            else
            {
                for (int i = pnl.Controls.Count - 1; i >= 0; i--)
                {
                    pnl.Controls.RemoveAt(i);
                }
                pnl.Controls.Clear();
            }
        }

        private void RenderDay(DateTime currDay, int currMonth, ref LinkButton lblDay, ref Panel pnl, string holidayNm, DateTime bookingDate, int availPass, DateTime? passValidFrom, DateTime? passValidTo)
        {
            lblDay.Width = 113;
            lblDay.CssClass = "CalDayLabel";
            pnl.CssClass = "CalDay";

            //if ( currDay.Month != currMonth || 
            //    (ViewState["IsSysAdmin"].ToString() != "Y" && 
            //    currDay < bookingDate) )
            if ((currDay.Month != currMonth ||
                (ViewState["IsSysAdmin"].ToString() != "Y" && currDay < bookingDate))  ||
                (currDay < passValidFrom.Value.Date) ||
                (currDay > passValidTo.Value.Date))
            {
                lblDay.CssClass = "CalDayLabelDisabled";
                pnl.CssClass = "CalDayDisabled";
                pnl.Attributes["OnClick"] = "";
                pnl.ToolTip = "";
                return;
            }

            if (currDay.Day == 1)
            {
                lblDay.Text = holidayNm + currDay.ToString("MMM ") + currDay.Day.ToString();
            }
            else
            {
                lblDay.Text = holidayNm + currDay.Day.ToString();
            }

            if (currDay == DateTime.Now.Date)
            {
                lblDay.CssClass = "CalCurrentDayLabel";
            }

            if (availPass <= 0)
            {
                lblDay.Enabled = false;
                lblDay.ToolTip = string.Empty;
                pnl.CssClass = "CalDayDisabled";
                pnl.Attributes["OnClick"] = "";
                pnl.ToolTip = "";
            }
            else
            {
                lblDay.CommandArgument = currDay.Day.ToString();
                lblDay.ToolTip = "Click to apply for corporate pass";
                pnl.ToolTip = lblDay.ToolTip;
                pnl.Attributes["OnClick"] = "javascript:__doPostBack('" + lblDay.ClientID + "','')";
            }
        }

        private void RenderCalendarNavigation(CSP_CorpPassSelectByIDResult pass)
        {
            lnkBtnPrevMonth.Text = "<< " + currDay.AddMonths(-1).ToString("MMMM yyyy");
            lnkBtnCurrMonth.Text = currDay.ToString("MMMM yyyy");
            lnkBtnNextMonth.Text = currDay.AddMonths(1).ToString("MMMM yyyy") + " >>";

            DateTime nextMonth = new DateTime(currDay.Year, currDay.Month, 1).AddMonths(1);
            DateTime prevMonth = new DateTime(currDay.Year, currDay.Month, 1).AddDays(-1);
            if (BusinessRules.CorporatePasses.IsMonthHasPasses(nextMonth, pass))
            {
                lnkBtnNextMonth.Enabled = true;
                lnkBtnNextMonth.Visible = true;
                lnkBtnNextMonth.ToolTip = string.Empty;
            }
            else
            {
                lnkBtnNextMonth.Enabled = false; //no passes available next month so disable navigation
                lnkBtnNextMonth.Visible = false;
                lnkBtnNextMonth.ToolTip = "No valid passes next month";
            }

            if (BusinessRules.CorporatePasses.IsMonthHasPasses(prevMonth, pass))
            {
                lnkBtnPrevMonth.Enabled = true;
                lnkBtnPrevMonth.Visible = true;
                lnkBtnPrevMonth.ToolTip = string.Empty;
            }
            else
            {
                lnkBtnPrevMonth.Enabled = false; //no passes available earlier month so disable navigation
                lnkBtnPrevMonth.Visible = false;
                lnkBtnPrevMonth.ToolTip = "No valid passes previous month";
            }



        }

        protected void lnkBtnNextMonth_Click(object sender, EventArgs e)
        {
            //cr16241:feliciachua
            LoadFilterOnCalenderChange(new DateTime(currDay.Year, currDay.Month, 1).AddMonths(1));
            //end cr
            currDay = currDay.AddMonths(1);
            ViewState["currDay"] = currDay;
            RenderCalendar();
        }

        protected void lnkBtnPrevMonth_Click(object sender, EventArgs e)
        {
            //cr16241:feliciachua
            LoadFilterOnCalenderChange(new DateTime(currDay.Year, currDay.Month, 1).AddMonths(-1));
            //end cr
            currDay = currDay.AddMonths(-1);
            ViewState["currDay"] = currDay;
            RenderCalendar();
        }

        protected void lnkBtnCurrMonth_Click(object sender, EventArgs e)
        {
            ViewState["currDay"] = currDay;
            RenderCalendar();
        }

        protected void OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            RenderCalendar();
        }

        //protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        TextBox txtBox = new TextBox();
        //        txtBox.Visible = true;
        //        string a = e.Row.Cells[1].Text;

        //        if (DateTime.Now.Date > AddSubWorkingDays(DateTime.Parse(e.Row.Cells[1].Text), int.Parse(ConfigurationSettings.AppSettings["BookingWorkingDays"]), -1))
        //            e.Row.Cells[4].Visible = false;
        //    }
        //}

        

        protected void lnkBtnNewBooking_Click(object sender, EventArgs e)
        {
            string dateDay = string.Empty;

            //get calender date selected
            LinkButton lbtn = (LinkButton)sender;
            if (lbtn != null)
            {
                dateDay = lbtn.CommandArgument;
            }

            //get pass type selected
            cboPassTypeNewBooking.SelectedValue = cboPassTypeFilter.SelectedValue;

            LoadCorpPassTotalAvail();
            
            //default visit date range to selected date only
            calExtBookingDt.SelectedDate = DateTime.Parse(dateDay + "-" + lnkBtnCurrMonth.Text);
            cboTotalAvail.SelectedIndex = 0;

            //reset staff booking detail
            txtContactNo.Text = string.Empty ;
            txtStaffEmailID.Text = string.Empty;
            txtStaffName.Text = string.Empty;
            lblStaffDept.Text = string.Empty;

            RenderCalendar();
            ModalPopupExtNewBooking.Show();
        }

        protected void CusValidation(object source, ServerValidateEventArgs args)
        {           
            DateTime dateValue;
            DateTime dateValueTo;
            args.IsValid = true;

            string sUserID = txtStaffEmailID.Text.Trim();
            //string[] sUserIDArr = sUserID.Split('\\');

            //Validate Date field is datetype
            if (!DateTime.TryParseExact(txtBookingDt.Text, "dd-MMM-yyyy", new CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out dateValue))
            {
                cusVal.ErrorMessage = "Please enter a valid visit date like 01-Dec-2011";
                args.IsValid = false;
            }
                /*
            //Requestor has exceeded 12 successful bookings per calendar year
            else if (BusinessRules.CorporatePasses.GetCorporatePassRequestForByYr(DateTime.Parse(txtBookingDt.Text).Year, sUserID) > 11)
            {
                cusVal.ErrorMessage = "Staff has reached max quota of successful bookings for this calender year";
                args.IsValid = false;
            }*/
            //Bookings : Made <n> working days in advance
            //else if (DateTime.Now.Date > AddSubWorkingDays(DateTime.Parse(txtBookingDt.Text), int.Parse(ConfigurationSettings.AppSettings["BookingWorkingDays"]), -1))
            //{
            //    cusVal.ErrorMessage = "You need to make the booking, at least " + ConfigurationSettings.AppSettings["BookingWorkingDays"] + " working days in advance";
            //    args.IsValid = false;
            //}

            if (!args.IsValid)
            {
                RenderCalendar();
                ModalPopupExtNewBooking.Show();
                return;
            }

            //CR#31005
            var pass = BusinessRules.CorporatePasses.GetCorporatePassById(int.Parse(cboPassTypeNewBooking.SelectedValue));

            //Check visit date against opening dates for attraction - e.g. Wild Wild Wet is closed on Tues. Staff should not be able to book the corporate pass
            if (BusinessRules.CorporatePasses.GetCorporatePassBlockoutExists(DateTime.Parse(txtBookingDt.Text), DateTime.Parse(txtBookingDt.Text).AddDays(1), int.Parse(cboPassTypeNewBooking.SelectedValue)).Value)
            {
                //CR#31005
                if (pass.CorpPassNm == "The Rink")
                    cusVal.ErrorMessage = "The Corporate Pass is not applicable to use on " + Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(txtBookingDt.Text);
                else
                    cusVal.ErrorMessage = "The attraction is closed on visit date " + Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(txtBookingDt.Text);
               
                //CR#31005
                //cusVal.ErrorMessage = "The attraction is closed on visit date " + Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(txtBookingDt.Text);
                args.IsValid = false;
            }

            if (!args.IsValid)
            {
                RenderCalendar();
                ModalPopupExtNewBooking.Show();
                return;
            }

            //CR#31005
            //var pass = BusinessRules.CorporatePasses.GetCorporatePassById(int.Parse(cboPassTypeNewBooking.SelectedValue));

            //Corporate Pass is still available - Check no of people who borrowed it didnt exceed limit
            DateTime visitDate = DateTime.Parse(txtBookingDt.Text);
            DateTime expectedCollectDt = visitDate;
            DateTime expectedReturnDt = (pass.IsEpass == "Y") ? visitDate.AddDays(1) : AddSubWorkingDays(visitDate, 1, 1);
            DateTime expectedCollectDt2 = expectedCollectDt;
            DateTime expectedCollectDt3 = expectedCollectDt;
            cusVal.ErrorMessage = pass.IsEpass == "Y" ?
                                  "There is no corporate pass available for the loan on <br>" + expectedCollectDt.ToString("dd-MMM-yyyy") :
                                  "There is no corporate pass available for the loan period of <br>" + expectedCollectDt.ToString("dd-MMM-yyyy") + "(Collection Date) to " + expectedReturnDt.ToString("dd-MMM-yyyy") + " (Returning Date)";
            while (expectedCollectDt < expectedReturnDt)
            {
                int? bookingDayPass = BusinessRules.CorporatePasses.GetCorporatePassAvailableNoByDt(expectedCollectDt, int.Parse(cboPassTypeNewBooking.SelectedValue));
                
                if (bookingDayPass < int.Parse(cboTotalAvail.SelectedItem.Value.ToString()))
                {
                    args.IsValid = false;
                }
                expectedCollectDt = expectedCollectDt.AddDays(1);
            }

            if (!args.IsValid)
            {
                RenderCalendar();
                ModalPopupExtNewBooking.Show();
                return;
            }

            bool isEntered = false;
            //Requestor has no more than 1 corporate pass on any date - check that dropdownlist = maxperpax they can book
            // check they dont hv bookings on the same date
            while (expectedCollectDt2 < expectedReturnDt)
            {
                Boolean disableOldValidationForSameVisitDayBooking = Convert.ToBoolean(ConfigurationManager.AppSettings["DisableOldValidationForSameVisitDayBooking"]);
                            
                List<CSP_CorpPassReqSelectByLoanPeriodReqADAcctResult> m = BusinessRules.CorporatePasses.GetCorporatePassRequestByLoanPeriodReqADAcct(expectedCollectDt2, sUserID);
                foreach (CSP_CorpPassReqSelectByLoanPeriodReqADAcctResult a in m)
                {
                    if ((pass.IsEpass != "Y") && (a.IsEpass != "Y"))
                    {
                        if ((pass.CorpPassID == a.CorpPassID) &&
                            (expectedCollectDt3.Date <= a.LoanDt.Date) &&
                            (visitDate >= a.LoanDt))
                        {
                            if (disableOldValidationForSameVisitDayBooking)
                            {
                                args.IsValid = false;
                                cusVal.ErrorMessage = "No more booking as you already have 1 booking made for this attraction during this period";
                                isEntered = true;
                            }
                        }
                    }
                    if (visitDate.Date == a.LoanDt.Date)
                    {
                        //if (disableOldValidationForSameVisitDayBooking)                       
                        if (pass.CorpPassID == a.CorpPassID)                       
                        {
                            args.IsValid = false;
                             //cusVal.ErrorMessage = "You cannot have more than 1 corporate pass on same visit date";
                            cusVal.ErrorMessage = "You cannot have more than 1 corporate pass for the same attraction on same visit date";
                            isEntered = true;
                        }
                    }
                }
                if (isEntered)
                    break;
                expectedCollectDt2 = expectedCollectDt2.AddDays(1);
            }

            if (!args.IsValid)
            {
                RenderCalendar();
                ModalPopupExtNewBooking.Show();
                return;
            }

            //Don't exceed Max Per Pax limit
            CSP_CorpPassSelectByIDResult n = BusinessRules.CorporatePasses.GetCorporatePassById(int.Parse(cboPassTypeNewBooking.SelectedValue));
            if (args.IsValid && (n.MaxPerPax < int.Parse(cboTotalAvail.SelectedItem.Value.ToString())))
            {
                args.IsValid = false;
                cusVal.ErrorMessage = "Staff can only request up to " + n.MaxPerPax + " pass per visit";
            }

            if (!args.IsValid)
            {
                RenderCalendar();
                ModalPopupExtNewBooking.Show();
            }

            //Abbas New Changes 2017Oct17                     
            List<CSP_CorpPassReqSelectByReqADAcctResult> nList = BusinessRules.CorporatePasses.GetCorporatePassRequestByReqADAcct(sUserID);
            //CR-34207 27 May 2022                
            bool EnableSameDayBookingChecking = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSameDayBookingChecking"]);
            int NoOfBookingsPerDay = Convert.ToInt32(ConfigurationManager.AppSettings["NumberOfBookingsPerDay"]);
            if (EnableSameDayBookingChecking)
            {
                if (nList.FindAll(m => m.CreatedOn.ToString("dd-MMM-yyyy") == DateTime.Now.ToString("dd-MMM-yyyy")).Count >= NoOfBookingsPerDay)
                {
                    args.IsValid = false;
                    cusVal.ErrorMessage = "Only " + NoOfBookingsPerDay + " booking(s) per day.  Please try again another day";
                }
                if (!args.IsValid)
                {
                    RenderCalendar();
                    ModalPopupExtNewBooking.Show();
                }
            }

            //Abbas New Changes CR-29471 Restrict 2 bookings per attraction per staff per year for visits from 1 Jan 2020
            string format = "dd-MMM-yyyy";
            DateTime dteDateValue;
            //List<CSP_CorpPassReqSelectByReqADAcctResult> nList1 = BusinessRules.CorporatePasses.GetCorporatePassRequestByReqADAcct(usernameArr[1]);

            //bool checkDate = DateTime.TryParseExact(ConfigurationManager.AppSettings["NumberOfBookingPerStaffPerYearStartFrom"], format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dteDateValue);
            var checkMorethan2Attractions = nList.FindAll(m => m.LoanDt.Year == DateTime.Parse(txtBookingDt.Text).Year && m.CorpPassNm == cboPassTypeNewBooking.SelectedItem.Text.ToString());
          
            //var checkMorethan2Attractions = nList.FindAll(m => m.LoanDt.Year == DateTime.Parse(txtBookingDt.Text).Year && m.CorpPassID == int.Parse(cboPassTypeNewBooking.SelectedValue));
            //CR-34207 27 May 2022
            int numberOfBookingPerStaffCalendarYear = 2;
            if (ConfigurationSettings.AppSettings["NoOfBookingsPerYear|" + pass.CorpPassNm.Replace("&", "and")] != null)
            {
                numberOfBookingPerStaffCalendarYear = Convert.ToInt32(ConfigurationSettings.AppSettings["NoOfBookingsPerYear|" + pass.CorpPassNm.Replace("&", "and")]);
            }
            if (checkMorethan2Attractions.Count >= numberOfBookingPerStaffCalendarYear)
           //if (checkMorethan2Attractions.Count >= int.Parse(ConfigurationManager.AppSettings["NumberOfBookingPerStaffPerYear"]) && DateTime.Parse(txtBookingDt.Text) >= dteDateValue)
            {
                args.IsValid = false;
                //cusVal.ErrorMessage = "You reached your quota of 2 bookings per attractions per calendar year";
                cusVal.ErrorMessage = "You reached your quota of " + numberOfBookingPerStaffCalendarYear + " visits per attraction per calendar year";
            }
            if (!args.IsValid)
            {
                RenderCalendar();
                ModalPopupExtNewBooking.Show();
            }
     


        }

        protected void btnNewBooking_Click(object sender, EventArgs e)
        {
            string sStaffName = txtStaffName.Text.Trim();
            string sStaffID = txtStaffEmailID.Text.Trim();
            string sendMailSuccess = "";
             if (Page.IsValid)
            {
                var pass = BusinessRules.CorporatePasses.GetCorporatePassById(int.Parse(cboPassTypeNewBooking.SelectedValue));
                string entitlement = ConfigurationManager.AppSettings["Entitlement|" + pass.CorpPassNm.Replace("&", "and")];
                string strEntitlement = GetEntitlementDescription(entitlement);
                DateTime expectedCollectDt = DateTime.Parse(txtBookingDt.Text);
                DateTime expectedReturnDt = (pass.IsEpass == "Y") ? DateTime.Parse(txtBookingDt.Text).AddDays(1) : AddSubWorkingDays(DateTime.Parse(txtBookingDt.Text), 1, 1);
                DateTime visitDate = DateTime.Parse(txtBookingDt.Text);
                CSP_CorpPassSelectSMUFacultyAdminResult m = BusinessRules.CorporatePasses.GetCorporatePassSelectSMUFacAdmin(STAFF_DOMAIN_PREFIX + sStaffID);
                if (BusinessRules.CorporatePasses.AddCorporatePassRequest(int.Parse(cboPassTypeNewBooking.SelectedValue), sStaffID, sStaffName, txtContactNo.Text.Trim(), short.Parse(cboTotalAvail.SelectedValue), visitDate, expectedCollectDt, expectedReturnDt, loginusername, loginusername).Value > 0)
                {
                    sendMailSuccess = sendConfirmationEmail(m, visitDate, expectedCollectDt, expectedReturnDt, pass.IsEpass, entitlement);
                    if (sendMailSuccess == "Sent")
                    { 
                        lblNewBookingSuccess.Text = "The booking for corporate Pass is confirmed.<br/><br/>&nbsp;<table borer='0' cellpadding='2' cellspacing='0'>" +
                                                        "<tr> <td>Staff Name</td> <td>:</td> <td>" + m.FULLNAME + "</td> </tr>" +
                                                        "<tr> <td>Corporate Pass</td> <td>:</td> <td>" + cboPassTypeFilter.SelectedItem.Text + "</td> </tr>" +
                                                        "<tr> <td>Visit Date</td> <td>:</td> <td>" + visitDate.ToString("dd-MMM-yyyy") + "</td> </tr>" +
                                                        "<tr> <td>Entitlement</td> <td>:</td> <td>" + strEntitlement + "</td> </tr>" +
                                                        "</table><br/><br/>";                       
                    }
                    ModalPopupNewBookingSuccess.Show();
                }
                else
                {
                    lblNewBookingInfo.Text = "Pass booking is not successful. There are no available passes for your visit date. Please select other dates.";
                    ModalPopupNewBookingInfo.Show();
                }
                RenderCalendar();
            }
        }

        private string sendConfirmationEmail(CSP_CorpPassSelectSMUFacultyAdminResult staff, DateTime visitDate, DateTime expectedCollectDt, DateTime expectedReturnDt, string isEpass, string entitlement)
        {
            string strPassTypeName = cboPassTypeNewBooking.SelectedItem.Text;
            string strEntitlement = GetEntitlementDescription(entitlement); 
            MailMessage mail = new MailMessage();
            System.Text.StringBuilder emailMsg = new System.Text.StringBuilder();

            emailMsg.Append("<HTML>");
            emailMsg.Append("<HEAD>");
            emailMsg.Append("<title>Corporate Pass Booking (By Administrator)</title>");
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
            emailMsg.Append("Your Corporate Pass booking has been confirmed.<br><br>");
            emailMsg.Append("<hr size=1 with=100%></td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("<td vAlign=top width=20%><b>Staff:</b></td>");
            emailMsg.Append("<td vAlign=top width=70%>" + staff.FULLNAME + "<br></td>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("<td vAlign=top width=20%><b>Pass:</b></td>");
            emailMsg.Append("<td vAlign=top width=70%>" + strPassTypeName + "<br></td>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td vAlign=top><b>Quantity:</b></td>");
            emailMsg.Append("<td valign=top>" + cboTotalAvail.SelectedItem.Value.ToString() + "</td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td vAlign=top><b>Visit Date:</b></td>");
            emailMsg.Append("<td valign=top>" + visitDate.ToString("dd-MMM-yyyy") + "</td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td vAlign=top><b>Pass Entitlement:</b></td>");
            emailMsg.Append("<td valign=top>" + strEntitlement + "</td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td vAlign=top><b>Booked By:</b></td>");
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
            emailMsg.Append("<td colspan=2><br>");
            emailMsg.Append("</td><td></td></tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td colspan=2>");
            if (isEpass == "Y")
            {                
                emailMsg.Append("Please note that the authorisation letter with e-Pass will be sent to you via your SMU email address a few days prior to the visit date. Entry to this attraction is strictly based on the name and visit date stated in the letter.");
            }
            else
            {
                emailMsg.Append("We are still issuing physical pass for this attraction. Please remember to collect the pass from OHRFA on " + expectedCollectDt.ToString("dd-MMM-yyyy") + " between 3pm to 4pm and return it on " + expectedReturnDt.ToString("dd-MMM-yyyy") + " by 11am.");
            }
            emailMsg.Append("<br><br>To view your bookings, please access the Corporate Pass Booking System and click on 'My Bookings'.<br><br>");
            //emailMsg.Append("<br><br><span style='color:red'>Note:</span><br> <span style='color:red'>Please note that issuance of the Pass/ePass will be contingent upon the re-opening of the attractions. Your bookings will be automatically cancelled if no Pass/ePass is issued due to closure of the attractions, hence your booking quota will not be affected.</span><br><br>");
            emailMsg.Append("Best Regards<br>");
            emailMsg.Append("HR Administration</td><td></td></tr>");
            emailMsg.Append("<tr><td>&nbsp;</td></tr>");
            emailMsg.Append("<tr><td>&nbsp;</td></tr>");
            emailMsg.Append("</table>");
            emailMsg.Append("</body>");
            emailMsg.Append("</HTML>");

            string sAdminBookOnBehalf_EmailTo = ConfigurationManager.AppSettings["AdminBookOnBehalf_EmailTo"];
            if (sAdminBookOnBehalf_EmailTo == "")
            {
                sAdminBookOnBehalf_EmailTo = loginusernameArr[1] + "@smu.edu.sg";
            }

            mail.IsBodyHtml = true;
            mail.From = new MailAddress(ConfigurationSettings.AppSettings["EmailFrm"]);
            mail.To.Clear();
            mail.To.Add(new MailAddress(sAdminBookOnBehalf_EmailTo));
            mail.Subject = "Corporate Pass Booking Confirmation : [" + strPassTypeName + "] for " + staff.FULLNAME;
            mail.Body = emailMsg.ToString();
            Utility.SendEmail(mail);
            return "Sent";
        }

        protected void cboPassTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LoadViewCorpPassInfo();
            RenderCalendar();
        }

        protected void cboPassTypeNewBooking_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCorpPassTotalAvail();
            RenderCalendar();
            ModalPopupExtNewBooking.Show();
        }

        private DateTime AddSubWorkingDays(DateTime dtFrom, int nDays, int nDirection)
        {
            for (int i = 1; i <= nDays; i++)
            {
                dtFrom = dtFrom.AddDays(nDirection);
                while (dtFrom.DayOfWeek == DayOfWeek.Sunday || dtFrom.DayOfWeek == DayOfWeek.Saturday || (BusinessRules.CorporatePasses.GetHolidayExists(dtFrom).Value))
                {
                    dtFrom = dtFrom.AddDays(nDirection);
                }
            }
            return dtFrom;
        }

        private bool CheckIfAdmin()
        {
            string[] sysAdmin = ConfigurationSettings.AppSettings["SysAdmin"].Split(';');

            for (int i = 0; i < sysAdmin.Length; i++)
            {
                if (loginusernameArr[1] == sysAdmin[i])
                    return true;
            }
            return false;
        }
        private string GetEntitlementDescription(string entitlement)
        {
            Int32 entitleno = 0;
            entitleno = Convert.ToInt32(cboTotalAvail.SelectedItem.Value.ToString()) * Convert.ToInt32(entitlement);
            string strEntitlement = string.Empty;
            if (Convert.ToInt32(cboTotalAvail.SelectedItem.Value) == 1)
            {
                if (entitleno == 1)
                {
                    strEntitlement = "1 Pass admits 1 Person ";
                }
                else if (entitleno > 1)
                {
                    strEntitlement = "1 Pass admits " + entitleno.ToString() + " Persons";
                }
            }
            else if (Convert.ToInt32(cboTotalAvail.SelectedItem.Value) > 1)
            {
                if (entitleno == 1)
                {
                    strEntitlement = cboTotalAvail.SelectedItem.Value.ToString() + " Passes admit 1 Person";
                }
                else if (entitleno > 1)
                {
                    strEntitlement = cboTotalAvail.SelectedItem.Value.ToString() + " Passes admit " + entitleno.ToString() + " Persons";
                }
            }
            return strEntitlement;

        }
        //private bool checkIsBookingForAdmin(string sUserID)
        //{
        //    string[] sAdmin = ConfigurationManager.AppSettings["SysAdmin"].Split(';');
        //    foreach(string admin in sAdmin)
        //    {
        //        if(admin.ToUpper() == sUserID.ToUpper())
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}
        [System.Web.Services.WebMethodAttribute(EnableSession = true), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] SuggestStaffEmailID(string prefixText, int count, string contextKey)
        {
            if (contextKey != CorporatePassBooking.Utility.GetSessionRandomKey())
                throw new ArgumentException("Invalid request");
            BusinessRules.Staff stf = new CorporatePassBooking.BusinessRules.Staff();
            System.Collections.ArrayList alstStaff = stf.SuggestStaffByID(prefixText);
            return (String[]) alstStaff.ToArray(typeof(string));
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

        [System.Web.Services.WebMethodAttribute(EnableSession = true), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetStaff(string StaffEmailID, string StaffName, string sessionKey)
        {
            if (sessionKey != CorporatePassBooking.Utility.GetSessionRandomKey())
                throw new ArgumentException("Invalid request");
            V_CorpPass_SMUFacultyAdmin oStf;
            BusinessRules.Staff stf = new CorporatePassBooking.BusinessRules.Staff();
            string[] strStaffDetail = new string[4] {"","","",""};

            if (StaffEmailID.Trim() != string.Empty)
            {
                oStf = stf.GetStaffByID(StaffEmailID.Trim());
            }
            else 
            {
                oStf = stf.GetStaffByName(StaffName.Trim());
            }

            strStaffDetail[0] = oStf.StaffNtlTxt == null ? string.Empty : oStf.StaffNtlTxt;
            strStaffDetail[1] = oStf.StaffNm == null ? string.Empty : oStf.StaffNm;
            strStaffDetail[2] = oStf.DeptTxt == null ? string.Empty : oStf.DeptTxt;
            strStaffDetail[3] = oStf.TelNum == null ? string.Empty : oStf.TelNum;
            
            stf = null;

            return strStaffDetail;
        } //GetStaff
       
    }
}
