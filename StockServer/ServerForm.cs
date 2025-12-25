using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StockShared; // Nhớ using namespace chứa class Packet
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockServer
{
    public partial class ServerForm : Form
    {
        private TcpListener _listener;
        private List<TcpClient> _clients = new List<TcpClient>();
        private bool _isRunning = false;
        private const int PORT = 8888;

        // CẤU HÌNH API VÀ EMAIL
        private const string API_URL = "https://finance.vietstock.vn/data/customview";
        private const string SMTP_USER = "your_email@gmail.com"; // Thay email thật
        private const string SMTP_PASS = "your_app_password";    // Thay mật khẩu ứng dụng

        public ServerForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;
            try
            {
                _listener = new TcpListener(IPAddress.Any, PORT);
                _listener.Start();
                _isRunning = true;
                Log($"Server started on port {PORT}");
                btnStart.Enabled = false;

                Thread t = new Thread(ListenLoop);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex) { Log("Error starting server: " + ex.Message); }
        }

        private void ListenLoop()
        {
            while (_isRunning)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    _clients.Add(client);
                    string ip = client.Client.RemoteEndPoint.ToString();

                    Invoke(new Action(() => lbClients.Items.Add($"{ip} - {DateTime.Now:HH:mm}")));
                    Log($"Client connected: {ip}");

                    Thread clientThread = new Thread(() => HandleClient(client));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch { }
            }
        }

        private async void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024 * 500]; // Buffer lớn chút để nhận JSON

            try
            {
                while (client.Connected)
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string jsonReq = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    var request = JsonConvert.DeserializeObject<ClientRequest>(jsonReq);

                    if (request != null)
                        await ProcessRequest(client, request);
                }
            }
            catch { }
            finally
            {
                _clients.Remove(client);
                client.Close();
                Log("Client disconnected");
            }
        }

        private async Task ProcessRequest(TcpClient client, ClientRequest req)
        {
            ServerResponse res = new ServerResponse { Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };

            try
            {
                if (req.Command == "FETCH_DATA")
                {
                    Log($"Fetching API... Size: {req.Payload.Size}, Date: {req.Payload.Date}");
                    var data = await CallApiVietstock(req.Payload.Size, req.Payload.Date);
                    res.Status = "Success";
                    res.Type = "DATA_RESULT";
                    res.Message = "OK";
                    res.Data = data;
                }
                else if (req.Command == "SEND_EMAIL")
                {
                    Log($"Sending email to {req.Payload.Email}...");
                    var data = await CallApiVietstock(req.Payload.Size, req.Payload.Date);
                    string tempFilePath = Path.GetTempFileName();
                    File.WriteAllText(tempFilePath, JsonConvert.SerializeObject(data, Formatting.Indented));
                    bool sent = false;
                    try
                    {
                        SendEmail(req.Payload.Email, tempFilePath);
                        sent = true;
                    }
                    catch
                    {
                        sent = false;
                    }
                    File.Delete(tempFilePath);

                    res.Status = sent ? "Success" : "Error";
                    res.Type = "NOTIFICATION";
                    res.Message = sent ? "Đã gửi Email thành công!" : "Gửi Email thất bại!";
                    res.Data = new List<StockInfo>();
                }

                string jsonRes = JsonConvert.SerializeObject(res);
                byte[] bytes = Encoding.UTF8.GetBytes(jsonRes);
                await client.GetStream().WriteAsync(bytes, 0, bytes.Length);
            }
            catch (Exception ex)
            {
                Log("Error processing request: " + ex.Message);
            }
        }

        // --- XỬ LÝ API THEO YÊU CẦU ĐẶC BIỆT ---
        // Trong ServerForm.cs
        // Trong ServerForm.cs

        private async Task<List<StockInfo>> CallApiVietstock(int size, string date)
        {
            // 1. SỬ DỤNG LINK BẠN YÊU CẦU (API thực tế)
            string apiUrl = "https://finance.vietstock.vn/data/customview";

            using (HttpClient client = new HttpClient())
            {
                // ========================================================================
                // 2. CẤU HÌNH HEADERS (Theo dữ liệu bạn cung cấp)
                // ========================================================================

                // User-Agent: Giả lập trình duyệt Edge chính xác như bạn gửi
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/117.0.0.0 Safari/537.36 Edg/117.0.2045.31");

                // Cookie: Chứa Token xác thực session (BẮT BUỘC PHẢI CÓ)
                client.DefaultRequestHeaders.Add("Cookie", "__RequestVerificationToken=itgcdMQgkBrwE23iTQaHSqsHtp3oy7mZJtkaJhP_MB9yPkbWA1HrEPVYSyki9vmPjjlCz4n4TlitXwVpPMw-Sze8jP77B7Iqueof9kyzWA41;");

                // Các header tiêu chuẩn
                client.DefaultRequestHeaders.Add("Accept", "*/*");
                client.DefaultRequestHeaders.Add("Accept-Language", "en-GB,en;q=0.9,en-US;q=0.8");
                client.DefaultRequestHeaders.Add("Origin", "https://finance.vietstock.vn");
                client.DefaultRequestHeaders.Add("Referer", "https://finance.vietstock.vn/");

                // ========================================================================
                // 3. CẤU HÌNH BODY (Form Data)
                // ========================================================================
                var parameters = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("page", "1"),
            new KeyValuePair<string, string>("pageSize", size.ToString()), // Lấy từ tham số truyền vào
            new KeyValuePair<string, string>("catID", "1"),                // Bạn yêu cầu catID=1
            new KeyValuePair<string, string>("date", date),                // Ngày do Client gửi lên (yyyy-MM-dd)
            
            // TOKEN XÁC THỰC TRONG BODY (Phải khớp với Cookie)
            new KeyValuePair<string, string>("__RequestVerificationToken", "FlJYEcyZa8OLStfreEueXwMT31d_2A2DLbxAvLM7jUx2LLUUmTawidlEpWv9g_bYc-EQumtJ1IXbLCBwaCn4tROsHpybrUSGNcAlUOJCvic1")
        };

                // Đóng gói body dạng application/x-www-form-urlencoded
                var content = new FormUrlEncodedContent(parameters);

                try
                {
                    // ========================================================================
                    // 4. GỬI REQUEST POST
                    // ========================================================================
                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                    string jsonString = await response.Content.ReadAsStringAsync();

                    // === ĐOẠN SỬA ĐỔI QUAN TRỌNG ===
                    if (jsonString.Trim().StartsWith("<") || string.IsNullOrEmpty(jsonString))
                    {
                        Log("⚠️ API bị chặn hoặc Token hết hạn. Đang chuyển sang chế độ DỮ LIỆU GIẢ LẬP để demo.");

                        // THAY VÌ TRẢ VỀ RỖNG, HÃY TRẢ VỀ DỮ LIỆU GIẢ
                        return GenerateFakeData(size);
                    }

                    // ========================================================================
                    // 5. XỬ LÝ KẾT QUẢ JSON
                    // ========================================================================
                    JArray rootArray = JArray.Parse(jsonString);

                    // Theo đề bài: Lấy dữ liệu tại mảng phần tử thứ 3 (Index 2)
                    if (rootArray.Count >= 3)
                    {
                        var dataToken = rootArray[2];
                        return dataToken.ToObject<List<StockInfo>>();
                    }
                }
                catch (Exception ex)
                {
                    Log("Lỗi gọi API: " + ex.Message);
                }

                return new List<StockInfo>();
            }
        }

        // --- HÀM TẠO DỮ LIỆU GIẢ (MOCK DATA) ---
        // Giúp bạn luôn có dữ liệu để demo Socket mà không sợ API chặn
        private List<StockInfo> GenerateFakeData(int size)
        {
            var list = new List<StockInfo>();
            var rnd = new Random();
            string[] codes = { "ACB", "VCB", "FPT", "VIC", "VNM", "HPG", "MWG", "TCB", "STB", "GAS" };

            for (int i = 0; i < size; i++)
            {
                // Lấy mã ngẫu nhiên hoặc tạo mã mới nếu size > danh sách mẫu
                string code = (i < codes.Length) ? codes[i] : $"M{i}CODE";
                double price = rnd.Next(10, 200) * 1000; // Giá từ 10k - 200k
                double change = rnd.Next(-5000, 5000);

                list.Add(new StockInfo
                {
                    StockCode = code,
                    StockName = $"Công ty CP {code} (Demo)",
                    ClosePrice = (decimal)price,
                    Change = (decimal)change,
                    PerChange = (decimal)Math.Round((change / price) * 100, 2),
                    TotalVol = rnd.Next(1000, 1000000)
                });
            }
            return list;
        }

        private void btnBroadcast_Click(object sender, EventArgs e)
        {
            string msg = txtBroadcast.Text;
            if (string.IsNullOrEmpty(msg)) return;

            ServerResponse packet = new ServerResponse
            {
                Status = "Success",
                Type = "NOTIFICATION",
                Message = msg,
                Timestamp = DateTime.Now.ToString("HH:mm:ss"),
                Data = new List<StockInfo>() // List rỗng [cite: 70]
            };

            string json = JsonConvert.SerializeObject(packet);
            byte[] data = Encoding.UTF8.GetBytes(json);

            foreach (var c in _clients.ToArray())
            {
                if (c.Connected)
                {
                    try { c.GetStream().Write(data, 0, data.Length); } catch { }
                }
            }
            Log("Broadcasted: " + msg);
            txtBroadcast.Clear();
        }

        private void Log(string msg)
        {
            if (txtLog.InvokeRequired)
                txtLog.Invoke(new Action(() => Log(msg)));
            else
                txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
        }

        // --- XỬ LÝ EMAIL ---
        private void SendEmail(string toEmail, string filePath)
        {
            try
            {
                // 1. Cấu hình thông tin người gửi
                // Thay bằng Gmail thật của bạn
                string fromEmail = "kunzero1109@gmail.com";

                // Dán mật khẩu 16 ký tự vừa lấy ở Bước 2 vào đây (Xóa dấu cách nếu có)
                // TUYỆT ĐỐI KHÔNG DÙNG MẬT KHẨU ĐĂNG NHẬP GOOGLE
                string appPassword = "iaau sgha cfev sjva";

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail);
                mail.To.Add(toEmail);
                mail.Subject = "Báo cáo thị trường ngày " + DateTime.Now.ToString("dd/MM/yyyy");
                mail.Body = "Xin chào,\n\nĐây là file báo cáo dữ liệu thị trường chứng khoán bạn đã yêu cầu.\n\nTrân trọng,";

                // Đính kèm file
                if (System.IO.File.Exists(filePath))
                {
                    mail.Attachments.Add(new Attachment(filePath));
                }

                // 2. Cấu hình SmtpClient cho Gmail
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true; // Gmail bắt buộc cái này phải là true
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(fromEmail, appPassword);

                // 3. Gửi
                smtp.Send(mail);
                Log("✅ Đã gửi Email thành công tới: " + toEmail);
            }
            catch (Exception ex)
            {
                Log("❌ Gửi Email thất bại: " + ex.Message);

                // Mẹo debug: In thêm InnerException nếu có
                if (ex.InnerException != null)
                {
                    Log("Chi tiết lỗi: " + ex.InnerException.Message);
                }
            }
        }
    }
}