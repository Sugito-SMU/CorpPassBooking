using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using CorporatePassBooking.Models;
using System.Data;
using System.Configuration;

namespace CorporatePassBooking.BusinessRules
{
    public class CorporatePasses
    {
        private static string _connStr = string.Empty;

        public static string ReadElmoFile()
        {
            if (string.IsNullOrEmpty(_connStr))
            {
                string elmoFile = ConfigurationSettings.AppSettings["elmoFile"];
                _connStr = System.IO.File.ReadAllText(elmoFile);
            }
            return _connStr;
        }

        public static List<CSP_CorpPassSelectAllResult> GetCorporatePassesSelectAll()
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_CorpPassSelectAll().ToList();
                //Start
                /*List<CSP_CorpPassSelectAllResult> temp = db.CSP_CorpPassSelectAll().ToList();
                foreach (CSP_CorpPassSelectAllResult s in temp)
                {
                    if (s.CorpPassNm == "ArtScience Museum")
                    {
                        s.MaxPerPax = 1;
                    }                    
                }
                return temp;   */  
                
            }
        }    

        public static List<CSP_CorpPassSelectCurrResult> GetCorporatePassesSelectCurr(DateTime dt)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_CorpPassSelectCurr(dt).ToList();
                //Start
                /*List<CSP_CorpPassSelectCurrResult> temp = db.CSP_CorpPassSelectCurr(dt).ToList();
                foreach (CSP_CorpPassSelectCurrResult s in temp)
                {
                    if (s.CorpPassNm == "ArtScience Museum")
                    {
                        s.MaxPerPax = 1;
                    }
                }
                return temp;*/
                //End               
            }
        }

        public static CSP_CorpPassSelectByIDResult GetCorporatePassById(int? corpPassId)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_CorpPassSelectByID(corpPassId).SingleOrDefault();
                //Start
                /*CSP_CorpPassSelectByIDResult temp = db.CSP_CorpPassSelectByID(corpPassId).SingleOrDefault();
                if (temp.CorpPassNm == "ArtScience Museum")
                {
                    temp.MaxPerPax = 1;

                }
                return temp;*/
                //End
            }
        }

        public static int? GetCorporatePassMaxPerPax(DateTime dt)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                int? maxPerPax = 0;
                db.CSP_CorpPassSelectMaxPerPax(dt, ref maxPerPax);
                return maxPerPax;
            }
        }

        public static int? GetCorporatePassAvailableNoByDt(DateTime loanDt, int corpPassID)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                int? AvailPassNo = 0;
                db.CSP_CorpPassAvailableNoByDt(loanDt, corpPassID, ref AvailPassNo);
                return AvailPassNo;
            }
        }

        public static List<CSP_CorpPassAvailableNoResult> GetCorporatePassAvailableNo(string month, string year, int corpPassID)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                List<CSP_CorpPassAvailableNoResult> result = db.CSP_CorpPassAvailableNo(month,year,corpPassID).ToList();
                for (int i = 0; i < result.Count; i++)
                {
                    result[i].availablePasses = result[i].availablePasses < 0 ? 0 : result[i].availablePasses;
                }
                return result;
            }
        }

        public static int? GetCorporatePassRequestForByYr(int loanYr, string reqADAcct)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                int? BookingsNo = 0;
                db.CSP_CorpPassReqForByYr(loanYr, reqADAcct, ref BookingsNo);
                return BookingsNo;
            }
        }

        public static List<CSP_CorpPassReqSelectByLoanPeriodResult> GetCorporatePassRequestByLoanPeriod(DateTime loanDt, int corpPassID)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_CorpPassReqSelectByLoanPeriod(loanDt, corpPassID).ToList();
            }
        }

        public static List<CSP_CorpPassReqSelectByReqADAcctResult> GetCorporatePassRequestByReqADAcct(string reqADAcct)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_CorpPassReqSelectByReqADAcct(reqADAcct).ToList();
            }
        }

        public static List<CSP_CorpPassReqSelectByLoanPeriodReqADAcctResult> GetCorporatePassRequestByLoanPeriodReqADAcct(DateTime loanDt, string ReqADAcct)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_CorpPassReqSelectByLoanPeriodReqADAcct(loanDt, ReqADAcct).ToList();
            }
        }

        public static int? GetCorporatePassRequestMaxPerPax(DateTime loanDt, int corpPassID, string reqADAcct)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                int? availPassNo = 0;
                db.CSP_CorpPassReqMaxPerPax(loanDt, corpPassID, reqADAcct, ref availPassNo);
                return availPassNo;
            }
        }

        public static int? AddCorporatePassRequest(int CorpPassID, string ReqADAcct, string ReqNm, string ReqTel, short ReqNoPass, DateTime LoanDt, DateTime ExpectedCollectDt, DateTime ExpectedReturnDt, string CreatedBy, string ModifiedBy)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                int? ResCsp = 0;
                db.CSP_CorpPassReqInsert(ref ResCsp, CorpPassID, ReqADAcct, ReqNm, ReqTel, ReqNoPass, LoanDt, ExpectedCollectDt, ExpectedReturnDt, CreatedBy, ModifiedBy);
                return ResCsp;
            }
        }

        public static void DeleteCorporatePassRequest(int corpPassReqID)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                db.CSP_CorpPassReqDelete(corpPassReqID);
            }
        }

        public static List<CSP_HolidaySelectByDtResult> GetHolidayByDt(DateTime dt)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_HolidaySelectByDt(dt).ToList();
            }
        }

        public static List<CSP_HolidaySelectResult> GetHoliday(string month, string year)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_HolidaySelect(month,year).ToList();
            }
        }

        public static CSP_CorpPassSelectSMUFacultyAdminResult GetCorporatePassSelectSMUFacAdmin(string NTLogin)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_CorpPassSelectSMUFacultyAdmin(NTLogin).SingleOrDefault();
            }
        }

        public static DateTime? GetHolidayCorpPassLoanPeriod(DateTime Dt, int direction)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                DateTime? returnDt = Dt;
                db.CSP_HolidayCorpPassLoanPeriod(Dt, direction, ref returnDt);
                return returnDt;
            }
        }

        public static Boolean? GetHolidayExists(DateTime Dt)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                Boolean? returnVal = false;
                db.CSP_HolidayExists(Dt, ref returnVal);
                return returnVal;
            }
        }

        public static Boolean? GetCorporatePassBlockoutExists(DateTime loanDt, DateTime returnDt, int corpPassID)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                Boolean? returnVal = false;
                db.CSP_CorpPassBlockoutExists(loanDt, returnDt, corpPassID, ref returnVal);
                return returnVal;
            }
        }

        public static List<CSP_CorpPassReqSelectByReqADAcctResult> GetCorpPassReqSelectByReqADAcctPassIDStfName(string reqADAcct, Int32 corpPassID, string reqNm)
        {
            using (CorporatePassesDataContext db = new CorporatePassesDataContext())
            {
                db.Connection.ConnectionString = ReadElmoFile();
                return db.CSP_CorpPassReqSelectByReqADAcctPassIDStfName(reqADAcct, corpPassID, reqNm).ToList();
            }
        }

        public static bool IsMonthHasPasses(DateTime month)
        {
            List<CSP_CorpPassSelectAllResult> allPasses = BusinessRules.CorporatePasses.GetCorporatePassesSelectAll();
            bool isOpen = false;
            foreach (var pass in allPasses)
            {
                if (IsMonthHasPasses(month, pass))
                {
                    isOpen = true;
                    break;
                }
            }
            return isOpen;
        }

        public static bool IsMonthHasPasses(DateTime month, CSP_CorpPassSelectAllResult pass)
        {
            bool isOpen = false;
            DateTime monthStartCalc = new DateTime(month.Year, month.Month, 1);
            DateTime monthStart = month.Date;
            DateTime monthEnd = new DateTime(month.Year, month.Month, (monthStartCalc.AddMonths(1)).AddDays(-1).Day);
            if ((monthStart <= pass.ValidTo.Date) && (pass.ValidFrom.Date <= monthEnd))
            {
                isOpen = true;
            }
            //Abbas Temp to be removed on Mar 2nd 2022
            if (pass.CorpPassNm == "Singapore Zoo & River Wonders") 
            {
                if (monthStart <= pass.ValidTo.Date)
                {
                    isOpen = true;
                }
            }

            //Abbas Temp to be removed on 1Dec2023
            if (pass.CorpPassNm == "Singapore Flyer" && pass.TotalAvail == 6)
            {
                if (monthStart <= pass.ValidTo.Date)
                {
                    isOpen = true;
                }
            }
            //if ((monthStart <= pass.ValidTo.Date))
            //{
            //    isOpen = true;
            //}

            //if (pass.CorpPassNm != "Night Safari" && pass.CorpPassNm != "Jurong Bird Park") //Abbas temp unti December. TO DO remove in december
            //{
            //    if ((monthStart <= pass.ValidTo.Date) && (pass.ValidFrom.Date <= monthEnd))
            //    {
            //        isOpen = true;
            //    }
            //}
            //else if (pass.CorpPassNm == "Night Safari") //Abbas temp unti December. TO DO remove in december
            //{
            //    if (monthStart <= pass.ValidTo.Date && pass.ValidFrom.Month.ToString() == "12")
            //    {
            //        isOpen = true;
            //    }
            //}
            //if (pass.CorpPassNm != "Gardens by the Bay") //Abbas temp unti December. TO DO remove in december
            //{
            //    if ((monthStart <= pass.ValidTo.Date) && (pass.ValidFrom.Date <= monthEnd))
            //    {
            //        isOpen = true;
            //    }
            //}
            //else if (pass.CorpPassNm == "Gardens by the Bay") //Abbas temp unti December. TO DO remove in december
            //{
            //    if (monthStart <= pass.ValidTo.Date && pass.ValidFrom.Month.ToString() == "1")
            //    {
            //        isOpen = true;
            //    }
            //    else if ((monthStart <= pass.ValidTo.Date) && (pass.ValidFrom.Date <= monthEnd))
            //    {
            //        isOpen = true;
            //    }
            //}
            //if (pass.CorpPassNm == "Singapore Discovery Centre" && pass.IsEpass == "Y") //Abbas temp unti December. TO DO remove in december
            //{
            //    if (monthStart <= pass.ValidTo.Date && pass.ValidFrom.Month.ToString() == "9")
            //    {
            //        isOpen = true;
            //    }
            // }

            return isOpen;
        }

        public static bool IsMonthHasPasses(DateTime month, CSP_CorpPassSelectByIDResult pass)
        {
            bool isOpen = false;
            DateTime monthStartCalc = new DateTime(month.Year, month.Month, 1);
            DateTime monthStart = month.Date;
            DateTime monthEnd = new DateTime(month.Year, month.Month, (monthStartCalc.AddMonths(1)).AddDays(-1).Day);
            if ((monthStart <= pass.ValidTo.Date) && (pass.ValidFrom.Date <= monthEnd))
            {                
                isOpen = true;
            }
            //else if (pass.CorpPassNm == "Singapore Discovery Centre" && pass.IsEpass == "Y") //Abbas temp unti December. TO DO remove in december
            //{
            //    if (monthStart <= pass.ValidTo.Date && pass.ValidFrom.Month.ToString() == "9")
            //    {
            //        isOpen = true;
            //    }
            //}
            //else if (pass.CorpPassNm == "Singapore Discovery Centre" && month.Month.ToString() == "9" && pass.IsEpass == "Y") //Abbas temp unti December. TO DO remove in december
            //    isOpen = true;

            return isOpen;
        }

        public static List<CSP_CorpPassSelectAllResult> GetPassesForMonth(DateTime month)
        {
            List<CSP_CorpPassSelectAllResult> allPasses = BusinessRules.CorporatePasses.GetCorporatePassesSelectAll();
            List<CSP_CorpPassSelectAllResult> monthPasses = new List<CSP_CorpPassSelectAllResult>();
            foreach (var pass in allPasses)
            {
                if (IsMonthHasPasses(month, pass))
                {
                    monthPasses.Add(pass);
                }
            }
            return monthPasses;
        }

    }
}