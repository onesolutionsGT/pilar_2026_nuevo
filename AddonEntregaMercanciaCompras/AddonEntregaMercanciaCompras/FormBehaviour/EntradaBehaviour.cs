using AddonEntregaMercanciaCompras.Components;
using AddonEntregaMercanciaCompras.DataAccess;
using AddonEntregaMercanciaCompras.Models;
using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddonEntregaMercanciaCompras.FormBehaviour
{
    public class EntradaBehaviour : EntradaComponents
    {

        public EntradaBehaviour()
        {
            setEvents();
            setEnableForm(true);
        }

        private void setEnableForm(bool enabled)
        {
            this.txtCliente.Item.Enabled = enabled;
            this.mtxDetalles.Item.Enabled = enabled;
            this.btnGuardar.Item.Enabled = enabled;
            this.txtComentarios.Item.Enabled = enabled;
            this.txtNoRefProveedor.Item.Enabled = enabled;

        }

        private void MenuEvent_Menus(ref MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {

                if (pVal.BeforeAction) return;

                string[] accciones = { "1282" }; //Eventos de Menu Superior

                if (accciones.Contains(pVal.MenuUID)) setEnableForm(true);
            }
            catch
            {
                BubbleEvent = false;
            }
        }

        private void setEvents()
        {
            AppContext
                .SBOApplication
                .ItemEvent += new SAPbouiCOM._IApplicationEvents_ItemEventEventHandler(SBOApplication_ItemEvent);

            AppContext
                .SBOApplication
                .MenuEvent += new SAPbouiCOM._IApplicationEvents_MenuEventEventHandler(MenuEvent_Menus);

            this
              .mtxDetalles
              .KeyDownBefore += new SAPbouiCOM._IMatrixEvents_KeyDownBeforeEventHandler(KeyDownBefore_MtxDetalles);

            this
              .btnGuardar
              .ClickBefore += new SAPbouiCOM._IButtonEvents_ClickBeforeEventHandler(ClickBefore_btnGuardar);

        }

        private void ClickBefore_btnGuardar(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            this.MainForm.Freeze(true);
            try
            {
                Validaciones();
            }
            catch (Exception ex)
            {
                AppContext
                  .SBOApplication
                  .StatusBar
                  .SetText(ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);

                BubbleEvent = false;
            }
            finally
            {
                this.MainForm.Freeze(false);
            }
        }

        private void Validaciones()
        {
            if (this.MainForm.Mode == BoFormMode.fm_UPDATE_MODE || this.MainForm.Mode == BoFormMode.fm_UPDATE_MODE) return;

            if (string.IsNullOrEmpty(this.txtCliente.Value)) throw new Exception("Se necesita el código de cliente para generar documento");

            for (int row = 1; row < this.mtxDetalles.RowCount + 1; row++)
            {
                string codigoArticulo = ((EditText)this.colCodigoArticulo.Cells.Item(row).Specific).Value;
                double cantidad = Convert.ToDouble(((EditText)this.colCantidad.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                string lote = ((EditText)this.colLote.Cells.Item(row).Specific).Value;
                double precio = Convert.ToDouble(((EditText)this.colPrecio.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture); ;

                if (string.IsNullOrEmpty(codigoArticulo)) { throw new Exception(string.Format("Ingrese articulo, fila {0}", row)); }
                if (cantidad == 0) { throw new Exception(string.Format("Se necesita cantidad, fila {0}", row)); }
                if (precio == 0) { throw new Exception(string.Format("Se necesita precio, fila {0}", row)); }
            }

        }

        private void SBOApplication_ItemEvent(string FormUID, ref ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST && pVal.BeforeAction == false && FormUID.Contains("UDO_F_EMCON"))
                {
                    if (this.MainForm.Items.Count == 0) { return; }

                    string colUID = pVal.ColUID;
                    IChooseFromListEvent eventList = ((SAPbouiCOM.IChooseFromListEvent)(pVal));
                    string chooseFromList = eventList.ChooseFromListUID;

                    if (chooseFromList == "CFL_OCRD") { return; }

                    DataTable dt = eventList.SelectedObjects;
                    var val = dt.GetValue("ItemCode", 0);

                    Detalle detalle = new EntregaMercaderiaRepository().GetDetalle("ItemCode", val);
                    if (detalle != null)
                    {
                        if (colUID != this.colCodigoArticulo.UniqueID) { this.dataSourceDetalle.SetValue("U_ItemCode", pVal.Row - 1, detalle.CodigoArticulo); }
                        if (colUID != this.colDescripcion.UniqueID) { this.dataSourceDetalle.SetValue("U_ItemName", pVal.Row - 1, detalle.Descripcion); }
                        if (colUID != this.colCodigoBarra.UniqueID) { this.dataSourceDetalle.SetValue("U_Cod_Barras", pVal.Row - 1, detalle.CodigoBarra); }
                        return;
                    }
                }
            }
            catch
            {
                BubbleEvent = false;
                //AppContext
                //.SBOApplication
                //.StatusBar
                //.SetText(ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }

        }

        private void KeyDownBefore_MtxDetalles(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            switch (pVal.CharPressed)
            {
                case 33:
                    if (pVal.Modifiers == SAPbouiCOM.BoModifiersEnum.mt_CTRL)
                    {
                        //this.mtxDetalles.AddRow();
                        this.mtxDetalles.FlushToDataSource();
                        this.dataSourceDetalle.InsertRecord(this.dataSourceDetalle.Size);
                        this.dataSourceDetalle.Offset = this.dataSourceDetalle.Size - 1;
                        this.mtxDetalles.LoadFromDataSource();
                        this.mtxDetalles.SelectRow(this.dataSourceDetalle.Size, true, false);
                        BubbleEvent = false;
                    }

                    break;
                case 36:
                    this.mtxDetalles.DeleteRow(pVal.Row);
                    BubbleEvent = false;
                    break;
            }
        }

    }
}
