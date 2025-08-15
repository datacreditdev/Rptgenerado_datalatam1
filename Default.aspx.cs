using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;

using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Microsoft.VisualBasic;

// Agregar los espacios de nombres al principio. 
//using CrystalDecisions.CrystalReports.Engine; 
using CrystalDecisions.Shared;

//Variables de Crystal Report 

public partial class _Default : System.Web.UI.Page
{
    public string cdgEmpresa;
    public string cveServScotia;
    public string emisoraBanorte;
    public string codCtaScotia;
    public string codCtaBanorte;
    ReportDocument grcReporte = new ReportDocument();
    DBService db = new DBService();
    Parameters oP = new Parameters();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
            string id = Request.QueryString.Get("id");
            string fecha = Request.QueryString.Get("fecha");
            string fechaFin = Request.QueryString.Get("fechaFin");
            string nivel = Request.QueryString.Get("nivel");
            string tipoCart = Request.QueryString.Get("tipoCart");
            string tipoProd = Request.QueryString.Get("tipoProd");
            string cartVig = Request.QueryString.Get("cartVig");
            string cartVenc = Request.QueryString.Get("cartVenc");
            string cartRest = Request.QueryString.Get("cartRest");
            string usuario = Request.QueryString.Get("usuario");
            string nomUsuario = Request.QueryString.Get("nomUsuario");
            string puesto = Request.QueryString.Get("puesto");
            string region = Request.QueryString.Get("region");
            string sucursal = Request.QueryString.Get("sucursal");
            string asesor = Request.QueryString.Get("asesor");
            string grupo = Request.QueryString.Get("grupo");
            string ciclo = Request.QueryString.Get("ciclo");
            string acred = Request.QueryString.Get("acred");
            string chqIni = Request.QueryString.Get("chqIni");
            string chqFin = Request.QueryString.Get("chqFin");
            string cuenta = Request.QueryString.Get("cuenta");
            string tipo = Request.QueryString.Get("tipo");
            string autorizado = Request.QueryString.Get("autorizado");
            string sec = Request.QueryString.Get("secuencia");
            string sic = Request.QueryString.Get("sic");
            string mes = Request.QueryString.Get("mes");
            string anio = Request.QueryString.Get("anio");
            string nivelMora = Request.QueryString.Get("nivelMora");
            string titulo = Request.QueryString.Get("titulo");
            string closeS = Request.QueryString.Get("close");

