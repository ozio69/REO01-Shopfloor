using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REO01_ShopFloor_LocalController
{
    static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// 單一執行個體保護：使用命名 Mutex 防止重複啟動。
        /// </summary>
        [STAThread]
        static void Main()
        {
            const string mutexName = "REO01_ShopFloor_LocalController_Mutex_v1";
            bool createdNew;

            using (var mutex = new Mutex(true, mutexName, out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show("程式已在執行中。只能開啟一個執行。", "已啟動", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
        }
    }
}
