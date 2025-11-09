using System.Data;
using System.Reflection;
using System.Text;

namespace WinFormExportEXCEL
{
    public partial class Form1 : Form
    {
        #region Constructors

        public Form1()
        {
            InitializeComponent();
            dataGridView1.RowPostPaint += new DataGridViewRowPostPaintEventHandler(dataGridView1_RowPostPaint);
            // 刷新数据到DataGridView
            dataGridView1.DoubleBufferedDataGirdView(true);
        }

        #endregion Constructors

        #region Methods

        public void getdata()
        {
            try
            {
                OracleDatabase oracleDatabase = new(textBox2.Text.Trim());

                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("请输入SQL语句进行刷新", "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // int actual = 0;
                //OracleDatabase oracleDatabase = new("Data Source=192.168.101.203/GMRMYY;Password=bsoft;User ID=portal_emr;");
                //var sqlcon = _oracle.QueryDataSet("SELECT jlxh,t.Hjnr FROM EMR_BL_BLXG t where blbh=11005172");
                //var cmd = oracleDatabase.CreateCommand();
                //cmd.CommandText = textBox1.Text.Replace(";", string.Empty).Replace("；", string.Empty);
                ////ConfigurationManager.AppSettings["querysql"];
                var dataTable = new DataTable();
                //var reader = cmd.ExecuteReader();
                QueryHelper query = new QueryHelper(oracleDatabase);
                var reader = query.QueryDataReader(textBox1.Text.Replace(";", string.Empty).Replace("；", string.Empty));

                // 使用DataReader的GetSchemaTable方法动态创建列
                foreach (DataRow row in reader.GetSchemaTable().Rows)
                {
                    dataTable.Columns.Add(row["ColumnName"].ToString());
                }
                //循环列名，将列名转换为小写
                //foreach (DataColumn column in dataTable.Columns)
                //{
                //    column.ColumnName = column.ColumnName.ToLower();
                //}
                dataTable.Columns.Cast<DataColumn>().ToList().ForEach(c => c.ColumnName = c.ColumnName.ToLower());

                // 注册编码
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                //while the  row of data.
                var dataList = new List<object[]>();
                while (reader.Read())
                {
                    var values = new object[reader.FieldCount];
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        if (reader.GetFieldType(i) == typeof(byte[]))
                        {
                            // 如果字段是BLOB类型，将其存储为byte[]
                            long blobLength = reader.GetBytes(i, 0, null, 0, 0);
                            byte[] blobData = new byte[blobLength];
                            reader.GetBytes(i, 0, blobData, 0, (int)blobLength);
                            //blob转换为string
                            values[i] = Encoding.GetEncoding(comboBox1.Text.Trim()).GetString(blobData);
                            //Encoding encoding = Encoding.GetEncoding("GB2312");
                            //Byte[] bytes = Encoding.Convert(Encoding.Default, encoding, blobData);
                            //string result = encoding.GetString(blobData);
                            //values[i] = result;
                            //values[i] = Encoding.GetEncoding("gb2312").GetString(blobData);
                        }
                        else
                        {
                            values[i] = reader.GetValue(i);
                        }
                    }

                    dataList.Add(values);
                }

                // 将数据添加到DataTable中
                foreach (var values in dataList)
                {
                    var dataRow = dataTable.NewRow();
                    dataRow.ItemArray = values;
                    dataTable.Rows.Add(dataRow);
                }

                //根据textseach进行模糊匹配
                var bindingSource = new BindingSource();
                bindingSource.DataSource = dataTable;
                if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    bindingSource.Filter = $"blnr LIKE '%{txtSearch.Text.Trim()}%'";
                    dataGridView1.DataSource = bindingSource;
                }
                else
                {
                    bindingSource.Filter = "";
                    dataGridView1.DataSource = dataTable;
                }
                //* 你可以通过设置DataGridView的DefaultCellStyle.WrapMode属性为DataGridViewTriState.True来实现根据列内容自动换行。同时，你需要设置AutoSizeRowsMode属性为DataGridViewAutoSizeRowsMode.AllCells或者DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders来自动调整行高*/
                // dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion Methods

        private void button1_Click(object sender, EventArgs e)
        {
            // 导出到Excel
            var dt = (DataTable)dataGridView1.DataSource;

            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
            saveFileDialog.FilterIndex = 2;
            saveFileDialog.RestoreDirectory = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                MiniExcelLibs.MiniExcel.SaveAs(saveFileDialog.FileName, dt);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            getdata();
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // 获取行号
            var rowNumber = (e.RowIndex + 1).ToString();

            // 获取行号的显示区域
            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, dataGridView1.RowHeadersWidth, e.RowBounds.Height);

            // 绘制行号
            e.Graphics.DrawString(rowNumber, this.dataGridView1.Font, SystemBrushes.ControlText, headerBounds, StringFormat.GenericDefault);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //// 获取TextBox中的文本
            //string searchText = txtSearch.Text.Trim();
            //// 创建一个BindingSource并设置其DataSource为你的数据源
            //BindingSource bindingSource = new BindingSource();
            //bindingSource.DataSource = dataTable; // 你的数据源
            //dataGridView1.DataSource = bindingSource;
            //// 如果文本框为空，移除过滤
            //if (string.IsNullOrEmpty(searchText))
            //{
            //    bindingSource.Filter = "";
            //}
            //else
            //{
            //    // 使用LIKE操作符进行模糊匹配，%是通配符
            //    bindingSource.Filter = $"blnr LIKE '%{searchText}%'";
            //}
        }
    }
}

/// <summary>
/// 刷新DataGridView的双缓冲设置
/// </summary>
public static class DoubleBufferDataGridView
{
    #region Methods

    public static void DoubleBufferedDataGirdView(this DataGridView dgv, bool flag)
    {
        Type dgvType = dgv.GetType();
        PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        pi.SetValue(dgv, flag, null);
    }

    #endregion Methods
}
