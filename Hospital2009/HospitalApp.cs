using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Linq;
using System.Transactions;

namespace Hospital2009
{
    class HospitalApp
    {
        public Int32 getNextRno(DateTime serviceDate, char visitType)
        {
            try
            {
                Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());

                //var rs = from r in dc.Patients
                //         where (r.VisitType == visitType) && (r.financialYear == getFinancialYear(serviceDate) && (r.serviceDate <= serviceDate))
                //         group r by '0' into gr
                //         select gr.Max(g1 => g1.reciptNo);

                //int i = 0;
                //if (rs.Count() > 0)
                //{
                //    i = rs.First();
                //}

                int maxReciptNo = dc.Patients.Max(pa => pa.reciptNo);

                maxReciptNo = maxReciptNo + 1;

                return maxReciptNo;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private Int32 getNextRno(Hospital09DataContext dc, DateTime serviceDate, char visitType)
        {
            try
            {
                //var rs = from r in dc.Patients
                //         where (r.VisitType == visitType) && (r.financialYear == getFinancialYear(serviceDate) && (r.serviceDate <= serviceDate))
                //         group r by '0' into gr
                //         select gr.Max(g1 => g1.reciptNo);

                //int i = 0;
                //if (rs.Count() > 0)
                //{
                //    i = rs.First();
                //}

                //return i + 1;

                int maxReciptNo = dc.Patients.Max(pa => pa.reciptNo);

                maxReciptNo = maxReciptNo + 1;

                return maxReciptNo;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private int getFinancialYear(DateTime serviceDate)
        {
            int financial_year = serviceDate.Year;

            if (serviceDate.Month <= 3)
            {
                financial_year -= 1;
            }
            return financial_year;
        }


        public IList<Service> getServices()
        {
            try
            {
                Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());

                var ps = from p in dc.Services select p;

                return ps.ToList<Service>();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public IList<PatientsAll> getAllPatients(string _name, bool _isFromDt, DateTime _fromDate, bool _isToDt, DateTime _toDate, int _recieptNo, int _serviceId)
        {
            try
            {
                Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());
                DataLoadOptions option = new DataLoadOptions();
                option.LoadWith<Patient>(t => t.Service);
                var ps = from p in dc.Patients
                         where p.patientName.Contains(_name) &&
                        (_isFromDt || p.serviceDate >= _fromDate) &&
                        (_isToDt || p.serviceDate <= _toDate) &&
                        (_recieptNo < 1 || p.reciptNo == _recieptNo) &&
                        (_serviceId < 1 || p.sertviceTypeId == _serviceId)
                         orderby p.reciptNo ascending

                         select new PatientsAll
                         {
                             reciptNo = p.reciptNo,
                             patientName = p.patientName,
                             feesCharged = p.feesCharged,
                             serviceDate = p.serviceDate,
                             isApproved = p.isApproved,
                             remarks = p.remarks,
                             serviceTypeId = p.Service.serviceTypeId,
                             serviceDesc = p.Service.serviceDesc,
                             isIndoor = p.Service.isIndoor,
                             VisitType = p.VisitType,
                             admitDate = p.admitDate,
                             financialYear = p.financialYear,
                             paymentType = p.paymentType
                         };

                return ps.ToList<PatientsAll>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<PatientsAll> getAllPatients(string _name, bool _isFromDt, DateTime _fromDate, bool _isToDt, DateTime _toDate, int _recieptNo, int _serviceId, Char _VisitType, string _paymentType)
        {
            try
            {
                Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());
                DataLoadOptions option = new DataLoadOptions();
                option.LoadWith<Patient>(t => t.Service);
                var ps = from p in dc.Patients
                         where p.patientName.Contains(_name) &&
                        (!_isFromDt || p.serviceDate >= _fromDate) &&
                        (!_isToDt || p.serviceDate <= _toDate) &&
                        (_recieptNo < 1 || p.reciptNo == _recieptNo) &&
                        (_serviceId < 1 || p.sertviceTypeId == _serviceId) &&
                        (_paymentType == "ALL" || p.paymentType == _paymentType) &&
                        (p.VisitType == _VisitType)
                         orderby p.reciptNo ascending

                         select new PatientsAll
                         {
                             reciptNo = p.reciptNo,
                             /*YATIN START DATE:03/27/2017*/
                             patientName = p.patientName,
                             address = p.address,
                             /*YATIN END DATE:03/27/2017*/
                             feesCharged = p.feesCharged,
                             serviceDate = p.serviceDate,
                             isApproved = p.isApproved,
                             remarks = p.remarks,
                             serviceTypeId = p.Service.serviceTypeId,
                             serviceDesc = p.Service.serviceDesc,
                             isIndoor = p.Service.isIndoor,
                             VisitType = p.VisitType,
                             admitDate = p.admitDate,
                             financialYear = p.financialYear,
                             paymentType = p.paymentType
                         };

                return ps.ToList<PatientsAll>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<PatientsAll> getReceiptNo(int recieptNo, DateTime ServiceDate, Char VisitorType)
        {
            try
            {
                Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());
                DataLoadOptions option = new DataLoadOptions();
                option.LoadWith<Patient>(t => t.Service);
                var ps = from p in dc.Patients
                         where (p.reciptNo == recieptNo) && (p.financialYear == getFinancialYear(ServiceDate) && (p.VisitType == VisitorType))
                         orderby p.reciptNo ascending

                         select new PatientsAll
                         {
                             reciptNo = p.reciptNo,
                             patientName = p.patientName,
                             feesCharged = p.feesCharged,
                             serviceDate = p.serviceDate,
                             isApproved = p.isApproved,
                             remarks = p.remarks,
                             serviceTypeId = p.Service.serviceTypeId,
                             serviceDesc = p.Service.serviceDesc,
                             isIndoor = p.Service.isIndoor,
                             financialYear = p.financialYear,
                             VisitType = p.VisitType,
                             admitDate = p.admitDate,
                             /*YATIN START DATE:03/27/2017*/
                             address = p.address
                             /*YATIN END DATE:03/27/2017*/
                         };

                return ps.ToList<PatientsAll>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<Patient> getPatients(string _name, bool _isFromDt, DateTime _fromDate, bool _isToDt, DateTime _toDate, int _recieptNo, int _serviceId, Char VisitorType, string _paymentType)
        {
            try
            {
                Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());

                DataLoadOptions option = new DataLoadOptions();

                option.LoadWith<Patient>(t => t.Service);

                var ps = (from p in dc.Patients
                          where p.patientName.Contains(_name) &&
                          (!_isFromDt || p.serviceDate >= _fromDate) &&
                          (!_isToDt || p.serviceDate <= _toDate) &&
                          (_recieptNo < 1 || p.reciptNo == _recieptNo) &&
                          (_serviceId < 1 || p.sertviceTypeId == _serviceId) &&
                          (_paymentType == "ALL" || p.paymentType == _paymentType) &&
                          (p.VisitType == VisitorType)
                          orderby p.reciptNo descending
                          select p).Take(1000);

                //var ps = from p in dc.Patients
                //          where p.patientName.Contains(_name) &&
                //          (!_isFromDt || p.serviceDate >= _fromDate) &&
                //          (!_isToDt || p.serviceDate <= _toDate) &&
                //          (_recieptNo < 1 || p.reciptNo == _recieptNo) &&
                //          (_serviceId < 1 || p.sertviceTypeId == _serviceId) &&
                //          (p.VisitType == VisitorType)
                //          orderby p.reciptNo descending
                //          select p;

                return ps.ToList<Patient>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<Patient> getPatients(string _name, bool _isFromDt, DateTime _fromDate, bool _isToDt, DateTime _toDate, int _recieptNo, int _serviceId)
        {
            try
            {
                Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());

                DataLoadOptions option = new DataLoadOptions();

                option.LoadWith<Patient>(t => t.Service);

                var ps = from p in dc.Patients
                         where p.patientName.Contains(_name) &&
                         (_isFromDt || p.serviceDate >= _fromDate) &&
                         (_isToDt || p.serviceDate <= _toDate) &&
                         (_recieptNo < 1 || p.reciptNo == _recieptNo) &&
                         (_serviceId < 1 || p.sertviceTypeId == _serviceId)
                         orderby p.reciptNo descending
                         select p;

                return ps.ToList<Patient>();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void addPatient(Patient p)
        {
            try
            {
                using (TransactionScope ts = new TransactionScope())
                {
                    Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());

                    if (p.serviceDate < p.admitDate)
                    {
                        throw new Exception("Bill Date Must Not Be Less Than Admit Date");
                    }

                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat("update patients set reciptNo = reciptNo + 1 where reciptNo >= {0} and VisitType ='{1}' and financialYear = {2} ", p.reciptNo, p.VisitType, getFinancialYear(p.serviceDate));
                    dc.ExecuteCommand(sb.ToString());

                    Patient p1 = new Patient();

                    p1.reciptNo = p.reciptNo;
                    p1.patientName = p.patientName;
                    p1.isApproved = p.isApproved;
                    p1.feesCharged = p.feesCharged;
                    p1.sertviceTypeId = p.sertviceTypeId;
                    p1.serviceDate = p.serviceDate;
                    p1.remarks = p.remarks;
                    p1.admitDate = p.admitDate;
                    p1.financialYear = getFinancialYear(p.serviceDate);
                    p1.VisitType = p.VisitType;
                    p1.sex = p.sex;
                    p1.contactNo = p.contactNo;
                    p1.age = p.age;
                    /*YATIN START DATE:03/27/2017*/
                    p1.address = p.address;
                    p1.paymentType = p.paymentType;
                    /*YATIN END DATE:03/27/2017*/

                    dc.Patients.InsertOnSubmit(p1);
                    dc.SubmitChanges();

                    ts.Complete();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void deletePatient(Patient p)
        {
            try
            {

                using (TransactionScope ts = new TransactionScope())
                {

                    Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());

                    //var ps = from pt in dc.Patients
                    //         where (pt.reciptNo == p.reciptNo) && (pt.financialYear == p.financialYear) && (pt.VisitType == p.VisitType)
                    //         select pt;

                    //Patient p1 = ps.First<Patient>();

                    //p1.reciptNo = p.reciptNo;
                    //p1.patientName = p.patientName;
                    //p1.isApproved = p.isApproved;
                    //p1.feesCharged = p.feesCharged;
                    //p1.sertviceTypeId = p.sertviceTypeId;
                    //p1.serviceDate = p.serviceDate;
                    //p1.remarks = p.remarks;

                    //dc.Patients.DeleteOnSubmit(p1);
                    //dc.SubmitChanges();

                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat("delete from patients where reciptNo = {0} and VisitType ='{1}' and financialYear = {2} ", p.reciptNo, p.VisitType, getFinancialYear(p.serviceDate));
                    sb.Append("\n");
                    sb.AppendFormat("update patients set reciptNo = reciptNo - 1 where reciptNo > {0} and VisitType ='{1}' and financialYear = {2} ", p.reciptNo, p.VisitType, getFinancialYear(p.serviceDate));

                    dc.ExecuteCommand(sb.ToString());

                    ts.Complete();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void deletePatient(Hospital09DataContext dc, Patient p)
        {
            try
            {
                dc.Patients.DeleteOnSubmit(p);
                dc.SubmitChanges();

                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("update patients set reciptNo = reciptNo - 1 where reciptNo > {0} and VisitType ='{1}' and financialYear = {2} ", p.reciptNo, p.VisitType, getFinancialYear(p.serviceDate));

                dc.ExecuteCommand(sb.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void addPatient(Hospital09DataContext dc, Patient p)
        {
            try
            {

                if (p.serviceDate < p.admitDate)
                {
                    throw new Exception("Bill Date Must Not Be Less Than Admit Date");
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("update patients set reciptNo = reciptNo + 1 where reciptNo >= {0} and VisitType ='{1}' and financialYear = {2} ", p.reciptNo, p.VisitType, getFinancialYear(p.serviceDate));
                dc.ExecuteCommand(sb.ToString());

                Patient p1 = new Patient();

                p1.reciptNo = p.reciptNo;
                p1.patientName = p.patientName;
                p1.isApproved = p.isApproved;
                p1.feesCharged = p.feesCharged;
                p1.sertviceTypeId = p.sertviceTypeId;
                p1.serviceDate = p.serviceDate;
                p1.remarks = p.remarks;
                p1.admitDate = p.admitDate;
                p1.financialYear = getFinancialYear(p.serviceDate);
                p1.VisitType = p.VisitType;
                p1.sex = p.sex;
                p1.contactNo = p.contactNo;
                p1.age = p.age;
                /*YATIN START DATE:03/27/2017*/
                p1.address = p.address;
                p1.paymentType = p.paymentType;
                /*YATIN END DATE:03/27/2017*/

                dc.Patients.InsertOnSubmit(p1);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void updatePatient(Patient p, int oldsrno)
        {
            try
            {
                using (TransactionScope ts = new TransactionScope())
                {
                    Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());

                    if (p.serviceDate < p.admitDate)
                    {
                        throw new Exception("Bill Date Must Not Be Less Than Admit Date");
                    }

                    var ps = from pt in dc.Patients
                             where (pt.reciptNo == oldsrno) && (pt.financialYear == p.financialYear) && (pt.VisitType == p.VisitType)
                             select pt;

                    Patient p1 = ps.First<Patient>();


                    deletePatient(dc, p1);
                    dc.SubmitChanges();

                    p.reciptNo = getNextRno(dc, p.serviceDate, p.VisitType);

                    addPatient(dc, p);
                    dc.SubmitChanges();

                    ts.Complete();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*YATIN START DATE:06/20/2017*/
        public void UpdatePatientV2(Patient p)
        {
            try
            {
                if (p.serviceDate < p.admitDate)
                {
                    throw new Exception("Bill Date Must Not Be Less Than Admit Date");
                }

                using (TransactionScope ts = new TransactionScope())
                {
                    Hospital09DataContext dc = new Hospital09DataContext(Utils.BuildConnectionString());

                    Patient p1 = dc.Patients.Where(pat => pat.reciptNo == p.reciptNo && pat.VisitType == p.VisitType && pat.financialYear == p.financialYear).FirstOrDefault();

                    p1.reciptNo = p.reciptNo;
                    p1.patientName = p.patientName;
                    p1.isApproved = p.isApproved;
                    p1.feesCharged = p.feesCharged;
                    p1.sertviceTypeId = p.sertviceTypeId;
                    p1.serviceDate = p.serviceDate;
                    p1.remarks = p.remarks;
                    p1.admitDate = p.admitDate;
                    p1.financialYear = getFinancialYear(p.serviceDate);
                    p1.VisitType = p.VisitType;
                    p1.sex = p.sex;
                    p1.contactNo = p.contactNo;
                    p1.age = p.age;
                    p1.address = p.address;
                    p1.paymentType = p.paymentType;
                    dc.SubmitChanges();

                    ts.Complete();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /*YATIN END DATE:06/20/2017*/

        public IList<MonthlySummaryDTO> getMonthlySummary(
          DateTime _fromDate,
          DateTime _toDate)
        {
            try
            {
                using (Hospital09DataContext dc =
                    new Hospital09DataContext(Utils.BuildConnectionString()))
                {
                    var ps = from p in dc.Patients

                             where p.serviceDate >= _fromDate.Date &&
                                   p.serviceDate < _toDate.Date.AddDays(1)

                             group p by p.serviceDate.Date into g

                             orderby g.Key ascending

                             select new MonthlySummaryDTO
                             {
                                 serviceDate = g.Key,

                                 fromReceiptNo = g.Min(x => x.reciptNo),

                                 toReceiptNo = g.Max(x => x.reciptNo),
 
                                 totalReceipt = g.Count(),

                                 followup = g.Sum(x =>
                                     x.sertviceTypeId == 2
                                     ? x.feesCharged : 0m),

                                 consultation = g.Sum(x =>
                                     x.sertviceTypeId == 1
                                     ? x.feesCharged : 0m),

                                 totalAmount = g.Sum(x => x.feesCharged),

                                 onlineAmount = g.Sum(x =>
                                     x.paymentType == "Online"
                                     ? x.feesCharged : 0m),

                                 cashAmount = g.Sum(x =>
                                     x.paymentType == "Cash"
                                     ? x.feesCharged : 0m)
                             };

                    // Execute SQL query
                    IList<MonthlySummaryDTO> result = ps.ToList();

                    // Round amounts in C#
                    foreach (var item in result)
                    {
                        item.followup = Math.Round(item.followup, 2);
                        item.consultation = Math.Round(item.consultation, 2);
                        item.totalAmount = Math.Round(item.totalAmount, 2);
                        item.onlineAmount = Math.Round(item.onlineAmount, 2);
                        item.cashAmount = Math.Round(item.cashAmount, 2);
                    }

                    return result;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
