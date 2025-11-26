using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using CorporatePassBooking.Models;
using System.Net.Mail;
using System.Configuration;
using System.Globalization;
using EnterpriseApplicationComponent.Helpers;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using System.Security.Claims;

namespace CorporatePassBooking
{
    public partial class _Default : System.Web.UI.Page
    {
        public DateTime currDay
        { get; set; }

        private string username;
        private string Claimname;
        private string[] usernameArr;
        private string[] claimnameArr;
        public string AdminToolbar_Div_DisplayStyle = "none";
       
        protected void Page_Load(object sender, EventArgs e)
        {
            Utility.GetLogger.Info("Step0 " + username);
            EntraId entraId = new EntraId();
            if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["debug"]))
            {
                username = "abbasalihr";
                Session["Username"] = username;
            }
            else
            {
                username = entraId.GetEntraUserId(Request, Page);
            }

            Utility.GetLogger.Info ("Step1 " + username);
           
            //if (Session["Username"] != null)//Abbas new for Entra ID
            //{
                //username = (string)Session["Username"];

                usernameArr = username.Split('\\');
                if (usernameArr.Length < 2)
                {
                    username = "smustf\\" + username;
                    usernameArr = username.Split('\\');
                }                              

                //AdfsSsoNet35.Helper.WriteAccessLog("Default after Page Load");
                ViewState["IsSysAdmin"] = "N";
                if (CheckIfAdmin())
                {
                    //ViewState["IsSysAdmin"] = "Y";
                    AdminToolbar_Div_DisplayStyle = "block";
                }

