using Opc.Ua;
using Opc.UaFx.Client;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OPCReadWrite
{
    public partial class Form1 : Form
    {
        static System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        static string defaultServerID = "opc.tcp://Andy:49580";
        string currentServerID = "opc.tcp://Andy:49580";
        static string defaultNodeID = "ns=2;s=Process Data.temperature";
        string currentNodeID = "ns=2;s=Process Data.temperature";


        OpcClient client;
        bool clientConnected = false;
        public Form1()
        {
            InitializeComponent();
            OpcConnect(defaultServerID);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxServerID.Text = defaultServerID;
            textBoxNodeID.Text = defaultNodeID;

            int timerIntervalMs = 1000;
            timer.Tick += new EventHandler(timer_Tick);
            timer.Interval = timerIntervalMs;
            timer.Start();
        }
        private void timer_Tick(Object self, EventArgs args)
        {
            textBoxReadValue.Text = readFromOPC().ToString("#.##");
        }

        private void OpcCreateClient(string serverID)
        {
            timer.Stop(); // pause timer while attempting connection
            clientConnected = false;
            try
            { 
                client = new OpcClient(serverID);
                Task.Run(() => OpcClientConnect(client));
            }
            catch (UriFormatException)
            {
                clientConnected = false;
                colorBoxConnected.BackColor = Color.IndianRed;
            }
            finally
            {
                timer.Start();
            }
           
        }
        private void OpcConnect(string serverID)
        {
            currentServerID = serverID;
            OpcDisconnect();
            OpcCreateClient(currentServerID);
            client.Disconnected += registerDisconnect;

        }

        private void OpcClientConnect(OpcClient client)
        {
            try
            {
                client.Connect();
                clientConnected = true;
                colorBoxConnected.BackColor = Color.OliveDrab;
            }
            catch (Opc.UaFx.OpcException)
            {
                clientConnected = false;
                colorBoxConnected.BackColor = Color.IndianRed;
            }

        }
        private void OpcDisconnect()
        {
            if (client != null)
            {
                client.Disconnect();
            }
        }
        private void registerDisconnect(object sender, EventArgs e)
        {
            clientConnected = false;
            colorBoxConnected.BackColor = Color.IndianRed;
        }
        private void buttonSetServer_Click(object sender, EventArgs e)
        {
            OpcCreateClient(textBoxServerID.Text);
            currentNodeID = textBoxNodeID.Text;
        }



        private void writeToOPC(double value)
        {
            if (clientConnected)
            {
                client.WriteNode(currentNodeID, value); ;
            }
            return;
        }

        private double readFromOPC()
        {
            double value = double.NaN;
            if (clientConnected)
            {
                try
                {
                    value = Convert.ToDouble(client.ReadNode(currentNodeID).Value);
                }
                catch (Opc.UaFx.OpcException)
                {
                    clientConnected = false; ;
                    colorBoxConnected.BackColor = Color.IndianRed;
                }

            }
            return value;
        }
        private void buttonWrite_Click(object sender, EventArgs e)
        {
  
            if (client == null) { MessageBox.Show("buttonwrite_click"); }

            try
            {
                writeToOPC(Convert.ToDouble(textBoxWriteValue.Text));
            }
            catch (FormatException){}
        }
   
        private void buttonRestoreDefaults_Click(object sender, EventArgs e)
        {
            currentNodeID = defaultNodeID;
            currentServerID = defaultServerID;
            textBoxNodeID.Text = currentNodeID;
            textBoxServerID.Text = currentServerID;
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer.Stop();
            OpcDisconnect();
        }

    }
}
