using Oracle.ManagedDataAccess.Client;
using System.Runtime.InteropServices;
using System.Text;

namespace WinFormExportEXCEL
{
    public partial class test : Form
    {
        #region Constructors

        public test()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Methods

        [DllImport(@"uwWordDll.dll", EntryPoint = "RecordData_GetStandardXml", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern void RecordData_GetStandardXml(string RecordData, string RecordName, Boolean showText, ref IntPtr RecordXmlData);

        public void query()
        {
            byte[] blobstr = new byte[0];
            byte[] blobstr2 = new byte[0];
            string RecordXmlData;
            string oradb = @"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=192.168.101.203)(PORT=1521))
                                           (CONNECT_DATA=(SERVICE_NAME=GMRMYY))));User Id=portal_his;Password=bsoft"; // 替换为你的连接信息
            OracleConnection conn = new OracleConnection(oradb);
            conn.Open();

            string sql = "Select BLNR From OMR_BL02 Where BLBH = '12825266'"; // 替换为你的查询语句
            OracleCommand cmd = new OracleCommand(sql, conn);
            OracleDataReader dr = cmd.ExecuteReader();

            // RecordData_GetStandardXml( dr,'XML',true ,RecordXmlData);

            var dataList = new List<object[]>();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            while (dr.Read())
            {
                long blobLength = dr.GetBytes(0, 0, null, 0, 0);
                byte[] blobData = new byte[blobLength];
                dr.GetBytes(0, 0, blobData, 0, (int)blobLength);
                string blostr = Encoding.GetEncoding("utf-8").GetString(blobData);
                //StringBuilder xmlstr = new StringBuilder((int)blobLength);

                IntPtr xmlstr = Marshal.AllocHGlobal(blobData.Length * 2); // 假设生成的XML字符串的长度不会超过原始字符串的两倍
                //调用dll,生成XML字符串
                RecordData_GetStandardXml(blostr, "门诊病历", true, ref xmlstr);
                //释放内存
                Marshal.FreeHGlobal(xmlstr);
                //把XML字符串转换为字符串
                RecordXmlData = Marshal.PtrToStringAnsi(xmlstr);
                //Marshal.FreeHGlobal(xmlstr);

                textBox1.Text = RecordXmlData;
                //把XML字符串转换为对象数组
                //Marshal.FreeHGlobal(result);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            query();
        }

        #endregion Methods
    }
}
