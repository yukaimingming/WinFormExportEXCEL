using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace WinFormExportEXCEL

{
    //public interface IInterfaceOracle
    //{
    //    #region Methods

    // ///
    // <summary>
    //   /// 查询科室人员信息 ///
    // </summary>
    // ///
    // <param name="sql">
    //   ///
    // </param>
    // ///
    // <returns>
    //   ///
    // </returns>
    // DataSet GetInfo(string sql);

    // ///
    // <summary>
    //   /// 打开数据库连接 ///
    // </summary>
    // void OpenDatabase();

    //    #endregion Methods
    //}

    //public interface IQueryHelper
    //{
    //    #region Methods

    //    string getstring();

    //    OracleDataReader QueryDataReader(string sql);

    //    DataSet QueryDataSet(string sql);

    //    #endregion Methods
    //}

    //public class DataHelperOracle : IInterfaceOracle
    //{
    //    #region Constructors

    // //注入配置 public DataHelperOracle(IConfiguration configuration, ILogger<HomeController> logger)
    // { Configuration = configuration ?? throw new ArgumentNullException(nameof(configuration)); ;
    // _logger = logger ?? throw new ArgumentNullException(nameof(logger)); //_conn = connection ??
    // throw new ArgumentNullException(nameof(connection)); }

    // #endregion Constructors

    // #region Properties

    // public static IConfiguration Configuration { get; set; }

    // #endregion Properties

    // #region Fields

    // //private readonly OracleConnection _conn = new OracleConnection(); private readonly
    // ILogger<HomeController> _logger;

    // private OracleConnection _conn;

    // #endregion Fields

    // //设置只读

    // #region 连接Oracle服务器

    // public void OpenDatabase() { _conn.ConnectionString =
    // Configuration["DBCONNECT:ConnectionString"];//读取配置文件数据库 //log.Info("ConnectionString:" +
    // conn.ConnectionString); if (_conn.State != ConnectionState.Closed) { _conn.Close(); } }

    // #endregion 连接Oracle服务器

    // #region 获取his信息数据集

    // public DataSet GetInfo(string sql) { OpenDatabase(); try { OracleDataAdapter
    // oracleDataAdapter = new OracleDataAdapter(sql, _conn); DataSet ds = new DataSet();
    // _conn.Open(); oracleDataAdapter.Fill(ds);

    // if (oracleDataAdapter.Fill(ds) > 0) { return ds; } return ds; } catch (Exception ex) {
    // _logger.LogInformation("Exception:" + ex.Message + "\r\n" + ex.StackTrace); throw new
    // Exception(ex.Message); } }

    //    #endregion 获取his信息数据集
    //}

    public class OracleDatabase : IDisposable
    {
        #region Fields

        private OracleConnection _connection;

        #endregion Fields

        #region Constructors

        public OracleDatabase(string connectionString)
        {
            _connection = new OracleConnection(connectionString);
            _connection.Open();
        }

        #endregion Constructors

        #region Methods

        public OracleCommand CreateCommand()
        {
            var cmd = _connection.CreateCommand();
            return cmd;
        }

        public void Dispose()
        {
            _connection.Close();
            _connection.Dispose();
        }

        #endregion Methods
    }

    public class QueryHelper
    {
        //#region Fields

        #region Fields

        private OracleDatabase _database;

        #endregion Fields

        //#endregion Fields

        //#region Constructors

        #region Constructors

        public QueryHelper(OracleDatabase database)
        {
            _database = database;
        }

        #endregion Constructors

        // #region Methods

        #region Methods

        /// <summary>
        /// 生成返回datareader的sql语句
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public OracleDataReader QueryDataReader(string sql)
        {
            var command = _database.CreateCommand();
            command.CommandText = sql;
            OracleDataReader reader = command.ExecuteReader();
            return reader;
        }

        /// <summary>
        /// 生成返回QueryDataSet的sql语句
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public DataSet QueryDataSet(string sql)
        {
            var command = _database.CreateCommand();
            command.CommandText = sql;
            OracleDataAdapter adapter = new OracleDataAdapter(command);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }

        #endregion Methods
    }

    //public class Startup
    //{
    //    #region Methods

    // public void ConfigureServices(IServiceCollection services) {
    // services.AddSingleton<OracleDatabase>(new OracleDatabase("Your Connection String"));
    // services.AddTransient<QueryHelper>(); }

    //    #endregion Methods
    //}
}