                if (!Page.IsPostBack)
                {
                    CSP_CorpPassSelectSMUFacultyAdminResult m = BusinessRules.CorporatePasses.GetCorporatePassSelectSMUFacAdmin(username);
                    if (m == null)
                        lblMessage.Text = "<br/><br/>The system detected you do not have access to the Corporate Pass Booking System. All permanent employees and employees with contract duration of at least one (1) year are eligible for booking of corporate passes."
                        + Environment.NewLine + "For further enquiries, kindly contact " + "<a href= mailto:hradmin@smu.edu.sg>hradmin@smu.edu.sg</a>";

                    // Abbas Belinda Requested to remove this validation as now staff can book more than 12
                    /*
                    if (BusinessRules.CorporatePasses.GetCorporatePassRequestForByYr(DateTime.Now.Year, usernameArr[1]) > 11)
                        ModalPopupExtViewAlert.Show();
                     */

                    LoadFilter();
                    LoadCorpPassTotalAvail();
                    ListCorporatePasses();
                    currDay = DateTime.Now;
                    ViewState["currDay"] = currDay;
                    RenderCalendar();

                    if (Session["ShowCovidMsg"] == null)
                    {
                        Session["ShowCovidMsg"] = "Y";
                        ModalPopupExtenderCovid19.Show();
                    }
                }
                else
                {
                    currDay = (DateTime)ViewState["currDay"];
                }
           // }
        }

        private void LoadFilter()
        {
            List<CSP_CorpPassSelectAllResult> passes = BusinessRules.CorporatePasses.GetPassesForMonth(DateTime.Now.Date);                    
            //Temp Start Abbas to remove in 1st Dec 2023 
            for (int x = passes.Count-1; x>=0; x--)
            {
                if (passes[x].CorpPassNm == "Singapore Flyer" && passes[x].TotalAvail == 12)
                {                    
                    passes.RemoveAt(x);
                }               
            }
            //Temp End

            cboPassTypeFilter.DataSource = passes;
            cboPassTypeFilter.DataBind();

            cboPassTypeNewBooking.DataSource = passes;
            cboPassTypeNewBooking.DataBind();
        }



        private void LoadFilterOnCalenderChange(DateTime CurrentMonth)
        {
            //DateTime d = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1).AddMonths(1).AddDays(-1);
            DateTime d = CurrentMonth;

            string selectedKey = cboPassTypeFilter.SelectedItem.Value ;

            List<CSP_CorpPassSelectAllResult> passes = BusinessRules.CorporatePasses.GetPassesForMonth(d);        

            cboPassTypeFilter.DataSource = passes;
            cboPassTypeFilter.DataBind();

            cboPassTypeNewBooking.DataSource = passes;
            cboPassTypeNewBooking.DataBind();

            lnkBtnNextMonth.Visible = true;
            lnkBtnPrevMonth.Visible = true;
            lblMessage.Text = string.Empty;

            DateTime nextMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1).AddMonths(1);
            DateTime prevMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1).AddDays(-1);
            if (!BusinessRules.CorporatePasses.IsMonthHasPasses(nextMonth))
            {
                lnkBtnNextMonth.Visible = false; //no passes available next month so disable navigation
            }

            if (!BusinessRules.CorporatePasses.IsMonthHasPasses(prevMonth))
            {
                lnkBtnPrevMonth.Visible = false; //no passes available earlier month so disable navigation
            }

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

            string passName = "Entitlement" + "|" + m.CorpPassNm.Replace("&","and");           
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

                ListItem li = new ListItem();
                li.Text = strEntitlement;
                li.Value = i.ToString();
                cboTotalAvail.Items.Add(li);            
            }
        }

        private void LoadViewCorpPassInfo()
        {
            CSP_CorpPassSelectByIDResult m = BusinessRules.CorporatePasses.GetCorporatePassById(int.Parse(cboPassTypeFilter.SelectedValue));
            //lblViewInfo.Text = m.Description;
            //lblBookingPeriod.Text = "";
            lblPassEntitle.Text = "";
            /* For CR done Abbas */ //Start
            DateTime bookingDate = AddSubWorkingDays(DateTime.Now.Date, int.Parse(ConfigurationSettings.AppSettings["BookingWorkingDays"]), 1);

            string periodStart = null;
            string periodEnd = null;
            if (m.ValidFrom.Date <= bookingDate.Date)
            {
                periodStart = bookingDate.ToString("dd-MMM-yyyy");
            }
            else
            {
                periodStart = m.ValidFrom.ToString("dd-MMM-yyyy");
            }
            periodEnd = m.ValidTo.ToString("dd-MMM-yyyy");

            //lblBookingPeriod.Text = "Current Booking Period : " + periodStart + " to " + periodEnd + " (both days inclusive)";

            string strMaxPerPersons = " (Maximum up to " + m.MaxPerPax + " passes per booking)";
            if(ConfigurationSettings.AppSettings["Entitlement|" + m.CorpPassNm.Replace("&","and")] != null )
            {
                if (m.CorpPassNm == "Singapore Flyer")
                  lblPassEntitle.Text = "Pass Entitlement: " + "1 Pass admits " + ConfigurationSettings.AppSettings["Entitlement|" + m.CorpPassNm.Replace("&", "and")] + strMaxPerPersons;
                else
                  lblPassEntitle.Text = "Pass Entitlement: " + "1 Pass admits " + ConfigurationSettings.AppSettings["Entitlement|" + m.CorpPassNm.Replace("&", "and")];
        
            }
            /* For CR done Abbas */ //End
            
        }

        private void ListCorporatePasses()
        {
            lblMyBooking.Visible = false;

            grdvwCorporatePasses.DataSource = BusinessRules.CorporatePasses.GetCorporatePassRequestByReqADAcct(usernameArr[1]);
            grdvwCorporatePasses.DataBind();

            if (grdvwCorporatePasses.Rows.Count == 0)
            {
                lblMyBooking.Text = "Currently, you do not have any bookings.";
                lblMyBooking.Visible = true;
            }
        }

        private void RenderCalendar()
        {
            bool addMonth = false;
            currDay = new DateTime(currDay.Year, currDay.Month, 1);
            DateTime bookingDate = AddSubWorkingDays(DateTime.Now.Date, int.Parse(ConfigurationSettings.AppSettings["BookingWorkingDays"]), 1);

            if (ViewState["IsSysAdmin"].ToString() != "Y")
            {
                if ((currDay.Year < bookingDate.Year) || (currDay.Year == bookingDate.Year && currDay.Month < bookingDate.Month))
                {
                    currDay = currDay.AddMonths(1);
                    ViewState["currDay"] = currDay;
                }

                DateTime dayNavigation = new DateTime(bookingDate.Year, bookingDate.Month, 1);
                if (currDay.AddMonths(-1) < dayNavigation)
                    addMonth = true;
            }
       
            int currMonth = currDay.Month;


            string bookedBy = "";
            int availPass = 0;
            string holidayNm = "";
            int selectedPass = 0;
            int.TryParse(cboPassTypeFilter.SelectedValue, out selectedPass);
            List<CSP_CorpPassAvailableNoResult> a = BusinessRules.CorporatePasses.GetCorporatePassAvailableNo(currDay.Month.ToString(), currDay.Year.ToString(), selectedPass);
            List<CSP_HolidaySelectResult> e = BusinessRules.CorporatePasses.GetHoliday(currDay.Month.ToString(), currDay.Year.ToString());
            CSP_CorpPassSelectByIDResult pass = BusinessRules.CorporatePasses.GetCorporatePassById(selectedPass);

            RenderCalendarNavigation(addMonth, pass);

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
                RenderDay(currDay, currMonth, ref lbl, ref pnl, holidayNm, bookingDate, passValidFrom, passValidTo, availPass);
                currDay = currDay.AddDays(1);
            }

            LoadViewCorpPassInfo();

            if (pass.IsEpass == "Y")
            {
                //lblFootnoteEPass.Visible = true;
                //lblFootnotePhyPass.Visible = false;
                //CR#32382 Start
                if (ConfigurationSettings.AppSettings["Note|" + pass.CorpPassNm.Replace("&", "and")] != null)
                {

                    lblNote.Text = ConfigurationSettings.AppSettings["Note|" + pass.CorpPassNm.Replace("&", "and")].Replace("(^", "<b>").Replace(")^", "</b>").Replace("$","'");                    
                }
                if (ConfigurationSettings.AppSettings["Operation|" + pass.CorpPassNm.Replace("&", "and")] != null)
                {
                    lblOperation.Text = ConfigurationSettings.AppSettings["Operation|" + pass.CorpPassNm.Replace("&", "and")].Replace("(^", "<b>").Replace(")^", "</b>").Replace("$", "'");       
                }
                if (ConfigurationSettings.AppSettings["NoOfBookingsPerYear|" + pass.CorpPassNm.Replace("&", "and")] != null)
                {
                    lblPassNoOfPass.Text = "Booking Quota Per Staff: " + "" + ConfigurationSettings.AppSettings["NoOfBookingsPerYear|" + pass.CorpPassNm.Replace("&", "and")] + " per attraction per year";
                }

                /*
                switch (pass.CorpPassNm)
                {
                    case "Night Safari":
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "Operation: Thursday to Sunday, eve of Public Holidays & Public Holidays";
                        lblNote.Text = "Note: Pre-booking of time slot is required via Wildlife Reserve's website " + "<b>prior visit<b>";
                        break;
                    case "Singapore Discovery Centre":
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "Operation: Daily";
                        lblNote.Text = "";
                        break;
                    case "Singapore DUCKtours":
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "Operation: Fridays to Mondays, Eve of Public Holidays, Public Holidays and School Holidays";
                        lblNote.Text = "Note: To check tour schedule via Singapore Ducktours’ website & secure a time slot " + "<b>prior visit</b>";
                        break;
                    case "Singapore Flyer":
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "Operation: Thursdays to Sundays and Public Holidays from 2pm – 10pm";
                        lblNote.Text = "";
                        break;
                    case "Singapore Zoo & River Safari":
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "Operation: Daily";
                        lblNote.Text = "Note: Pre-booking of time slot is required via Wildlife Reserve's website " + "<b>prior visit </b>";
                        break;
                    case "The Rink":
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "Operation: Daily except Eve of Public Holidays & Public Holidays (not available for Corporate Pass);";
                        lblNote.Text = "Note: Reservation is <b>compulsory</b> via email after Corporate Letter is issued by HRFA";
                        break;
                    case "Trick Eye Museum Singapore":
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "Operation: Daily except Wednesdays";
                        lblNote.Text = "Note: Pre-booking of time slot is required via Chope! reservation system " + "<b>prior visit</b>";
                        break;
                    case "Gardens by the Bay":
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "Operation: Daily";
                        lblNote.Text = "Note: To exchange a time-slot ticket(s) " + "<b>on the day of visit</b> " + "at the Friends of the Gardens Centre";
                        break;
                    default:
                        //lblFootnoteEPass.Text = "Type of Pass: Corporate Letter";
                        lblOperation.Text = "";
                        lblNote.Text = "";
                        break;
                }   */          

            }
            /*else
            {
                //lblFootnoteEPass.Visible = false;
                //lblFootnotePhyPass.Visible = true;
                if (pass.CorpPassNm == "Gardens by the Bay")
                {
                    lblOperation.Text = "Operation: Daily";
                    lblNote.Text = "Note: To exchange a time-slot ticket(s) " + "<b>on the day of visit</b> " + "at the Friends of the Gardens Centre";

                }
                else if (pass.CorpPassNm == "Singapore Discovery Centre")
                {
                    lblOperation.Text = "Operation: Tuesdays to Sundays, Public Holidays and School Holidays";
                    lblNote.Text = "";
                }
            }*/
        }

        private void RenderPass(DateTime currDay, int currMonth, ref Panel pnl, int availPass, string bookedBy, DateTime bookingDate, DateTime? passValidFrom, DateTime? passValidTo, int selectedPass)
        {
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

        private void RenderDay(DateTime currDay, int currMonth, ref LinkButton lblDay, ref Panel pnl, string holidayNm, DateTime bookingDate, DateTime? passValidFrom, DateTime? passValidTo, int availPass)
        {
            lblDay.Width = 113;
            lblDay.CssClass = "CalDayLabel";
            pnl.CssClass = "CalDay";

            if ((currDay.Month != currMonth) || 
                (ViewState["IsSysAdmin"].ToString() != "Y" && currDay < bookingDate) ||
                (currDay < passValidFrom.Value.Date) ||
                (currDay > passValidTo.Value.Date))
            {
                lblDay.CssClass = "CalDayLabelDisabled";
                pnl.CssClass = "CalDayDisabled";
                pnl.Attributes["OnClick"]="";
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

            if (availPass > 0)
            {
                lblDay.CommandArgument = currDay.Day.ToString();
                lblDay.ToolTip = "Click to apply for corporate pass";
                pnl.ToolTip = lblDay.ToolTip;
                pnl.Attributes["OnClick"] = "javascript:__doPostBack('" + lblDay.ClientID + "','')";
            }
            else
            {
                lblDay.Enabled = false;
                lblDay.CssClass = "CalDayLabelDisabled";
                pnl.ToolTip = null;
                pnl.Attributes["OnClick"] = string.Empty;
            }

            if (holidayNm != "" || currDay.DayOfWeek.ToString().ToLower() == "saturday" || currDay.DayOfWeek.ToString().ToLower() == "sunday") //Saturday or Sunday
            {
                pnl.CssClass = "CalDayWeekendHoliday";
                lblDay.CssClass = "CalDayWeekendHolidayLabelDisabled";
            }
            if (holidayNm != "")
            lblDay.CssClass = "CalHolidayLabel";

        }

        private void RenderCalendarNavigation(bool addMonth, CSP_CorpPassSelectByIDResult pass)
        {
            lnkBtnPrevMonth.Text = "<< " + currDay.AddMonths(-1).ToString("MMMM yyyy");
            lnkBtnCurrMonth.Text = currDay.ToString("MMMM yyyy");
            lnkBtnNextMonth.Text = currDay.AddMonths(1).ToString("MMMM yyyy") + " >>";
            lnkBtnPrevMonth.Visible = true;
            if (addMonth && ViewState["IsSysAdmin"].ToString() != "Y")
                 lnkBtnPrevMonth.Visible = false;


            DateTime nextMonth = new DateTime(currDay.Year, currDay.Month, 1).AddMonths(1);
            if (BusinessRules.CorporatePasses.IsMonthHasPasses(nextMonth, pass))
            {
                lnkBtnNextMonth.Visible = true;
            }
            else
            {
                lnkBtnNextMonth.Visible = false; //no passes available next month so disable navigation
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
            grdvwCorporatePasses.PageIndex = e.NewPageIndex;
            ListCorporatePasses();
            RenderCalendar();
            ModalPopupExtMyBooking.Show();
        }

        protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TextBox txtBox = new TextBox();
                txtBox.Visible = true;
                string a = e.Row.Cells[1].Text;

                if (DateTime.Now.Date > AddSubWorkingDays(DateTime.Parse(e.Row.Cells[1].Text), int.Parse(ConfigurationSettings.AppSettings["BookingWorkingDays"]), -1))
                    e.Row.Cells[4].Visible = false;
            }
        }

        protected void OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteCorporatePass")
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                ListItem item = new ListItem();

                if (DateTime.Now.Date > AddSubWorkingDays(DateTime.Parse(row.Cells[1].Text), int.Parse(ConfigurationSettings.AppSettings["BookingWorkingDays"]), -1))
                {
                    //Check bookings are only cancelled 7 days before collection date
                    //display error message?
                    return;
                }
                BusinessRules.CorporatePasses.DeleteCorporatePassRequest(Convert.ToInt32(e.CommandArgument));
                ListCorporatePasses();
                RenderCalendar();
                ModalPopupExtMyBooking.Show();
            }
        }

        protected void lnkBtnNewBooking_Click(object sender, EventArgs e)
        {
            string dateDay = string.Empty;
            LinkButton lbtn = (LinkButton)sender;
            if (lbtn != null)
            {
                dateDay = lbtn.CommandArgument;
            }

            cboPassTypeNewBooking.SelectedValue = cboPassTypeFilter.SelectedValue;
            LoadCorpPassTotalAvail();
            calExtBookingDt.SelectedDate = DateTime.Parse(dateDay + "-" + lnkBtnCurrMonth.Text);
            cboTotalAvail.SelectedIndex = 0;
            txtContactNo.Text = "";
            RenderCalendar();
            ModalPopupExtNewBooking.Show();
        }

        protected void CusValidation(object source, ServerValidateEventArgs args)
        {
            DateTime dateValue;
            args.IsValid = true;

            //Validate Date field is datetype
            if (!DateTime.TryParseExact(txtBookingDt.Text, "dd-MMM-yyyy", new CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out dateValue))
            {
                cusVal.ErrorMessage = "Please enter a valid visit date like 01-Dec-2011";
                args.IsValid = false;
            }
            //Requestor has exceeded 12 successful bookings per calendar year
            //CR-34207 27 May 2022 This is taken care at checking of number of booking per staff per attraction per yeay
           /* else if ((BusinessRules.CorporatePasses.GetCorporatePassRequestForByYr(DateTime.Parse(txtBookingDt.Text).Year, usernameArr[1]) > 11) && (ConfigurationManager.AppSettings["EnablePerYearQuotaChecking"].ToString() == "true"))
            {
                cusVal.ErrorMessage = "You reached your quota of 12 successful bookings per calender year";
                args.IsValid = false;
            }*/
            //Bookings : Made 7 working days in advance
            else if (DateTime.Now.Date > AddSubWorkingDays(DateTime.Parse(txtBookingDt.Text), int.Parse(ConfigurationSettings.AppSettings["BookingWorkingDays"]), -1))
            {
                cusVal.ErrorMessage = "You need to make the booking, at least " + ConfigurationSettings.AppSettings["BookingWorkingDays"] + " working days in advance";
                args.IsValid = false;
            }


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
                //cusVal.ErrorMessage = "The attraction is closed for your loan period of <br>" + expectedCollectDt.ToString("dd-MMM-yyyy") + "(Collection Date) to " + expectedReturnDt.ToString("dd-MMM-yyyy") + " (Returning Date)";
                //CR#31005
                if (pass.CorpPassNm == "The Rink")
                cusVal.ErrorMessage = "The Corporate Pass is not applicable to use on " + Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(txtBookingDt.Text);
                else
                cusVal.ErrorMessage = "The attraction is closed for your visit date " + Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(txtBookingDt.Text);
                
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
            DateTime expectedCollectDt = (pass.IsEpass == "Y") ? visitDate : AddSubWorkingDays(visitDate, 1, -1);
            DateTime expectedReturnDt = (pass.IsEpass == "Y") ? visitDate.AddDays(1) : AddSubWorkingDays(visitDate, 1, 1);
            DateTime expectedCollectDt2 = expectedCollectDt;
            DateTime expectedCollectDt3 = expectedCollectDt;
            cusVal.ErrorMessage = pass.IsEpass == "Y" ? 
                                  "There is no corporate pass available for your loan on <br>" + expectedCollectDt.ToString("dd-MMM-yyyy") : 
                                  "There is no corporate pass available for your loan period of <br>" + expectedCollectDt.ToString("dd-MMM-yyyy") + "(Collection Date) to " + expectedReturnDt.ToString("dd-MMM-yyyy") + " (Returning Date)";
            int? bookingDayPass = 0;
           
            while (expectedCollectDt < expectedReturnDt)
            {               
                bookingDayPass = BusinessRules.CorporatePasses.GetCorporatePassAvailableNoByDt(expectedCollectDt, int.Parse(cboPassTypeNewBooking.SelectedValue));
                if (bookingDayPass < int.Parse(cboTotalAvail.SelectedItem.Value.ToString()))
                {     
                    if(pass.IsEpass == "Y") 
                     args.IsValid = false;
                    else if(pass.IsEpass != "Y" && expectedCollectDt <= pass.ValidTo)
                     args.IsValid = false;
                }
                else if (bookingDayPass >= int.Parse(cboTotalAvail.SelectedItem.Value.ToString()))
                {                       
                    if ((pass.IsEpass != "Y") && expectedCollectDt.Date == DateTime.Parse(txtBookingDt.Text).Date)
                    {                       
                        cusVal.ErrorMessage = "Pass is only available for collection on the visit date (after 2pm) and to return the next working morning. Pls write to hradmin@smu.edu.sg so we can book on your behalf if you are still keen to book. Thank you.<br>";
                    }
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
                List<CSP_CorpPassReqSelectByLoanPeriodReqADAcctResult> m = BusinessRules.CorporatePasses.GetCorporatePassRequestByLoanPeriodReqADAcct(expectedCollectDt2, usernameArr[1]);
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
                {
                    break;
                }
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
                cusVal.ErrorMessage = "You can only request up to " + n.MaxPerPax + " pass per visit";
            }

            if (!args.IsValid)
            {
                RenderCalendar();
                ModalPopupExtNewBooking.Show();
            }                   

            //Abbas New Changes 2017Oct17                     
            List<CSP_CorpPassReqSelectByReqADAcctResult> nList = BusinessRules.CorporatePasses.GetCorporatePassRequestByReqADAcct(usernameArr[1]);
            bool EnableSameDayBookingChecking = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSameDayBookingChecking"]);
            //CR-34207 27 May 2022
            int NoOfBookingsPerDay = Convert.ToInt32(ConfigurationManager.AppSettings["NumberOfBookingsPerDay"]);            
            if (EnableSameDayBookingChecking)
            {
                int countBooking = nList.FindAll(m => m.CreatedOn.ToString("dd-MMM-yyyy") == DateTime.Now.ToString("dd-MMM-yyyy")).Count;
                if (countBooking >= NoOfBookingsPerDay)////CR-34207 27 May 2022 Increased to 2
                //if (nList.FindAll(m => m.CreatedOn.ToString("dd-MMM-yyyy") == DateTime.Now.ToString("dd-MMM-yyyy")).Count > 0)
                {
                    args.IsValid = false;
                    cusVal.ErrorMessage = "Only "+ NoOfBookingsPerDay +" booking(s) per day.  Please try again another day";
                }             
               /* if (!args.IsValid)
                {
                    RenderCalendar();
                    ModalPopupExtNewBooking.Show();
                }*/ //for duplicate listing in calendar
            }

            int NumberOfBookingsOnSameVisitDate = Convert.ToInt32(ConfigurationManager.AppSettings["NumberOfBookingsPerDay"]);
            int countSameVisitDayBooking = nList.FindAll(m => m.LoanDt.ToString("dd-MMM-yyyy") == visitDate.ToString("dd-MMM-yyyy")).Count;
            if (countSameVisitDayBooking >= NumberOfBookingsOnSameVisitDate)
            {
                args.IsValid = false;
                cusVal.ErrorMessage = "Only " + NumberOfBookingsOnSameVisitDate + " booking(s) per visit day.  Please choose another visit day";             
            }

            //Abbas New Changes CR-29471 Restrict 2 bookings per attraction per staff per year for visits from 1 Jan 2020 
            string format = "dd-MMM-yyyy";
            DateTime dteDateValue;
            //List<CSP_CorpPassReqSelectByReqADAcctResult> nList1 = BusinessRules.CorporatePasses.GetCorporatePassRequestByReqADAcct(usernameArr[1]);
          
            //bool checkDate = DateTime.TryParseExact(ConfigurationManager.AppSettings["NumberOfBookingPerStaffPerYearStartFrom"],format,CultureInfo.InvariantCulture,DateTimeStyles.None, out dteDateValue);
            var checkMorethan2Attractions = nList.FindAll(m => m.LoanDt.Year == DateTime.Parse(txtBookingDt.Text).Year && m.CorpPassNm == cboPassTypeNewBooking.SelectedItem.Text.ToString());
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
            string sendMailSuccess = "";
            if (Page.IsValid)
            {
                var pass = BusinessRules.CorporatePasses.GetCorporatePassById(int.Parse(cboPassTypeNewBooking.SelectedValue));
                DateTime expectedCollectDt = (pass.IsEpass == "Y") ? DateTime.Parse(txtBookingDt.Text) : AddSubWorkingDays(DateTime.Parse(txtBookingDt.Text), 1, -1);
                DateTime expectedReturnDt = (pass.IsEpass == "Y") ? DateTime.Parse(txtBookingDt.Text).AddDays(1) : AddSubWorkingDays(DateTime.Parse(txtBookingDt.Text), 1, 1);
                string entitlement = ConfigurationManager.AppSettings["Entitlement|" + pass.CorpPassNm.Replace("&","and")];

                CSP_CorpPassSelectSMUFacultyAdminResult m = BusinessRules.CorporatePasses.GetCorporatePassSelectSMUFacAdmin(username);
                if (BusinessRules.CorporatePasses.AddCorporatePassRequest(int.Parse(cboPassTypeNewBooking.SelectedValue), usernameArr[1], m.FULLNAME, txtContactNo.Text.Trim(), short.Parse(cboTotalAvail.SelectedValue), DateTime.Parse(txtBookingDt.Text), expectedCollectDt, expectedReturnDt, username, username).Value > 0)
                {
                    sendMailSuccess = sendingMail(m.FULLNAME, expectedCollectDt, expectedReturnDt, m.EMAIL_ADDRESS, pass.IsEpass, entitlement);
                    if (sendMailSuccess == "Sent")
                    {
                        if (pass.IsEpass == "Y")
                        {

                            string confirmMessage = FormConfirmationMessage(expectedCollectDt, expectedReturnDt, pass.IsEpass, entitlement);
                            lblNewBookingSuccess.Text = confirmMessage;
                            /*lblNewBookingSuccess.Text = "Your Corporate Pass booking has been confirmed.<br><br>" +
                                                        "Please note that we are issuing authorisation letter with e-Pass. " +
                                                        "The letter will be sent to you via your SMU email address a few days prior to the visit date. " +
                                                        "Entry to this attraction is strictly on the visit date. " +
                                                        "No collection or returning of passes is required with this scheme.";*/
                        }
                        else
                        {
                            string confirmMessage = FormConfirmationMessage(expectedCollectDt, expectedReturnDt, pass.IsEpass, entitlement);
                            lblNewBookingSuccess.Text = confirmMessage;
                            /*lblNewBookingSuccess.Text = "Your Corporate Pass booking has been confirmed.<br><br>" + 
                                                        "We are still issuing physical pass for this attraction. " + 
                                                        "Please remember to collect the pass(es) from OHRFA on " + expectedCollectDt.ToString("dd-MMM-yyyy") + " between 3pm to 4pm and return the pass(es) on " + expectedReturnDt.ToString("dd-MMM-yyyy") + " by 11am.";*/
                        }
                    }
                    ModalPopupNewBookingSuccess.Show();
                }
                else 
                {
                    lblNewBookingInfo.Text = "Your booking is not successful. There is no available pass for your visit date. Please select other dates.";
                    ModalPopupNewBookingInfo.Show();
                }
                ListCorporatePasses();
                RenderCalendar();
            }
        }

        private string sendingMail(string senderName, DateTime expectedCollectDt, DateTime expectedReturnDt, string senderEmail, string isEpass, string entitlement)
        {
            string strPassTypeName = cboPassTypeNewBooking.SelectedItem.Text;
            string strEntitlement = GetEntitlementDescription(entitlement);  

            MailMessage mail = new MailMessage();
            System.Text.StringBuilder emailMsg = new System.Text.StringBuilder();
            emailMsg.Append("<HTML>");
            emailMsg.Append("<HEAD>");
            emailMsg.Append("<title>Corporate Pass Booking</title>");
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
            emailMsg.Append("<td colspan=2>Dear " + senderName + ",<br><br>");
            emailMsg.Append("Your Corporate Pass booking has been confirmed.<br><br>");
            emailMsg.Append("<hr size=1 with=100%></td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td vAlign=top width=5%></td>");
            emailMsg.Append("<td vAlign=top width=20%><b>Pass:</b></td>");
            emailMsg.Append("<td vAlign=top width=70%>" + cboPassTypeNewBooking.SelectedItem + "<br></td>");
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
            emailMsg.Append("<td valign=top>" + txtBookingDt.Text.Trim() + "</td>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("</tr>");
            emailMsg.Append("<tr>");
            emailMsg.Append("<td></td>");
            emailMsg.Append("<td vAlign=top><b>Pass Entitlement:</b></td>");
            //emailMsg.Append(strEntitlement);
            emailMsg.Append("<td valign=top>" + strEntitlement + "</td>");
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

            mail.IsBodyHtml = true;
            mail.From = new MailAddress(ConfigurationSettings.AppSettings["EmailFrm"]);
            mail.To.Clear();
            mail.To.Add(new MailAddress(senderEmail));
            mail.Subject = "Corporate Pass Booking";
            mail.Body = emailMsg.ToString();
            Utility.SendEmail(mail); //Temp Abbas
            return "Sent";
        }

        protected void cboPassTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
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
                else if(entitleno > 1)
                {
                    strEntitlement = "1 Pass admits " + entitleno.ToString() +  " Persons";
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


        private bool CheckIfAdmin()
        {
            string[] sysAdmin = ConfigurationSettings.AppSettings["SysAdmin"].Split(';');

            for (int i = 0; i < sysAdmin.Length; i++)
            {
                if (usernameArr[1] == sysAdmin[i])
                    return true;
            }
            return false;
        }

        private string FormConfirmationMessage(DateTime expectedCollectDt, DateTime expectedReturnDt, string isEpass, string entitlement)
        {
            string strEntitlement = GetEntitlementDescription(entitlement);  
            System.Text.StringBuilder emailMsg = new System.Text.StringBuilder();             
            emailMsg.Append("<table width=400 align=center border=0>");
            emailMsg.Append("<tr><td></td></tr><tr><td valign=top width=5%></td>");            
            emailMsg.Append("<td colspan=3>Your Corporate Pass booking has been confirmed.<br>");               
            emailMsg.Append("</td></tr><tr><td></td></tr><tr><td valign=top width=5%>");
            emailMsg.Append("</td><td valign=top width=25%><b>Pass:</b></td><td valign=top width=65%>");
            emailMsg.Append(cboPassTypeNewBooking.SelectedItem);              
            emailMsg.Append("</td><td valign=top width=5%></td></tr><tr><td></td><td valign=top><b>Quantity:</b></td>");
            emailMsg.Append("<td valign=top>"+ cboTotalAvail.SelectedItem.Value.ToString() + "</td><td></td></tr>");         
            emailMsg.Append("<tr><td></td><td valign=top><b>Visit Date:</b></td><td valign=top>");
            emailMsg.Append(txtBookingDt.Text.Trim());
            emailMsg.Append("</td><td></td></tr><tr><td></td><td valign=top><b>Pass Entitlement:</b></td>");
            emailMsg.Append("<td valign=top>");
            emailMsg.Append(strEntitlement);
            //emailMsg.Append("1 Pass admits " + entitlement +  " Person(s)");
            emailMsg.Append("</td><td></td></tr><tr><td></td><td colspan=2></td><td></td></tr><tr><td></td>");
            emailMsg.Append("<td colspan=2><p>");
            if (isEpass == "Y")
            {
                emailMsg.Append("Please note that the authorisation letter with e-Pass will be sent to you via your SMU email address a few days prior to the visit date. Entry to this attraction is strictly based on the name and visit date stated in the letter.");
            }
            else
            {
                emailMsg.Append("We are still issuing physical pass for this attraction. Please remember to collect the pass from OHRFA on " + expectedCollectDt.ToString("dd-MMM-yyyy") + " between 3pm to 4pm and return it on " + expectedReturnDt.ToString("dd-MMM-yyyy") + " by 11am.");
            }
            emailMsg.Append("</p></td><td></td></tr></table>");
            return emailMsg.ToString();
        }
    }
}