using ArtisanCollective.DesktopClient.BusinessLogic;
using ArtisanCollective.DesktopClient.Model;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DesktopClient
{
    public partial class Form1 : Form
    {
        private readonly OrderLogic _orderLogic;
        public Form1(IConfiguration inConfiguration)
        {
            _orderLogic = new OrderLogic(inConfiguration);
            InitializeComponent();
        }

        private async void getAllOrdersbutton_Click(object sender, EventArgs e)
        {
            string processText;
            IEnumerable<Order>? fetchOrders = await _orderLogic.GetAllOrdersAsync();
            if (fetchOrders != null)
            {
                if (fetchOrders.Any())
                {
                    processText = "Ok";
                }
                else
                {
                    processText = "Ingen ordrer fundet";
                }
            }
            else
            {
                processText = "Der skete en fejl";
            }
            processLabel.Text = processText;
            getAllOrdersListBox.DataSource = fetchOrders;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
