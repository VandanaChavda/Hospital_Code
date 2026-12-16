using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;

namespace Hospital2009
{
    /// <summary>
    /// Interaction logic for Entry.xaml
    /// </summary>
    public partial class Entry : Page
    {
        bool isAddmode = true;
        int oldId;
        int oldyear;
        Patient currentPatient;

        IList<Patient> patients;
        IList<Service> services;
        HospitalApp h = new HospitalApp();

        ResourceDictionary _lunaTheme;

        public Entry()
        {
            InitializeComponent();
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                fromDate.SelectedDate = DateTime.Today;
                toDate.SelectedDate = DateTime.Today;
                services = h.getServices();
                serviceType.ItemsSource = services;
                //isFromDate.IsChecked = true;
                //isToDate.IsChecked = true;

                getPatients();
                reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void getNewReceiptNo()
        {
            try
            {
                if (currentPatient != null)
                {
                    currentPatient.reciptNo = h.getNextRno(DateTime.Parse(serviceDate.Text == "" ? DateTime.Today.ToString() : serviceDate.Text), chkInDoor.IsChecked == true ? 'i' : 'o');
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void reset()
        {
            try
            {
                oldId = 0;
                oldyear = 0;
                isAddmode = true;
                chkInDoor.IsEnabled = true;
                chkOutDoor.IsEnabled = true;

                DateTime currentAdmitDate = DateTime.Today;
                DateTime currentServiceDate = DateTime.Today;

                if (currentPatient != null)
                {
                    currentAdmitDate = currentPatient.admitDate;
                    currentServiceDate = currentPatient.serviceDate;
                }

                currentPatient = new Patient();
                currentPatient.serviceDate = DateTime.Today;

                if (currentAdmitDate.ToString() == "01/Jan/0001 00:00:00")
                {
                    currentPatient.admitDate = DateTime.Today;
                }
                else
                {
                    currentPatient.admitDate = currentAdmitDate;
                }

                if (currentServiceDate.ToString() == "01/Jan/0001 00:00:00")
                {
                    currentPatient.serviceDate = DateTime.Today;
                }
                else
                {
                    currentPatient.serviceDate = currentServiceDate;
                }

                currentPatient.sertviceTypeId = 2;
                getNewReceiptNo();
                this.DataContext = currentPatient;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void getPatients()
        {
            try
            {
                string paymentType = "ALL";
                if (!optFilterAll.IsChecked == true)
                {
                    paymentType = optFilterOnline.IsChecked == true ? "Online" : "Cash";
                }
                patients = h.getPatients(nameF.Text, isFromDate.IsChecked.Value, fromDate.SelectedDate.Value, isToDate.IsChecked.Value, toDate.SelectedDate.Value, int.Parse(recieptNoF.Text == "" ? "0" : recieptNoF.Text), -1, srch_Indoor.IsChecked == true ? 'i' : 'o', paymentType);

                patientGv.ItemsSource = patients;
                reset();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void savePatitent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (isAddmode)
                {
                    addPatient();
                    MessageBox.Show("Record Save Successfully");
                }
                else
                {
                    updatePatient();
                    MessageBox.Show("Record Updated Successfully");
                }

                serviceDate.Focus();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                getPatients();
            }
        }

        private void updatePatient()
        {
            try
            {
                currentPatient.sex = optMale.IsChecked == true ? true : false;
                currentPatient.paymentType = optOnline.IsChecked == true ? "Online" : "Cash";
                //h.updatePatient(currentPatient, oldId);
                h.UpdatePatientV2(currentPatient);

                if (currentPatient.isApproved == true)
                {
                    PrintReceipt(currentPatient.reciptNo, currentPatient.serviceDate, currentPatient.VisitType);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                getPatients();
            }
        }


        private void addPatient()
        {
            try
            {
                currentPatient.VisitType = chkInDoor.IsChecked == true ? 'i' : 'o';
                currentPatient.sex = optMale.IsChecked == true ? true : false;
                currentPatient.paymentType = optOnline.IsChecked == true ? "Online" : "Cash";
                h.addPatient(currentPatient);

                if (currentPatient.isApproved == true)
                {
                    PrintReceipt(currentPatient.reciptNo, currentPatient.serviceDate, currentPatient.VisitType);
                }

                getPatients();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void patientGv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (!isAddmode)
                {
                    currentPatient = (Patient)patientGv.SelectedItem;
                    this.DataContext = currentPatient;
                    if (currentPatient != null)
                    {
                        if (currentPatient.VisitType == 'o')
                        {
                            chkOutDoor.IsChecked = true;
                        }
                        else
                        {
                            chkInDoor.IsChecked = true;
                        }

                        if (currentPatient.sex == true)
                        {
                            optMale.IsChecked = true;
                        }
                        else
                        {
                            optfemale.IsChecked = true;
                        }

                        if (currentPatient?.paymentType?.ToUpper() == "CASH")
                        {
                            optCash.IsChecked = true;
                        }
                        else
                        {
                            optOnline.IsChecked = true;
                        }

                        chkInDoor.IsEnabled = false;
                        chkOutDoor.IsEnabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void patientGv_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.isAddmode = false;
                currentPatient = (Patient)patientGv.SelectedItem;
                this.DataContext = currentPatient;

                oldId = currentPatient.reciptNo;
                oldyear = currentPatient.financialYear;

                if (currentPatient.VisitType == 'o')
                {
                    chkOutDoor.IsChecked = true;
                }
                else
                {
                    chkInDoor.IsChecked = true;
                }

                if (currentPatient.sex == true)
                {
                    optMale.IsChecked = true;
                }
                else
                {
                    optfemale.IsChecked = true;
                }

                if (currentPatient?.paymentType?.ToUpper() == "CASH")
                {
                    optCash.IsChecked = true;
                }
                else
                {
                    optOnline.IsChecked = true;
                }

                chkInDoor.IsEnabled = false;
                chkOutDoor.IsEnabled = false;

                /*YATIN START DATE:03/27/2017*/
                lbl_modeText.Content = "Update Mode.";
                /*YATIN END DATE:03/27/2017*/

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void addNew_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.isAddmode = true;
                DateTime currentAdmitDate = currentPatient.admitDate;
                DateTime currentServiceDate = currentPatient.serviceDate;

                this.currentPatient = new Patient();
                currentPatient.serviceDate = DateTime.Today;
                currentPatient.admitDate = DateTime.Today;
                this.DataContext = currentPatient;

                if (currentAdmitDate.ToString() == "01/Jan/0001 00:00:00")
                {
                    currentPatient.admitDate = DateTime.Today;
                }
                else
                {
                    currentPatient.admitDate = currentAdmitDate;
                }

                if (currentServiceDate.ToString() == "01/Jan/0001 00:00:00")
                {
                    currentPatient.serviceDate = DateTime.Today;
                }
                else
                {
                    currentPatient.serviceDate = currentServiceDate;
                }
                /*YATIN START DATE:03/27/2017*/
                lbl_modeText.Content = "Add Mode.";
                /*YATIN END DATE:03/27/2017*/
                currentPatient.sertviceTypeId = 2;

                getNewReceiptNo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void find_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                getPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                h.deletePatient(currentPatient);
                getPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrintReceipt(int rno, DateTime serc_date, Char visitType)
        {
            try
            {
                Window1 w = new Window1();
                IList<PatientsAll> patients = h.getReceiptNo(rno, serc_date, visitType);
                w.showReciept(patients);
                w.ShowDialog();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void printReciept_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintReceipt(Int32.Parse(recieptNo.Text), DateTime.Parse(serviceDate.Text), chkInDoor.IsChecked == true ? 'i' : 'o');
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void showRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Window1 w = new Window1();
                string paymentType = "ALL";
                if (!optFilterAll.IsChecked==true)           
                {
                    paymentType = optFilterOnline.IsChecked == true ? "Online" : "Cash";
                }
                IList<PatientsAll> patients = h.getAllPatients(nameF.Text, isFromDate.IsChecked.Value, fromDate.SelectedDate.Value, isToDate.IsChecked.Value, toDate.SelectedDate.Value, int.Parse(recieptNoF.Text == "" ? "0" : recieptNoF.Text), -1, srch_Indoor.IsChecked == true ? 'i' : 'o', paymentType);
                w.showRegister(patients);
                w.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Window.GetWindow(this).WindowState = WindowState.Maximized;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void showSummary_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Window1 w = new Window1();
                IList<PatientsAll> patients = h.getAllPatients(nameF.Text, isFromDate.IsChecked.Value, fromDate.SelectedDate.Value, isToDate.IsChecked.Value, toDate.SelectedDate.Value, int.Parse(recieptNoF.Text == "" ? "0" : recieptNoF.Text), -1);
                w.showSummary(patients);
                w.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Grid_Initialized(object sender, EventArgs e)
        {
            try
            {
                _lunaTheme = new Resources_Luna();

                Application.Current.Resources = _lunaTheme;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void chkInDoor_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.isAddmode == true)
                    getNewReceiptNo();

                if (srch_Indoor != null)
                    srch_Indoor.IsChecked = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void chkOutDoor_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.isAddmode == true)
                    getNewReceiptNo();

                if (srchOutDoor != null)
                    srchOutDoor.IsChecked = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void serviceDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (this.isAddmode == true)
                {
                    getNewReceiptNo();

                    if (chkOutDoor.IsChecked == true)
                    {
                        admitdate.Text = serviceDate.Text;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void srch_Indoor_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentPatient != null)
                    getPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void srchOutDoor_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentPatient != null)
                    getPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void serviceType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (this.isAddmode == true && currentPatient != null)
                {
                    if (currentPatient.sertviceTypeId == 2)
                    {
                        currentPatient.feesCharged = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["followUpFees"].ToString());
                    }
                    else if (currentPatient.sertviceTypeId == 1)
                    {
                        currentPatient.feesCharged = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["consultationFees"].ToString());
                    }
                    else
                    {
                        currentPatient.feesCharged = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void showmonthlySummary_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Window1 w = new Window1();

                DateTime fromDt = fromDate.SelectedDate.Value;
                DateTime toDt = toDate.SelectedDate.Value;

                IList<MonthlySummaryDTO> report =
                    h.getMonthlySummary(fromDt, toDt);

                w.showMonthlyReport(report);

                w.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error Message",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
