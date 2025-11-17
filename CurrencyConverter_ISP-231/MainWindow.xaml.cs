using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Xaml;


namespace CurrencyConverter_ISP_231;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ClearControls();
        BindCurrency();
    }
    private void BindCurrency() {
        DataTable dtCurrency = new DataTable();
        dtCurrency.Columns.Add("Text");
        dtCurrency.Columns.Add("Value");
        dtCurrency.Rows.Add("--SELECT--", 0);
        dtCurrency.Rows.Add("RUB", 1.2);
        dtCurrency.Rows.Add("INR", 1);
        dtCurrency.Rows.Add("USD", 75);
        dtCurrency.Rows.Add("EUR", 85);
        dtCurrency.Rows.Add("SAR", 20);
        dtCurrency.Rows.Add("POUND", 5);
        dtCurrency.Rows.Add("DEM", 43);

        cmbfromCurrency.ItemsSource = dtCurrency.DefaultView;
        cmbfromCurrency.DisplayMemberPath = "Text";
        cmbfromCurrency.SelectedIndex = 0;

        cmbToCurrency.ItemsSource = dtCurrency.DefaultView;
        cmbToCurrency.DisplayMemberPath = "Text";
        cmbToCurrency.SelectedIndex = 0;
        cmbToCurrency.SelectedValuePath = "Value";

    }
    private void Convert_Click(object sender, RoutedEventArgs e) {
        if (string.IsNullOrEmpty(txtCurrency.Text)) {
            MessageBox.Show("Please enter amount","Information", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (cmbfromCurrency.SelectedIndex <= 0 || cmbToCurrency.SelectedIndex <= 0) {
            MessageBox.Show("Please select currencies", "Infotmation", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!decimal.TryParse(txtCurrency.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) && !decimal.TryParse(txtCurrency.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount)) {
            MessageBox.Show("Неверный формат чиса", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }     
        decimal fromValue = decimal.Parse(cmbfromCurrency.SelectedValue.ToString());
        decimal toValue = decimal.Parse(cmbToCurrency.SelectedValue.ToString());
        decimal result = (amount * fromValue) / toValue;

        lblCurrency.Content = $"{cmbToCurrency.Text} {result:N3}";
    }

    private void Clear_Click(object sender, RoutedEventArgs e) {
        ClearControls();
    }
    private void ClearControls() {
        txtCurrency.Text = string.Empty;
        if (cmbfromCurrency.Items.Count > 0)
            cmbfromCurrency.SelectedIndex = 0;
        if (cmbToCurrency.Items.Count > 0)
            cmbToCurrency.SelectedIndex = 0;
        lblCurrency.Content = "";
        txtCurrency.Focus();
    }
    private void NumberValidationTextBox(object sender, TextCompositionEventArgs e) {
        var tb = txtCurrency;
        if ( !Regex.IsMatch(e.Text, @"^[0-9.,]+$")){
            e.Handled = true;
            return; }
        if ((e.Text == "." && tb.Text.Contains(".")) ||
            (e.Text == ",") && tb.Text.Contains(",") ||
            (tb.Text.Contains(".") && e.Text == ",") ||
            (tb.Text.Contains(",") && e.Text == ".")){
            e.Handled = true;
        }
    }
}