using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Reporting.WinForms;

namespace Hospital2009
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        HospitalApp h = new HospitalApp();

        public Window1()
        {
            InitializeComponent();
        }

        public void showSummary(IList<PatientsAll> patients)
        {

            rv1.LocalReport.ReportPath = "Summary.rdlc";
            rv1.LocalReport.DataSources.Add(new ReportDataSource("hospitalDb_PatientsAll", patients));
            // rv1.LocalReport.DataSources.Add(new ReportDataSource("Hospital2009DataSet_Services", patients));
            rv1.Show();

            rv1.RefreshReport();
        }


        public void showRegister(IList<PatientsAll> patients)
        {

            rv1.LocalReport.ReportPath = "registerP.rdlc";
            rv1.LocalReport.DataSources.Add(new ReportDataSource("hospitalDb_PatientsAll", patients));
            // rv1.LocalReport.DataSources.Add(new ReportDataSource("Hospital2009DataSet_Services", patients));
            rv1.Show();

            rv1.RefreshReport();
        }

        public void showReciept(IList<PatientsAll> patients)
        {

            rv1.LocalReport.ReportPath = "Reciept1.rdlc";
            rv1.LocalReport.DataSources.Add(new ReportDataSource("hospitalDb_PatientsAll", patients));
            // rv1.LocalReport.DataSources.Add(new ReportDataSource("Hospital2009DataSet_Services", patients));
            rv1.Show();

            rv1.RefreshReport();
        }

        public void showMonthlyReport(IList<MonthlySummaryDTO> monthlySummaryDTOs)
        {
            rv1.LocalReport.ReportPath = "MonthlyReport.rdlc";
            rv1.LocalReport.DataSources.Add(new ReportDataSource("hospitalDb_PatientsAll", monthlySummaryDTOs));
            // rv1.LocalReport.DataSources.Add(new ReportDataSource("Hospital2009DataSet_Services", patients));
            rv1.Show();

            rv1.RefreshReport();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // IList<Service> services = h.getServices();
        }
    }
}
