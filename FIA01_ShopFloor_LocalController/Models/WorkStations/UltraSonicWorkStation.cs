using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace FIA01_ShopFloor_LocalController.Models
{
    internal class UltraSonicWorkStation : SocketWorkStation
    {
        public UltraSonicWorkStation(int bindPort)
        : base(bindPort, "database\\local.db", "UltraSonic")
        {
        }

        public override string FormatUploadJson(string receivedText)
        {
            var payloadObject = JsonConvert.DeserializeObject(receivedText);
            return JsonConvert.SerializeObject(
            new
            {
                WorkStationID = "4",
                TableSchema = "ultrasonic_result",
                CryptoKey = "null",
                PayLoad = payloadObject,
            }, Formatting.Indented);
        }
    }
}
