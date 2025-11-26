using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using CorporatePassBooking.Models;
using System.Data;
using System.Configuration;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Collections;
using System.Reflection;

namespace CorporatePassBooking.BusinessRules
{
    public class Staff
    {

        private static string ReadElmoFile()
        {
            //Read from elmo path
            string elmoFile = ConfigurationSettings.AppSettings["elmoFile"];
            return System.IO.File.ReadAllText(elmoFile);
        }

        public ArrayList SuggestStaffByID(string StaffID)
        {
            ArrayList sList = new ArrayList();

            using(StaffDBDataContext db = new StaffDBDataContext(ReadElmoFile()))
            {
                //StaffList = oDC.GetTable<Staff>();
                var staffs = from s in db.V_CorpPass_SMUFacultyAdmins
                             where s.StaffNtlTxt.Contains(StaffID)
                             orderby s.StaffNtlTxt
                             select s;

                foreach( var stf in staffs )
                {
                    sList.Add( stf.StaffNtlTxt.Replace("smustf\\",string.Empty) );
                }
            }

            return sList;

        }
        public V_CorpPass_SMUFacultyAdmin GetStaffByID(string StaffID)
        {
            V_CorpPass_SMUFacultyAdmin oStf = new V_CorpPass_SMUFacultyAdmin();
            //DataSet oDS = new DataSet();
            string dbConn = ReadElmoFile();
            
            using (StaffDBDataContext db = new StaffDBDataContext(dbConn))
            {
                var staffs = from s in db.V_CorpPass_SMUFacultyAdmins
                             where s.StaffNtlTxt.Equals("smustf\\" + StaffID)
                             select s;
                
                foreach (var stf in staffs)
                {
                    //if (stf.StaffNtlTxt == StaffID)
                    {
                        oStf.ActiveNum = stf.ActiveNum;
                        oStf.APPT_C = stf.APPT_C;
                        oStf.DeptId = stf.DeptId;
                        oStf.DeptTxt = stf.DeptTxt;
                        oStf.EmailTxt = stf.EmailTxt;
                        oStf.EmpNum = stf.EmpNum;
                        oStf.StaffNm = stf.StaffNm;
                        oStf.StaffNtlTxt = stf.StaffNtlTxt.Replace("smustf\\", string.Empty );
                        break;
                    }
                }

                //oDS.Tables.Clear();
                //oDS.Tables.Add(LINQToDataTable(staffs));
            }

            //return oDS;
            return oStf;

        }
        public ArrayList SuggestStaffByName(string StaffName)
        {
            ArrayList sList = new ArrayList();
            
            using (StaffDBDataContext db = new StaffDBDataContext(ReadElmoFile()))
            {
                var staffs = from s in db.V_CorpPass_SMUFacultyAdmins
                             where s.StaffNm.Contains(StaffName)
                             orderby s.StaffNm
                             select s;

                foreach (var stf in staffs)
                {
                    sList.Add(stf.StaffNm);
                }
            }

            return sList;
        }

        public V_CorpPass_SMUFacultyAdmin GetStaffByName(string StaffName)
        {
            //DataSet oDS = new DataSet();
            V_CorpPass_SMUFacultyAdmin oStf = new V_CorpPass_SMUFacultyAdmin();

            using (StaffDBDataContext db = new StaffDBDataContext(ReadElmoFile()))
            {
                var staffs = from s in db.V_CorpPass_SMUFacultyAdmins
                             where s.StaffNm.Equals(StaffName)
                             select s;

                //oDS.Tables.Clear();
                //oDS.Tables.Add(LINQToDataTable(staffs));
                foreach (var stf in staffs)
                {
                    if (stf.StaffNm == StaffName)
                    {
                        oStf.ActiveNum = stf.ActiveNum;
                        oStf.APPT_C = stf.APPT_C;
                        oStf.DeptId = stf.DeptId;
                        oStf.DeptTxt = stf.DeptTxt;
                        oStf.EmailTxt = stf.EmailTxt;
                        oStf.EmpNum = stf.EmpNum;
                        oStf.StaffNm = stf.StaffNm;
                        oStf.StaffNtlTxt = stf.StaffNtlTxt.Replace("smustf\\",string.Empty);
                        break;
                    }
                }
            }

            return oStf;
            //return oDS;
        }

    public DataTable LINQToDataTable<T>(IEnumerable<T> varlist)
    {
     DataTable dtReturn = new DataTable();

     // column names 
     PropertyInfo[] oProps = null;

     if (varlist == null) return dtReturn;

     foreach (T rec in varlist)
     {
          // Use reflection to get property names, to create table, Only 1x time.
          if (oProps == null)
          {
               oProps = ((Type)rec.GetType()).GetProperties();
               foreach (PropertyInfo pi in oProps)
               {
                    Type colType = pi.PropertyType;

                    if ((colType.IsGenericType) && (colType.GetGenericTypeDefinition() ==typeof(Nullable<>)))
                     {
                         colType = colType.GetGenericArguments()[0];
                     }

                    dtReturn.Columns.Add(new DataColumn(pi.Name, colType));
               }
          }

          DataRow dr = dtReturn.NewRow();

          foreach (PropertyInfo pi in oProps)
          {
               dr[pi.Name] = pi.GetValue(rec, null) == null ?DBNull.Value :pi.GetValue
               (rec,null);
          }

          dtReturn.Rows.Add(dr);
     }
     return dtReturn;
}
    }
}
