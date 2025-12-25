using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace StockShared
{
    public class ClientRequest
    {
        public string Command { get; set; } // "FETCH_DATA" hoặc "SEND_EMAIL"
        public RequestPayload Payload { get; set; }
    }

    public class RequestPayload
    {
        public int Size { get; set; }
        public string Date { get; set; } // Format: yyyy-MM-dd
        public string Email { get; set; }
    }

    public class ServerResponse
    {
        public string Status { get; set; } // "Success" | "Error"
        public string Type { get; set; }   // "DATA_RESULT" | "NOTIFICATION"
        public string Message { get; set; }
        public List<StockInfo> Data { get; set; }
        public string Timestamp { get; set; }
    }
    public class StockInfo
    {
        [JsonProperty("StockCode")]
        public string StockCode { get; set; }

        [JsonProperty("StockName")]
        public string StockName { get; set; }

        [JsonProperty("ClosePrice")]
        public decimal ClosePrice { get; set; }

        [JsonProperty("Change")]
        public decimal Change { get; set; }

        [JsonProperty("PerChange")]
        public decimal PerChange { get; set; }

        [JsonProperty("TotalVol")]
        public decimal TotalVol { get; set; } // Khối lượng
    }
}