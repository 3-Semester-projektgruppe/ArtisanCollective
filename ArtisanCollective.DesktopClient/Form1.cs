using ArtisanCollective.DesktopClient.BusinessLogic;
using ArtisanCollective.DesktopClient.Model;

namespace ArtisanCollective.DesktopClient
{
    public partial class Form1 : Form
    {
        private readonly OrderLineLogic _orderLogic;
        public Form1()
        {
            InitializeComponent();
            _orderLogic = new OrderLogic();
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
    }
}