            string resultado = string.Empty;
            fecha = (fecha != null ? Convert.ToDateTime(fecha).ToString("dd/MM/yyyy") : fecha);
            fechaFin = (fechaFin != null ? Convert.ToDateTime(fechaFin).ToString("dd/MM/yyyy") : fechaFin);
            //id = "4";
            //usuario = "ADMIN";
            //nomUsuario = "ADMINISTRADOR DE SISTEMA";
            //fecha = "06/05/2022";
            //fechaFin = "31/08/2012";
            //region = "000";
            //sucursal = "000";
            //acred = "000005";
            //asesor = "000000";
            //nivel = "2";
            //tipoCart = "0";
            //grupo = "000003";
            //ciclo = "01";
            //cuenta = "30";
            //chqIni = "0000026";
            //chqFin = "0000026";
            //tipo = "C";
            //autorizado = "03/10/2012";
            //sec = "2";
            //sic = "CC";
            //mes = "11";
            //anio = "2021";
            if (id != null)
            {
                switch (id)
                {
                    case "1":
                        getRepMora(id, fecha, nivel, cartVig, cartVenc, cartRest, usuario, nomUsuario, region, sucursal, asesor, tipoProd, nivelMora, titulo);
                        break;
                    case "2":
                        getRepPagosTeoricos(fecha, nivel, usuario, nomUsuario, region, sucursal, asesor);
                        break;
                    case "3":
                        getRepAntSaldosBandas(fecha, nivel, tipoCart, usuario, nomUsuario, region, sucursal, asesor);
                        break;
                    case "4":
                        getEstadoCuentaIndSaldoIns(acred, ciclo, usuario);
                        break;
                }
            }
            else
            {
                LlenaRptError("", "Debe especificar correctamente el tipo de documento");
            }
        }
    }

    private void getEstadoCuentaIndSaldoIns(string acred, string ciclo, string usuario)
    {
        string empresa = cdgEmpresa;
        int iRes;
        try
        {
            DataSet dsEnc = new DataSet();
            DataSet dsDet = new DataSet();

            iRes = db.myExecuteNonQuery("SPIMPEDOCTAIND", CommandType.StoredProcedure,
                     oP.ParamsEdoCuenta(empresa, acred, ciclo, usuario));

            string query = "SELECT EC.* " +
                           ",(SELECT NOMBREC(NULL, NULL, 'I', 'N', PE.NOMBRE1, PE.NOMBRE2, PE.PRIMAPE, PE.SEGAPE) FROM PE WHERE CDGEM = EC.CDGEM AND CODIGO = EC.CDGPE) NOMPE " +
                           "FROM IMPESTADOCTA EC " +
                           "WHERE EC.CDGEM = '" + empresa + "' " +
                           "AND EC.CDGCLNS = '" + acred + "' " +
                           "AND EC.CICLO = '" + ciclo + "' " +
                           "AND EC.CLNS = 'I' " +
                           "AND EC.CDGPE = '" + usuario + "'";

            iRes = db.ExecuteDS(ref dsEnc, query, CommandType.Text);

            query = "SELECT MP.CDGEM " +
                    ",MP.CLNS " +
                    ",MP.CDGNS " +
                    ",MP.CDGCL " +
                    ",MP.CICLO " +
                    ",MP.PERIODO " +
                    ",MP.TIPO " +
                    ",MP.FREALDEP " +
                    ",MP.CANTIDAD " +
                    ",MP.PAGADOCAP " +
                    ",MP.PAGADOINT " +
                    ",MP.PAGADOREC " +
                    ",NVL((SELECT CASE WHEN FDEPOSITO IS NOT NULL THEN " +
                                "' (' || TO_CHAR(FDEPOSITO,'DD/MM/YYYY') || ')' " +
                                "ELSE '' " +
                                "END " +
                         "FROM PDI " +
                         "WHERE CDGEM = MP.CDGEM " +
                         "AND CDGCLNS = MP.CDGCLNS " +
                         "AND CLNS = MP.CLNS " +
                         "AND CDGCB = MP.CDGCB " +
                         "AND SECUENCIAIM = MP.SECUENCIA " +
                         "AND CANTIDAD = MP.CANTIDAD " +
                         "AND FECHAIM = MP.FDEPOSITO),'') PAGOIDEN " +
                    ",MP.PAGADOCOM " +
                    ",MP.PAGADOGAR " +
                    "FROM MP " +
                    "WHERE MP.CDGEM = '" + empresa + "' " +
                    "AND MP.CDGCLNS = '" + acred + "' " +
                    "AND MP.CDGCL = '" + acred + "' " +
                    "AND MP.CICLO = '" + ciclo + "' " +
                    "AND MP.CLNS = 'I' " +
                    "AND MP.ESTATUS <> 'E' " +
                    "ORDER BY MP.FREALDEP ASC, MP.PERIODO ASC, TO_NUMBER(MP.SECUENCIA), MP.TIPO";

            iRes = db.ExecuteDS(ref dsDet, query, CommandType.Text);

            if (dsEnc.Tables[0].Rows.Count > 0)
                LlenaEstadoCuentaSaldoIns(dsEnc, dsDet);
            else
                LlenaRptError("", "No se encontró información relacionada con los datos de consulta");
        }
        catch (Exception ex)
        {
            string mensaje = ex.Message;
            LlenaRptError("", "No es posible generar el documento.\n\nVerifique la información solicitada.");
        }
    }

    private void getRepAntSaldosBandas(string fecha, string nivel, string tipoCart, string usuario, string nomUsuario, string region, string suc, string asesor)
    {
        string empresa = cdgEmpresa;
        int iRes;
        try
        {
            DataSet ds = new DataSet();
            DataSet dsPDI = new DataSet();

            iRes = db.myExecuteNonQuery("SP_REP_ANT_SALDOS_BANDAS", CommandType.StoredProcedure, oP.ParamsBandas(empresa, Convert.ToDateTime(fecha),
                                        Convert.ToInt32(tipoCart), usuario, region, suc, asesor));

            string query = "SELECT REP_ANT_SALDOS_BANDAS.*, " +
                           "TO_CHAR(SYSDATE,'DD/MM/YYYY') FECHAIMP, " +
                           "TO_CHAR(SYSDATE,'HH24:MI:SS') HORAIMP " +
                           "FROM REP_ANT_SALDOS_BANDAS " +
                           "WHERE CDGEM = '" + empresa + "' " +
                           "AND CDGPE = '" + usuario + "'";

            iRes = db.ExecuteDS(ref ds, query, CommandType.Text);
            
            if (ds.Tables[0].Rows.Count > 0)
                LlenaRptAntSaldosBandas(ds, Convert.ToDateTime(fecha), Convert.ToInt32(nivel), Convert.ToInt32(tipoCart), nomUsuario);
            else
                LlenaRptError("", "No se encontró información relacionada con los datos de consulta");
        }
        catch (Exception ex)
        {
            string mensaje = ex.Message;
            LlenaRptError("", "No es posible generar el documento.\n\nVerifique la información solicitada.");
        }
    }

    private void getRepMora(string id, string fecha, string nivel, string cartVig, string cartVenc, string cartRest, string usuario,
                            string nomUsuario, string region, string sucursal, string asesor, string tipoProd, string nivelMora, string titulo)
    {
        string empresa = cdgEmpresa;
        int iRes;
        try
        {
            DataSet ds = new DataSet();
            DataSet dsPDI = new DataSet();

            iRes = db.myExecuteNonQuery("SP_REP_ANT_SALDOS", CommandType.StoredProcedure, oP.ParamsMora(empresa, Convert.ToDateTime(fecha),
                                        Convert.ToInt32(nivel), Convert.ToInt32(cartVig), Convert.ToInt32(cartVenc), Convert.ToInt32(cartRest),
                                        usuario, region, sucursal, asesor, tipoProd, nivelMora));

            string query = "SELECT RA.* " +
                           ",RA.MONEDA " +
                           ",TO_CHAR(SYSDATE,'DD/MM/YYYY') FECHAIMP " +
                           ",TO_CHAR(SYSDATE,'HH24:MI:SS') HORAIMP " +
                           "FROM REP_ANT_SALDOS RA " +
                           "WHERE CDGEM = '" + empresa + "' " +
                           "AND CDGPE = '" + usuario + "' " +
                           "ORDER BY CDGRG, CDGCO, INICIO DESC";

            iRes = db.ExecuteDS(ref ds, query, CommandType.Text);

            if (ds.Tables[0].Rows.Count > 0)
                LlenaRptMora(ds, id, Convert.ToDateTime(fecha), Convert.ToInt32(nivel), titulo, nomUsuario);
            else
                LlenaRptError("", "No se encontró información relacionada con los datos de consulta");
        }
        catch (Exception ex)
        {
            string mensaje = ex.Message;
            LlenaRptError("", "No es posible generar el documento.\n\nVerifique la información solicitada.");
        }
    }

    private void getRepPagosTeoricos(string fecha, string nivel, string usuario, string nomUsuario, string region, string suc, string asesor)
    {
        string empresa = cdgEmpresa;
        int iRes;
        try
        {
            DataSet ds = new DataSet();
            DataSet dsPDI = new DataSet();

            iRes = db.myExecuteNonQuery("SP_REP_PAGOS_T", CommandType.StoredProcedure, oP.ParamsPagosTeoricos(empresa, 
                                        Convert.ToDateTime(fecha), usuario, region, suc, asesor));

            string query = "SELECT REP_PAGOS_T.*, " +
                           "TO_CHAR(SYSDATE,'DD/MM/YYYY') FECHAIMP, " +
                           "TO_CHAR(SYSDATE,'HH24:MI:SS') HORAIMP " +
                           "FROM REP_PAGOS_T " +
                           "WHERE CDGEM = '" + empresa + "' " +
                           "AND CDGPE = '" + usuario + "'";

            iRes = db.ExecuteDS(ref ds, query, CommandType.Text);

            if (ds.Tables[0].Rows.Count > 0)
                LlenaRptPagosTeoricos(ds, Convert.ToDateTime(fecha), Convert.ToInt32(nivel), nomUsuario);
            else
                LlenaRptError("", "No se encontró información relacionada con los datos de consulta");
        }
        catch (Exception ex)
        {
            string mensaje = ex.Message;
            LlenaRptError("", "No es posible generar el documento.\n\nVerifique la información solicitada.");
        }
    }

    #region "DespliegaPdf"

    private void DisplayPdf(ReportDocument grcReporte)
    {
        try
        {
            MemoryStream oStream = new MemoryStream();
            try
            {
                oStream = (MemoryStream)grcReporte.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            }
            catch (Exception ex)
            {
                string mensaje = ex.Message;
            }
            Response.Clear();
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Buffer = true;
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(oStream.ToArray());
            oStream.Dispose();
            oStream.Close();
            grcReporte.Dispose();
            grcReporte.Close();
            Response.Flush();
            Response.Close();
        }
        catch (Exception exAsync)
        {
            string mensaje = exAsync.Message;
            Response.Close();
            LlenaRptError("", "No es posible generar el documento.\n\nVerifique la información solicitada.");
        }
    }

    #endregion

    #region "CargaReporte"

    private Boolean CargaReporte(string nombreReporte)
    {
        try
        {
            grcReporte.Load(Server.MapPath("") + "\\" + nombreReporte);
            return true;
        }
        catch (Exception ex)
        {
            String detalle;
            detalle = ex.Message;
            return false;
        }
    }

    #endregion

    private void LlenaRptError(string LD, string descripcion)
    {
        DsError.dtErrorDataTable dtError = new DsError.dtErrorDataTable();
        DataTable dtReporteError = (DataTable)dtError;
        DataSet dsRError = new DsError();
        DataRow drError = dtReporteError.NewRow();
        drError["Descripcion"] = descripcion;
        dtReporteError.Rows.Add(drError);
        dsRError.Tables["dtError"].ImportRow(drError);
        CargaReporte("Error.rpt");
        grcReporte.SetDataSource(dsRError);
        DisplayPdf(grcReporte);
    }

    private void LlenaEstadoCuentaSaldoIns(DataSet dsEnc, DataSet dsDet)
    {
        dsEdoCuenta.dtEncDataTable dtE = new dsEdoCuenta.dtEncDataTable();
        DataTable dtEnc = (DataTable)dtE;

        dsEdoCuenta.dtDetDataTable dtD = new dsEdoCuenta.dtDetDataTable();
        DataTable dtDet = (DataTable)dtD;

        DataSet dsEdoCta = new dsEdoCuenta();

        int i;
        int contFilas;

        contFilas = dsDet.Tables[0].Rows.Count;

        DataRow drEnc = dtEnc.NewRow();
        drEnc["CDGEM"] = dsEnc.Tables[0].Rows[0]["CDGEM"];
        drEnc["CDGCL"] = dsEnc.Tables[0].Rows[0]["CDGCLNS"];
        drEnc["NOMCL"] = dsEnc.Tables[0].Rows[0]["NOMBRE"];
        drEnc["RFC"] = dsEnc.Tables[0].Rows[0]["RFC"];
        drEnc["CALLE"] = dsEnc.Tables[0].Rows[0]["CALLE"];
        drEnc["NOMCOL"] = dsEnc.Tables[0].Rows[0]["NOMCOL"];
        drEnc["NOMEF"] = dsEnc.Tables[0].Rows[0]["NOMEF"];    
        drEnc["NOMMU"] = dsEnc.Tables[0].Rows[0]["NOMMU"];
        drEnc["CDGCO"] = dsEnc.Tables[0].Rows[0]["CDGCO"];
        drEnc["NOMCO"] = dsEnc.Tables[0].Rows[0]["NOMCO"];
        drEnc["CODPOSTAL"] = dsEnc.Tables[0].Rows[0]["CODPOSTAL"];
        drEnc["CICLO"] = dsEnc.Tables[0].Rows[0]["CICLO"];
        drEnc["INICIO"] = dsEnc.Tables[0].Rows[0]["INICIO"];
        drEnc["FIN"] = dsEnc.Tables[0].Rows[0]["FIN"];
        drEnc["PLAZO"] = dsEnc.Tables[0].Rows[0]["PLAZO"];
        drEnc["MONEDA"] = dsEnc.Tables[0].Rows[0]["MONEDA"];
        drEnc["CANTAUTOR"] = dsEnc.Tables[0].Rows[0]["CANTAUTOR"];
        drEnc["CANTENTRE"] = dsEnc.Tables[0].Rows[0]["CANTENTRE"];
        drEnc["PERIODICIDAD"] = dsEnc.Tables[0].Rows[0]["PERIODICIDAD"];
        drEnc["MULTPER"] = dsEnc.Tables[0].Rows[0]["MULTPERIO"];
        drEnc["SITUACION"] = dsEnc.Tables[0].Rows[0]["SITUACION"];
        drEnc["TASA"] = dsEnc.Tables[0].Rows[0]["TASA"];
        drEnc["CLNS"] = dsEnc.Tables[0].Rows[0]["CLNS"];
        drEnc["FECHACALC"] = dsEnc.Tables[0].Rows[0]["FECHA"];
        drEnc["PARCIALIDAD"] = dsEnc.Tables[0].Rows[0]["PARCIALIDAD"];
        drEnc["FECPARC"] = dsEnc.Tables[0].Rows[0]["FECPARC"];
        //CAPITAL VIGENTE
        drEnc["SALDOCAP"] = dsEnc.Tables[0].Rows[0]["SALDOCAP"];
        //INTERES VIGENTE
        drEnc["SALDOINT"] = dsEnc.Tables[0].Rows[0]["SALDOINT"];
        //TOTAL VIGENTE
        drEnc["TOTALAPAGAR"] = dsEnc.Tables[0].Rows[0]["TOTALVIGENTE"];
        drEnc["TASAANUAL"] = dsEnc.Tables[0].Rows[0]["TASAANUAL"];
        //drEnc["TOTALAPAGAR"] = dsEnc.Tables[0].Rows[0]["TOTALAPAGAR"];
        drEnc["TASAANUALSIVA"] = dsEnc.Tables[0].Rows[0]["TASAANUALSIVA"];
        //drEnc["TASAMORATORIA"] = dsEnc.Tables[0].Rows[0]["TASAMORATORIA"];
        drEnc["PERIOTRANS"] = dsEnc.Tables[0].Rows[0]["PERIOTRANS"];
        drEnc["CAPITALPAGADO"] = dsEnc.Tables[0].Rows[0]["CAPITALPAGADO"];
        drEnc["INTERESPAGADO"] = dsEnc.Tables[0].Rows[0]["INTERESPAGADO"];
        drEnc["TOTALABONOS"] = dsEnc.Tables[0].Rows[0]["ABONOS"];
        drEnc["TOTALCARGOS"] = dsEnc.Tables[0].Rows[0]["CARGOS"];
        //drEnc["CAT"] = Convert.ToDecimal(cat);
        drEnc["DIASMORA"] = dsEnc.Tables[0].Rows[0]["DIASMORA"];
        drEnc["MORACAP"] = dsEnc.Tables[0].Rows[0]["MORACAP"];
        drEnc["MORAINT"] = dsEnc.Tables[0].Rows[0]["MORAINT"];
        drEnc["MORATOTAL"] = dsEnc.Tables[0].Rows[0]["MORATOTAL"];
        //drEnc["MORATPAGADO"] = dsEnc.Tables[0].Rows[0]["MORATPAGADO"];
        drEnc["IVA"] = dsEnc.Tables[0].Rows[0]["IVA"];
        drEnc["NOMPE"] = dsEnc.Tables[0].Rows[0]["NOMPE"];
        dtEnc.Rows.Add(drEnc);
        dsEdoCta.Tables["dtEnc"].ImportRow(drEnc);

        for (i = 0; i < contFilas; i++)
        {
            DataRow drDet = dtDet.NewRow();
            drDet["PERIODO"] = dsDet.Tables[0].Rows[i]["PERIODO"];
            drDet["FREALDEP"] = dsDet.Tables[0].Rows[i]["FREALDEP"];
            drDet["PAGOIDEN"] = dsDet.Tables[0].Rows[i]["PAGOIDEN"];
            drDet["CANTIDAD"] = dsDet.Tables[0].Rows[i]["CANTIDAD"];
            drDet["PAGADOCAP"] = dsDet.Tables[0].Rows[i]["PAGADOCAP"];
            drDet["PAGADOINT"] = dsDet.Tables[0].Rows[i]["PAGADOINT"];
            drDet["PAGADOREC"] = dsDet.Tables[0].Rows[i]["PAGADOREC"];
            //drDet["PAGADOCOM"] = dsDet.Tables[0].Rows[i]["PAGADOCOM"];
            //drDet["PAGADOGAR"] = dsDet.Tables[0].Rows[i]["PAGADOGAR"];
            drDet["CLNS"] = dsDet.Tables[0].Rows[i]["CLNS"];
            drDet["CICLO"] = dsDet.Tables[0].Rows[i]["CICLO"];
            drDet["CDGCL"] = dsDet.Tables[0].Rows[i]["CDGCL"];
            drDet["TIPO"] = dsDet.Tables[0].Rows[i]["TIPO"];
            dtDet.Rows.Add(drDet);
            dsEdoCta.Tables["dtDet"].ImportRow(drDet);
        }

        CargaReporte("EstadoCuentaIndSaldoIns.rpt");
        grcReporte.SetDataSource(dsEdoCta);
        DisplayPdf(grcReporte);
    }

    private void LlenaRptAntSaldosBandas(DataSet ds, DateTime fecha, int nivel, int tipoCart, string nomUsuario)
    {
        dsRepBandas.dtBandasDataTable dt = new dsRepBandas.dtBandasDataTable();
        DataTable dtReporteBandas = (DataTable)dt;

        dsRepBandas.dtInfoRepDataTable dtInfo = new dsRepBandas.dtInfoRepDataTable();
        DataTable dtReporteInfo = (DataTable)dtInfo;

        DataSet dsBandas = new dsRepBandas();

        int i;
        int contFilas;
        string textoCart = string.Empty;

        contFilas = ds.Tables[0].Rows.Count;

        for (i = 0; i < contFilas; i++)
        {
            DataRow drBandas = dtReporteBandas.NewRow();
            drBandas["REGIONAL"] = ds.Tables[0].Rows[i]["CDGRG"] + " - " + ds.Tables[0].Rows[i]["NOMRG"];
            drBandas["COORDINACION"] = ds.Tables[0].Rows[i]["CDGCO"] + " - " + ds.Tables[0].Rows[i]["NOMCO"];
            drBandas["OF_CREDITO"] = ds.Tables[0].Rows[i]["CDGOCPE"] + " - " + ds.Tables[0].Rows[i]["NOMPE"];
            drBandas["GRUPO"] = ds.Tables[0].Rows[i]["CDGCLNS"] + " " + ds.Tables[0].Rows[i]["NOMCLNS"];
            drBandas["CICLO"] = ds.Tables[0].Rows[i]["CICLO"];
            drBandas["INICIO"] = Convert.ToDateTime(ds.Tables[0].Rows[i]["INICIO"]).ToString("dd/MM/yyyy");
            drBandas["SALDO_TOTAL"] = ds.Tables[0].Rows[i]["SALDOCAP"];
            drBandas["MORA_TOTAL"] = ds.Tables[0].Rows[i]["MORA_TOTAL"];
            drBandas["MORA_7"] = ds.Tables[0].Rows[i]["MORA1"];
            drBandas["MORA_15"] = ds.Tables[0].Rows[i]["MORA2"];
            drBandas["MORA_30"] = ds.Tables[0].Rows[i]["MORA3"];
            drBandas["MORA_60"] = ds.Tables[0].Rows[i]["MORA4"];
            drBandas["MORA_90"] = ds.Tables[0].Rows[i]["MORA5"];
            drBandas["MORA_120"] = ds.Tables[0].Rows[i]["MORA6"];
            drBandas["MORA_SUP_120"] = ds.Tables[0].Rows[i]["MORA7"];
            drBandas["SALDO_GL"] = ds.Tables[0].Rows[i]["SDOGARANTIA"];
            drBandas["MORATORIOS"] = ds.Tables[0].Rows[i]["MORATORIOS"];
            dtReporteBandas.Rows.Add(drBandas);
            dsBandas.Tables["dtBandas"].ImportRow(drBandas);
        }

        switch (tipoCart)
        {
            case 0:
                textoCart = "CARTERA VIGENTE Y VENCIDA";
                break;
            case 1:
                textoCart = "CARTERA VIGENTE";
                break;
            case 2:
                textoCart = "CARTERA VENCIDA";
                break;
        }

        DataRow drInfo = dtReporteInfo.NewRow();
        drInfo["FEC_IMP"] = ds.Tables[0].Rows[0]["FECHAIMP"];
        drInfo["HORA_IMP"] = ds.Tables[0].Rows[0]["HORAIMP"];
        drInfo["FECHA"] = fecha.ToString("dd/MM/yyyy");
        drInfo["USUARIO"] = nomUsuario;
        drInfo["REGISTROS"] = contFilas;
        drInfo["TIPO_CART"] = textoCart;
        dtReporteInfo.Rows.Add(drInfo);
        dsBandas.Tables["dtInfoRep"].ImportRow(drInfo);

        switch (nivel)
        {
            case 0:
                CargaReporte("repAntSaldosBandasReg.rpt");
                break;
            case 1:
                CargaReporte("repAntSaldosBandasSuc.rpt");
                break;
            case 2:
                CargaReporte("repAntSaldosBandasAse.rpt");
                break;
        }
        grcReporte.SetDataSource(dsBandas);
        DisplayPdf(grcReporte);
    }

    private void LlenaRptMora(DataSet ds, string id, DateTime fecha, int nivel, string titulo, string nomUsuario)
    {
        dsRepMora.dtMoraDataTable dtMora = new dsRepMora.dtMoraDataTable();
        DataTable dtReporteMora = (DataTable)dtMora;

        dsRepMora.dtInfoRepDataTable dtInfo = new dsRepMora.dtInfoRepDataTable();
        DataTable dtReporteInfo = (DataTable)dtInfo;

        DataSet dsMora = new dsRepMora();

        int i;
        int contFilas;
        string textoCart = string.Empty;

        contFilas = ds.Tables[0].Rows.Count;

        for (i = 0; i < contFilas; i++)
        {
            DataRow drMora = dtReporteMora.NewRow();
            drMora["REGIONAL"] = ds.Tables[0].Rows[i]["CDGRG"] + " - " + ds.Tables[0].Rows[i]["NOMRG"];
            drMora["COORDINACION"] = ds.Tables[0].Rows[i]["CDGCO"] + " - " + ds.Tables[0].Rows[i]["NOMCO"];
            drMora["OF_CREDITO"] = ds.Tables[0].Rows[i]["NOMPE"];
            drMora["TIPOPROD"] = ds.Tables[0].Rows[i]["MONEDA"];
            drMora["GRUPO"] = ds.Tables[0].Rows[i]["CDGCLNS"] + " " + ds.Tables[0].Rows[i]["NOMCLNS"];
            drMora["CICLO"] = ds.Tables[0].Rows[i]["CICLO"];
            drMora["INICIO"] = Convert.ToDateTime(ds.Tables[0].Rows[i]["INICIO"]).ToString("dd/MM/yyyy");
            //drMora["FEC_FIN"] = ds.Tables[0].Rows[i]["FECHA_FIN"].ToString() != "" ? Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_FIN"]).ToString("dd/MM/yyyy"): "";
            drMora["PLAZO"] = ds.Tables[0].Rows[i]["PLAZO"];
            drMora["CANT_ENTRE"] = ds.Tables[0].Rows[i]["CARTERAVIG"];
            drMora["SALDO_CAPITAL"] = ds.Tables[0].Rows[i]["SALDO_CAPITAL"];
            drMora["SALDO_INTERES"] = ds.Tables[0].Rows[i]["SALDO_INTERES"];
            drMora["SALDO_TOTAL"] = ds.Tables[0].Rows[i]["SALDO"];
            drMora["PAGOS_COMP"] = ds.Tables[0].Rows[i]["MORA1"];
            drMora["PAGOS_EFECT"] = ds.Tables[0].Rows[i]["MORA2"];
            drMora["PARCIALIDAD"] = ds.Tables[0].Rows[i]["PARCIALIDAD"];
            drMora["PERIO_TRANS"] = ds.Tables[0].Rows[i]["PERIO_TRANS"];
            drMora["FEC_ULT_PAGO"] = ds.Tables[0].Rows[i]["FECHA_ULT_PAGO"];
            drMora["MONTO_ULT_PAGO"] = ds.Tables[0].Rows[i]["MONTO_ULT_PAGO"];
            drMora["MORA_TOTAL"] = ds.Tables[0].Rows[i]["MORA3"];
            drMora["DIAS_MORA"] = ds.Tables[0].Rows[i]["DIAS_MORA"];
            drMora["MORATORIOS"] = ds.Tables[0].Rows[i]["MORA6"];
            dtReporteMora.Rows.Add(drMora);
            dsMora.Tables["dtMora"].ImportRow(drMora);
        }

        DataRow drInfo = dtReporteInfo.NewRow();
        drInfo["FEC_IMP"] = ds.Tables[0].Rows[0]["FECHAIMP"];
        drInfo["HORA_IMP"] = ds.Tables[0].Rows[0]["HORAIMP"];
        drInfo["FECHA"] = fecha.ToString("dd/MM/yyyy");
        drInfo["USUARIO"] = nomUsuario;
        drInfo["REGISTROS"] = contFilas;
        drInfo["TIPO_CART"] = titulo;
        dtReporteInfo.Rows.Add(drInfo);
        dsMora.Tables["dtInfoRep"].ImportRow(drInfo);

        switch (nivel)
        {
            case 0:
                if (id == "1")
                    CargaReporte("RepSituacionCarteraReg.rpt");
                break;
            case 1:
                if (id == "1")
                    CargaReporte("RepSituacionCarteraSuc.rpt");
                break;
            case 2:
                if (id == "1")
                    CargaReporte("RepSituacionCarteraAse.rpt");
                break;
        }
        grcReporte.SetDataSource(dsMora);
        DisplayPdf(grcReporte);
    }

    private void LlenaRptPagosTeoricos(DataSet ds, DateTime fecha, int nivel, string nomUsuario)
    {
        dsRepPT.dtPagosTeoricosDataTable dtPT = new dsRepPT.dtPagosTeoricosDataTable();
        DataTable dtReportePT = (DataTable)dtPT;

        dsRepPT.dtInfoRepDataTable dtInfo = new dsRepPT.dtInfoRepDataTable();
        DataTable dtReporteInfo = (DataTable)dtInfo;

        DataSet dsPT = new dsRepPT();

        int i;
        int contFilas;

        contFilas = ds.Tables[0].Rows.Count;

        for (i = 0; i < contFilas; i++)
        {
            DataRow drPT = dtReportePT.NewRow();
            drPT["REGIONAL"] = ds.Tables[0].Rows[i]["CDGRG"] + " - " + ds.Tables[0].Rows[i]["NOMRG"];
            drPT["COORDINACION"] = ds.Tables[0].Rows[i]["CDGCO"] + " - " + ds.Tables[0].Rows[i]["NOMCO"];
            drPT["OF_CREDITO"] = ds.Tables[0].Rows[i]["CDGOCPE"] + " - " + ds.Tables[0].Rows[i]["NOMPE"];
            drPT["GRUPO"] = ds.Tables[0].Rows[i]["CDGCLNS"] + " " + ds.Tables[0].Rows[i]["NOMCLNS"];
            drPT["CICLO"] = ds.Tables[0].Rows[i]["CICLO"];
            drPT["PAGOS_COMP"] = ds.Tables[0].Rows[i]["PAGOTEO"];
            drPT["PAGOS_EFECT"] = ds.Tables[0].Rows[i]["PAGOREAL"];
            //drPT["MORA_TOTAL"] = ds.Tables[0].Rows[i]["SALDO"];
            dtReportePT.Rows.Add(drPT);
            dsPT.Tables["dtPagosTeoricos"].ImportRow(drPT);
        }

        DataRow drInfo = dtReporteInfo.NewRow();
        drInfo["FEC_IMP"] = ds.Tables[0].Rows[0]["FECHAIMP"];
        drInfo["HORA_IMP"] = ds.Tables[0].Rows[0]["HORAIMP"];
        drInfo["FECHA"] = fecha.ToString("dd/MM/yyyy");
        drInfo["USUARIO"] = nomUsuario;
        drInfo["REGISTROS"] = contFilas;
        dtReporteInfo.Rows.Add(drInfo);
        dsPT.Tables["dtInfoRep"].ImportRow(drInfo);

        switch (nivel)
        {
            case 0:
                CargaReporte("repPagosTeoricosReg.rpt");
                break;
            case 1:
                CargaReporte("repPagosTeoricosSuc.rpt");
                break;
            case 2:
                CargaReporte("repPagosTeoricosAse.rpt");
                break;
        }
        grcReporte.SetDataSource(dsPT);
        DisplayPdf(grcReporte);
    }

    #region Convertir

    private static string[] UNIDADES = { "", "UN ", "DOS ", "TRES ",
			"CUATRO ", "CINCO ", "SEIS ", "SIETE ", "OCHO ", "NUEVE ", "DIEZ ",
			"ONCE ", "DOCE ", "TRECE ", "CATORCE ", "QUINCE ", "DIECISEIS ",
			"DIECISIETE ", "DIECIOCHO ", "DIECINUEVE ", "VEINTE " };

    private static string[] DECENAS = { "VEINTI", "TREINTA ", "CUARENTA ",
			"CINCUENTA ", "SESENTA ", "SETENTA ", "OCHENTA ", "NOVENTA ",
			"CIEN " };

    private static string[] CENTENAS = { "CIENTO ", "DOSCIENTOS ",
			"TRESCIENTOS ", "CUATROCIENTOS ", "QUINIENTOS ", "SEISCIENTOS ",
			"SETECIENTOS ", "OCHOCIENTOS ", "NOVECIENTOS " };

    public string convierteNumeroaLetra(decimal number)
    {
        string converted = string.Empty;

        // Validamos que sea un numero legal
        //double doubleNumber = StoreMath.round(number);
        if (number > 999999999)
            return "";

        string[] splitNumber = number.ToString().Replace('.', '#').Split('#');

        // Descompone el trio de millones - ¡SGT!
        int millon = Convert.ToInt32(getDigitAt(splitNumber[0], 8)
                + getDigitAt(splitNumber[0], 7)
                + getDigitAt(splitNumber[0], 6));
        if (millon == 1)
            converted = "UN MILLON ";
        if (millon > 1)
            converted = convierteNumero(millon.ToString()) + "MILLONES ";

        // Descompone el trio de miles - ¡SGT!
        int miles = Convert.ToInt32(getDigitAt(splitNumber[0], 5)
                + getDigitAt(splitNumber[0], 4)
                + getDigitAt(splitNumber[0], 3));
        if (miles == 1)
            converted += "MIL ";
        if (miles > 1)
            converted += convierteNumero(miles.ToString()) + "MIL ";

        // Descompone el ultimo trio de unidades - ¡SGT!
        int cientos = Convert.ToInt32(getDigitAt(splitNumber[0], 2)
                + getDigitAt(splitNumber[0], 1)
                + getDigitAt(splitNumber[0], 0));
        if (cientos == 1)
            converted += "UN ";

        if (millon + miles + cientos == 0)
            converted += "CERO ";
        if (cientos > 1)
            converted += convierteNumero(cientos.ToString());

        //Verifica la cantidad para escribir el texto en plural o singular
        if (number >= 1 && number < 2)
            converted += "PESO ";
        else
            converted += "PESOS ";

        // Descompone los centavos - Camilo
        string centavos = string.Empty;

        if (splitNumber.Length > 1)
            centavos = getDigitAt(splitNumber[1], 1) + getDigitAt(splitNumber[1], 0);
        else
            centavos = "00";

        converted += centavos + "/100 M.N.";

        /*if (centavos == 1)
			converted += " CON UN CENTAVO";
		if (centavos > 1)
			converted += " CON " + convertNumber(String.valueOf(centavos))
					+ "CENTAVOS";*/

        return converted;
    }

    /**
     * Convierte los trios de numeros que componen las unidades, las decenas y
     * las centenas del numero.
     * <p>
     * Creation date 3/05/2006 - 05:33:40 PM
     * 
     * @param number
     *            Numero a convetir en digitos
     * @return Numero convertido en letras
     * @since 1.0
     */
    private String convierteNumero(String number)
    {
        string output = string.Empty;

        if (number.Length > 3)
            return "";

        if (getDigitAt(number, 2) != "0")
            output = CENTENAS[Convert.ToInt32(getDigitAt(number, 2)) - 1];

        int k = Convert.ToInt32(getDigitAt(number, 1)
                + getDigitAt(number, 0));

        if (k <= 20)
            output += UNIDADES[k];
        else
        {
            if (k > 30 && getDigitAt(number, 0) != "0")
                output += DECENAS[Convert.ToInt32(getDigitAt(number, 1)) - 2] + "Y "
                        + UNIDADES[Convert.ToInt32(getDigitAt(number, 0))];
            else
                output += DECENAS[Convert.ToInt32(getDigitAt(number, 1)) - 2]
                        + UNIDADES[Convert.ToInt32(getDigitAt(number, 0))];
        }

        // Caso especial con el 100
        if (getDigitAt(number, 2) == "1" && k == 0)
            output = "CIEN ";

        return output;
    }

    /**
     * Retorna el digito numerico en la posicion indicada de derecha a izquierda
     * <p>
     * Creation date 3/05/2006 - 05:26:03 PM
     * 
     * @param origin
     *            Cadena en la cual se busca el digito
     * @param position
     *            Posicion de derecha a izquierda a retornar
     * @return Digito ubicado en la posicion indicada
     * @since 1.0
     */
    public string getDigitAt(string origin, int position)
    {
        if (origin.Length > position && position >= 0)
            return origin.Substring(origin.Length - position - 1, 1);
        return "0";
    }

    public string GeneraCAT(string ValorCat, int NoPagos, string Periodo)
    {
        // ValorCat es una cadena de este tipo
        //<ValorCat>-49000.00, 4695.87, 4695.87, 4695.87, 4695.87, 4695.87, 4695.87, 4695.87, 4695.87, 4695.87, 4695.87, 4695.87, 4695.91</ValorCat> 
        // <Periodo>Semanal</Periodo> <Periodo>Quincenal</Periodo> <Periodo>Mensual</Periodo> 

        try
        {
            int NoSemanas = 0;
            char[] sep = { '|' };
            string[] Array = ValorCat.Split(sep);
            double[] valueArray;
            valueArray = new double[NoPagos + 1];

            for (int i = 0; i < Array.Length; i++)
            {
                valueArray[i] = double.Parse(Array[i]);
            }
            if ((Periodo == "Semanal") || (Periodo == "semanas") || (Periodo == "S"))
                NoSemanas = 52;
            else if ((Periodo == "Quincenal") || (Periodo == "catorcenas") || (Periodo == "C") || (Periodo == "Q"))
                NoSemanas = 24;
            else if ((Periodo == "Mensual") || (Periodo == "meses") || (Periodo == "M"))
                NoSemanas = 12;
            else if (Periodo == "trimestres")
                NoSemanas = 4;
            else if (Periodo == "semestres")
                NoSemanas = 2;

            double guess = 0.1;
            double CalcRetRate = Math.Round(((Financial.IRR(ref valueArray, guess))), 2);
            string IRR = CalcRetRate.ToString("#0.000");
            double CAT = Math.Round(((Math.Pow(1 + (double.Parse(IRR)), NoSemanas) - 1) * 100), 2);
            return CAT.ToString();//.ToString("##0.00");
        }
        catch (Exception)
        {
            return "0";
        }
    }

    #endregion
}