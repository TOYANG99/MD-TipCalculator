namespace TipCalculator;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();
        Title = "Tip Calculator";
        
    }
    
    private void Fifthteen_OnClicked(object sender, EventArgs e)
    {
        double dblBillAmount;
        Double.TryParse(txtBillAmount.Text, out dblBillAmount);
        lblTip.Text = "Tip 15% : $" + (dblBillAmount * .15).ToString();
        lblTotal.Text = "Total : $" + (dblBillAmount + (dblBillAmount * .15)).ToString();
    }

    private void Twenty_OnClicked(object sender, EventArgs e)
    {
        double dblBillAmount;
        Double.TryParse(txtBillAmount.Text, out dblBillAmount);
        lblTip.Text = "Tip 20% : $" + (dblBillAmount * .20).ToString();
        lblTotal.Text = "Total : $" + (dblBillAmount + (dblBillAmount * .20)).ToString();    }

    private void TwentyFive_OnClicked(object sender, EventArgs e)
    {
        double dblBillAmount;
        Double.TryParse(txtBillAmount.Text, out dblBillAmount);
        lblTip.Text = "Tip 25% : $" + (dblBillAmount * .25).ToString();
        lblTotal.Text = "Total : $" + (dblBillAmount + (dblBillAmount * .25)).ToString();    }
}