using System;
using System.Data.SQLite;

namespace REO01_ShopFloor_LocalController.Models
{
    public class ProductionStatusChecker
    {
        private readonly string databasePath;
        private const string TimeCondition = "Timestamp BETWEEN datetime(date('now', 'localtime'), '-8 hours') AND datetime(date('now', 'localtime', '+1 day'), '-8 hours', '-1 second')";

        public int WIP { get; private set; }
        public int OKCount { get; private set; }
        public int NGCount { get; private set; }

        public ProductionStatusChecker(string databasePath)
        {
            this.databasePath = databasePath;
        }

        /// <summary>
        /// 執行指定的查詢並回傳單一值.
        /// </summary>
        private T ExecuteScalar<T>(string query)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={this.databasePath};Version=3;"))
                {
                    conn.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        return result != null ? (T)Convert.ChangeType(result, typeof(T)) : default(T);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[ProductionStatusChecker] Error executing query: {ex.Message}");
                return default(T);
            }
        }

        public void UpdateWIP()
        {
            string query = $@"
                SELECT COUNT(*) FROM (
                    SELECT json_extract(JsonData, '$.PayLoad.SerialNumber') AS SerialNumber
                    FROM CellTestData
                    WHERE {TimeCondition}
                    GROUP BY SerialNumber
                ) AS Subquery;
            ";

            this.WIP = ExecuteScalar<int>(query);
            // Logger.Syslog($"[ProductionStatusChecker] Updated WIP: {WIP}");
        }

        public void UpdateOK()
        {
            // 將20個模組打包成pack有掃到的才會是OK品
            string query = $@"
                SELECT COUNT(*) FROM (
                    SELECT JsonData
                    FROM PackModuleData
                    WHERE {TimeCondition}
                ) AS FilteredByTime
                WHERE json_extract(JsonData, '$.PayLoad.Type') = 'MAP'
            ";

            this.OKCount = ExecuteScalar<int>(query);
            // Logger.Syslog($"[ProductionStatusChecker] Updated OKCount: {OKCount}");
        }

        public void UpdateNG()
        {
            this.NGCount = this.WIP - this.OKCount;
            // Logger.Syslog($"[ProductionStatusChecker] Updated NGCount: {NGCount}");
        }

        public int GetWorkStationCountOk(WorkStation station)
        {
            string query = string.Empty;
            if (station.DatabasePrefix == "PCBATest")
            {
                // 板測工站有 NG-PASS-PASS 機制，所以重複的 SN 取最後一筆
                query = $@"
                    WITH FilteredByTime AS (
                      SELECT JsonData,
                             row_number() OVER (
                                 PARTITION BY json_extract(JsonData, '$.PayLoad.SerialNumber')
                                 ORDER BY Timestamp DESC
                             ) AS rn
                      FROM {station.DatabasePrefix}Data
                      WHERE {TimeCondition}
                    )
                    SELECT COUNT(*) FROM FilteredByTime
                    WHERE rn = 1
                      AND json_extract(JsonData, '$.PayLoad.Result') IN ('OK', 'Pass');
                ";
            }
            else if (station.DatabasePrefix == "LabelPaste")
            {
                // 貼標機工站無明確 Result 欄位，僅抓筆數
                query = $@"
                    SELECT COUNT(*) FROM (
                        SELECT JsonData
                        FROM {station.DatabasePrefix}Data
                        WHERE {TimeCondition}
                    ) AS FilteredByTime;
                ";
            }
            else
            {
                query = $@"
                    SELECT COUNT(*) FROM (
                        SELECT JsonData
                        FROM {station.DatabasePrefix}Data
                        WHERE {TimeCondition}
                    ) AS FilteredByTime
                    WHERE json_extract(JsonData, '$.PayLoad.Result') IN ('OK', 'Pass');
                ";
            }
            return ExecuteScalar<int>(query);
        }

        public int GetWorkStationCountNg(WorkStation station)
        {
            string query = string.Empty;
            if (station.DatabasePrefix == "PCBATest")
            {
                // 板測工站有 NG-PASS-PASS 機制，所以重複的 SN 取最後一筆
                query = $@"
                    WITH FilteredByTime AS (
                      SELECT JsonData,
                             row_number() OVER (
                                 PARTITION BY json_extract(JsonData, '$.PayLoad.SerialNumber')
                                 ORDER BY Timestamp DESC
                             ) AS rn
                      FROM {station.DatabasePrefix}Data
                      WHERE {TimeCondition}
                    )
                    SELECT COUNT(*) FROM FilteredByTime
                    WHERE rn = 1
                      AND json_extract(JsonData, '$.PayLoad.Result') IN ('NG', 'Fail');
                ";
            }
            else if (station.DatabasePrefix == "LabelPaste")
            {
                // 設置一個一定會回傳0的查詢
                query = $@"
                    SELECT 0;
                ";
            }
            else
            {
                query = $@"
                    SELECT COUNT(*) FROM (
                        SELECT JsonData
                        FROM {station.DatabasePrefix}Data
                        WHERE {TimeCondition}
                    ) AS FilteredByTime
                    WHERE json_extract(JsonData, '$.PayLoad.Result') IN ('NG', 'Fail');
                ";
            }
            return ExecuteScalar<int>(query);
        }

        public float GetWorkStationYield(WorkStation station)
        {
            int okCount = GetWorkStationCountOk(station);
            int ngCount = GetWorkStationCountNg(station);
            if (okCount + ngCount == 0)
            {
                return 0;
            }
            return (float)okCount / (okCount + ngCount);
        }
    }
}
