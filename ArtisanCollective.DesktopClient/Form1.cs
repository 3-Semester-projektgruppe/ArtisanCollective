using ArtisanCollective.DesktopClient.BusinessLogic;
using ArtisanCollective.DesktopClient.Model;

namespace ArtisanCollective.DesktopClient
{
    public partial class Form1 : Form
    {
        private readonly OrderLineLogic _orderLineLogic;
        public Form1()
        {
            InitializeComponent();
            _orderLineLogic = new OrderLineLogic();
        }

        private async void getAllOrdersbutton_Click(object sender, EventArgs e)
        {
            string processText;
            IEnumerable<OrderLine>? fetchOrderLines = await _orderLineLogic.GetAllOrderLinesAsync();
            if (fetchOrderLines != null)
            {
                if (fetchOrderLines.Any())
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
            getAllOrdersListBox.DataSource = fetchOrderLines;
        }
    }
}
