using Newtonsoft.Json;
using StockShared;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace StockClient
{
    public partial class ClientForm : Form
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private const int SERVER_PORT = 8888;
        private Thread _listenThread;

        public ClientForm()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                _client = new TcpClient("127.0.0.1", SERVER_PORT);
                _stream = _client.GetStream();

                _listenThread = new Thread(ListenServer);
                _listenThread.IsBackground = true;
                _listenThread.Start();

                MessageBox.Show("Kết nối Server thành công!");
                btnConnect.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void ListenServer()
        {
            byte[] buffer = new byte[1024 * 500]; // Buffer lớn
            try
            {
                while (_client.Connected)
                {
                    int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    var response = JsonConvert.DeserializeObject<ServerResponse>(json);

                    if (response != null)
                        Invoke(new Action(() => HandleResponse(response)));
                }
            }
            catch { }
            finally
            {
                Invoke(new Action(() => {
                    MessageBox.Show("Mất kết nối tới Server!");
                    btnConnect.Enabled = true;
                }));
            }
        }

        private void HandleResponse(ServerResponse res)
        {
            if (res.Type == "DATA_RESULT")
            {
                // Tab 1: Hiển thị dữ liệu tìm kiếm
                dgvStocks.DataSource = res.Data;

                // Format hiển thị nếu cần
                if (dgvStocks.Columns["TradingDate"] != null) dgvStocks.Columns["TradingDate"].Visible = false;
            }
            else if (res.Type == "NOTIFICATION")
            {
                // Tab 2: Broadcast tin nhắn
                string displayMsg = $"[{res.Timestamp}] {res.Message}";
                lbNoti.Items.Add(displayMsg);

                // Nếu là thông báo kết quả gửi mail, hiện popup báo cho người dùng
                if (res.Message.Contains("Email"))
                {
                    MessageBox.Show(res.Message);
                }
            }
        }

        private void SendRequest(string command)
        {
            if (_client == null || !_client.Connected)
            {
                MessageBox.Show("Chưa kết nối Server!");
                return;
            }
            ClientRequest req = new ClientRequest
            {
                Command = command,
                Payload = new RequestPayload
                {
                    Size = (int)numSize.Value,
                    Date = dtpDate.Value.ToString("yyyy-MM-dd"),
                    Email = txtEmail.Text
                }
            };

            string json = JsonConvert.SerializeObject(req);
            byte[] data = Encoding.UTF8.GetBytes(json);

            try
            {
                _stream.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi tin: " + ex.Message);
            }
        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            SendRequest("FETCH_DATA");
        }


        private void btnEmail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập Email!");
                return;
            }
            SendRequest("SEND_EMAIL");
        }
    }
}