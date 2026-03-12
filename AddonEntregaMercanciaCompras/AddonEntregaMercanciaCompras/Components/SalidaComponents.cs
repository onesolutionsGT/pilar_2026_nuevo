using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddonEntregaMercanciaCompras.Components
{
    public class SalidaComponents
    {

        public static string FormID = "UDO_FT_SMCON";

        public Form MainForm { get; }

        public SalidaComponents()
        {
            AppContext.ActivateFormIsOpen(FormID);
            MainForm = AppContext.SBOApplication.Forms.ActiveForm;

            #region Buttons
            btnGuardar = MainForm.Items.Item("1").Specific;
            btnGuardar.Item.Visible = false;
            btnEntrdaMercaderia = MainForm.Items.Item("Item_3").Specific;

            SAPbouiCOM.Item oItem;
            SAPbouiCOM.Button oButton;
            oItem = MainForm.Items.Add("btnCrea", SAPbouiCOM.BoFormItemTypes.it_BUTTON);
            SAPbouiCOM.Item oItem1 = MainForm.Items.Item("2");
            oItem.Top = oItem1.Top;
            oItem.Left = 2;//oItem1.Left + oItem1.Width + 6;
            oItem.Width = oItem1.Width;
            oItem.Height = oItem1.Height;
            oButton = (SAPbouiCOM.Button)oItem.Specific;
            oButton.Caption = "Crear";
            btnCrearRegistro = MainForm.Items.Item("btnCrea").Specific;
            #endregion

            #region Matrix
            mtxDetalles = MainForm.Items.Item("0_U_G").Specific;
            #endregion

            #region Columns
            colCodigoArticulo = mtxDetalles.Columns.Item("C_0_1");
            colDescripcion = mtxDetalles.Columns.Item("C_0_2");
            colCodigoBarra = mtxDetalles.Columns.Item("C_0_8");
            colFechaVencimiento = mtxDetalles.Columns.Item("C_0_5");
            colCantidad = mtxDetalles.Columns.Item("C_0_3");
            colLote = mtxDetalles.Columns.Item("C_0_4");
            colAlmacen = mtxDetalles.Columns.Item("C_0_10");
            colPrecio = mtxDetalles.Columns.Item("C_0_6");
            colUbicacion = mtxDetalles.Columns.Item("Col_0");
            colExistencia = mtxDetalles.Columns.Item("C_0_9");
            colAtributo = mtxDetalles.Columns.Item("Col_1");
            #endregion

            #region EditText
            txtNoEntrada = MainForm.Items.Item("1_U_E").Specific;
            txtCodCliente = MainForm.Items.Item("20_U_E").Specific;
            txtCliente = MainForm.Items.Item("21_U_E").Specific;
            txtNoEntradaMercaderia = MainForm.Items.Item("Item_0").Specific;
            txtComentarios = MainForm.Items.Item("22_U_E").Specific;
            cmbTipoDocumento = MainForm.Items.Item("25_U_Cb").Specific;
            #endregion

            #region DbSource
            dataSourceDetalle = MainForm.DataSources.DBDataSources.Item("@SALIDA_DET");
            #endregion

        }

        #region Buttons
        public Button btnGuardar { get; set; }
        public Button btnEntrdaMercaderia { get; set; }
        public Button btnCrearRegistro { get; set; }
        #endregion

        #region Columns
        public Column colCodigoArticulo { get; set; }
        public Column colDescripcion { get; set; }
        public Column colCodigoBarra { get; set; }
        public Column colFechaVencimiento { get; set; }
        public Column colCantidad { get; set; }
        public Column colAlmacen { get; set; }
        public Column colLote { get; set; }
        public Column colPrecio { get; set; }
        public Column colUbicacion { get; set; }
        public Column colExistencia { get; set; }
        public Column colAtributo { get; set; }
        #endregion

        #region ComboBox
        public ComboBox cmbTipoDocumento { get; set; }
        #endregion

        #region Matrix
        public Matrix mtxDetalles { get; set; }
        #endregion

        #region EditText
        public EditText txtNoEntrada { get; set; }
        public EditText txtCodCliente { get; set; }
        public EditText txtCliente { get; set; }
        public EditText txtComentarios { get; set; }
        public EditText txtNoEntradaMercaderia { get; set; }
        #endregion

        #region DBDataSource
        public DBDataSource dataSourceDetalle { get; set; }
        #endregion
    }

}
