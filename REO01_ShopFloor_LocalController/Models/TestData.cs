using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REO01_ShopFloor_LocalController.Models
{
    class TestData
    {
        // 動態儲存屬性
        private readonly Dictionary<string, object> properties = new Dictionary<string, object>();

        // 動態設定屬性
        public void SetProperty(string propertyName, object value)
        {
            if (propertyName == "Barcode")
            {
                propertyName = "SerialNumber";
            }
            if (properties.ContainsKey(propertyName))
            {
                properties[propertyName] = value;
            }
            else
            {
                properties.Add(propertyName, value);
            }
        }

        // 動態取得屬性
        public object GetProperty(string propertyName)
        {
            return properties.ContainsKey(propertyName) ? properties[propertyName] : null;
        }

        // 獲取所有屬性
        public Dictionary<string, object> GetAllProperties()
        {
            return properties;
        }

        // 覆寫 ToString 方法
        public override string ToString()
        {
            var formatted = string.Join(", ", properties.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
            return $"TestData {{ {formatted} }}";
        }
    }
}
