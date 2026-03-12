using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddonEntregaMercanciaCompras.Components
{
    public class EntradaComponents
    {
        public static string FormID = "UDO_FT_EMCON";

        public Form MainForm { get; }

        public EntradaComponents()
        {
            AppContext.ActivateFormIsOpen(FormID);
            MainForm = AppContext.SBOApplication.Forms.ActiveForm;

            #region Buttons
            btnGuardar = MainForm.Items.Item("1").Specific;
            #endregion

            #region Matrix
            mtxDetalles = MainForm.Items.Item("0_U_G").Specific;
            chfromDescripcion = MainForm.ChooseFromLists.Item("CFL_OITM2");
            #endregion

            #region Columns
            colCodigoArticulo = mtxDetalles.Columns.Item("C_0_1");
            colDescripcion = mtxDetalles.Columns.Item("C_0_2");
            colCodigoBarra = mtxDetalles.Columns.Item("C_0_8");
            colCantidad = mtxDetalles.Columns.Item("C_0_3");
            colLote = mtxDetalles.Columns.Item("C_0_4");
            colPrecio = mtxDetalles.Columns.Item("C_0_6");
            #endregion

            #region EditText
            txtCliente = MainForm.Items.Item("21_U_E").Specific;
            txtNoRefProveedor = MainForm.Items.Item("Item_1").Specific;
            txtComentarios = MainForm.Items.Item("22_U_E").Specific;
            #endregion

            #region DbSource
            dataSourceDetalle = MainForm.DataSources.DBDataSources.Item("@ENTRADA_DET");
            #endregion

        }

        #region Buttons
        public Button btnGuardar { get; set; }
        #endregion

        #region Columns
        public Column colCodigoArticulo { get; set; }
        public Column colCantidad { get; set; }
        public Column colDescripcion { get; set; }
        public Column colCodigoBarra { get; set; }
        public Column colLote { get; set; }
        public Column colPrecio { get; set; }
        #endregion

        #region EditText
        public EditText txtCliente { get; set; }
        public EditText txtNoRefProveedor{ get; set; }
        public EditText txtComentarios { get; set; }
        #endregion

        #region Matrix
        public Matrix mtxDetalles { get; set; }
        #endregion

        #region DBDataSource
        public DBDataSource dataSourceDetalle { get; set; }
        #endregion
    
        public ChooseFromList chfromDescripcion { get; set; }
    }
}


