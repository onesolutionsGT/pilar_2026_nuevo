using AddonEntregaMercanciaCompras.Components;
using AddonEntregaMercanciaCompras.DataAccess;
using AddonEntregaMercanciaCompras.Models;
using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AddonEntregaMercanciaCompras.FormBehaviour
{
    public class SalidaBehaviour : SalidaComponents
    {

        public SalidaBehaviour()
        {
            setEvents();
            setEnableForm(true);
        }

        private void setEnableForm(bool enabled)
        {
            this.btnGuardar.Item.Enabled = enabled;
            this.txtCodCliente.Item.Enabled = enabled;
            this.txtCliente.Item.Enabled = enabled;
            this.txtComentarios.Item.Enabled = enabled;
            this.cmbTipoDocumento.Item.Enabled = enabled;
            this.mtxDetalles.Item.Enabled = enabled;
            this.btnCrearRegistro.Item.Enabled = enabled;
        }

        private void setEnableFormSinMatriz(bool enabled)
        {
            this.btnGuardar.Item.Enabled = enabled;
            this.txtCodCliente.Item.Enabled = enabled;
            this.txtCliente.Item.Enabled = enabled;
            this.txtComentarios.Item.Enabled = enabled;
            this.cmbTipoDocumento.Item.Enabled = enabled;
            this.btnCrearRegistro.Item.Enabled = enabled;
        }

        private void MenuEvent_Menus(ref MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                if (pVal.BeforeAction) return;

                string[] accciones = { "1282" }; //Eventos de Menu Superior
                string[] accciones2 = { "1290", "1288", "1289", "1291" }; //Eventos de Menu Superior

                if (accciones.Contains(pVal.MenuUID)) setEnableForm(true);
                //if (accciones.Contains(pVal.MenuUID))
                //{
                //    if (new EntregaMercaderiaRepository().ExisteTipoCambio(DateTime.Now) == 0)
                //    {
                //        string str = "Error: no existe tipo de cambio para la fecha: " + DateTime.Now.ToString("dd/MM/yyyy");
                //        AddonEntregaMercanciaCompras.AppContext.SBOApplication.StatusBar.SetText(str, BoMessageTime.bmt_Short);
                //        this.setEnableForm(false);
                //    }
                //    else
                //        this.setEnableForm(true);
                //}
                if (this.MainForm.Mode == BoFormMode.fm_OK_MODE)
                {
                    this.btnCrearRegistro.Item.Enabled = false;
                }
                if (this.btnEntrdaMercaderia != null && this.btnEntrdaMercaderia.Item != null)
                {
                    this.btnEntrdaMercaderia.Item.Visible = false;
                    this.btnEntrdaMercaderia.Item.Enabled = false;
                    //this.btnCrearRegistro.Item.Enabled = false;
                }
                if (this.txtNoEntradaMercaderia != null && !string.IsNullOrEmpty(this.txtNoEntradaMercaderia.Value) 
                    || !(accciones2.Contains(pVal.MenuUID)))
                    return;
                if (this.btnEntrdaMercaderia != null && this.btnEntrdaMercaderia.Item != null)
                {
                    this.btnEntrdaMercaderia.Item.Visible = true;
                    this.btnEntrdaMercaderia.Item.Enabled = true;
                    this.btnCrearRegistro.Item.Enabled = false;
                }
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

            AppContext
               .SBOApplication
               .FormDataEvent += new SAPbouiCOM._IApplicationEvents_FormDataEventEventHandler(FormData_events);

            this
              .mtxDetalles
              .KeyDownBefore += new SAPbouiCOM._IMatrixEvents_KeyDownBeforeEventHandler(KeyDownBefore_MtxDetalles);

            //this
            //   .btnGuardar
            //   .ClickBefore += new SAPbouiCOM._IButtonEvents_ClickBeforeEventHandler(ClickBefore_btnGuardar);

            this
              .btnEntrdaMercaderia
              .ClickAfter += new SAPbouiCOM._IButtonEvents_ClickAfterEventHandler(ClickAfter_btnEntradaMercaderia);

            this.btnCrearRegistro
                .ClickAfter += new SAPbouiCOM._IButtonEvents_ClickAfterEventHandler(ClickAfter_btnCrearRegistro);
        }

        string crearRegistroUdo()
        {
            string cliente = this.txtCodCliente.Value;
            string nombre = this.txtCliente.Value;
            string tipoDocumento = this.cmbTipoDocumento.Value;
            string comentarios = this.txtComentarios.Value;

            List<Detalle> detalles = new List<Detalle>();
            for (int row = 1; row < this.mtxDetalles.RowCount + 1; row++)
            {
                string codigoArticulo = ((EditText)this.colCodigoArticulo.Cells.Item(row).Specific).Value;
                double cantidad = Convert.ToDouble(((EditText)this.colCantidad.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                string lote = ((EditText)this.colLote.Cells.Item(row).Specific).Value;
                string fechaVenc = ((EditText)this.colFechaVencimiento.Cells.Item(row).Specific).Value;
                DateTime fechaVencimiento = DateTime.ParseExact(fechaVenc, "yyyyMMdd", CultureInfo.InvariantCulture);
                string almacen = ((EditText)this.colAlmacen.Cells.Item(row).Specific).Value;
                double precio = Convert.ToDouble(((EditText)this.colPrecio.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                string ubicacion = ((EditText)this.colUbicacion.Cells.Item(row).Specific).Value;
                string atributo = ((EditText)this.colAtributo.Cells.Item(row).Specific).Value;
                string descripcion = ((EditText)this.colDescripcion.Cells.Item(row).Specific).Value;
                double existencia = Convert.ToDouble(((EditText)this.colExistencia.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                string proveedor = ((EditText)this.colAtributo.Cells.Item(row).Specific).Value;
                string barras = ((EditText)this.colCodigoBarra.Cells.Item(row).Specific).Value;
                Detalle detalle = new Detalle()
                {
                    CodigoArticulo = codigoArticulo,
                    Cantidad = cantidad,
                    Lote = lote,
                    Almacen = almacen,
                    Precio = precio,
                    Ubicacion = ubicacion,
                    Atributo = atributo,
                    FechaVencimiento = fechaVencimiento,
                    Descripcion = descripcion,
                    CantidadXLote = existencia,
                    Proveedor = proveedor,
                    CodigoBarra = barras
                };
                detalles.Add(detalle);
            }
            SAPbobsCOM.Company oCompany = null;
            try
            {
                oCompany = AppContext.SBOCompany;

                SAPbobsCOM.GeneralService oGeneralService = null;
                SAPbobsCOM.GeneralData oGeneralData = null;
                SAPbobsCOM.GeneralDataParams oGeneralParams = null;
                SAPbobsCOM.CompanyService oCompanyService = null;
                SAPbobsCOM.GeneralDataCollection oGeneralChildren = null;
                SAPbobsCOM.GeneralData oChild = null;

                oCompanyService = oCompany.GetCompanyService();
                // Get GeneralService (oCmpSrv is the CompanyService)
                oGeneralService = oCompanyService.GetGeneralService("SMCON");
                // Create data for new row in main UDO
                oGeneralData = ((SAPbobsCOM.GeneralData)
                    (oGeneralService.GetDataInterface(
                        SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralData)));
                //data para la cabecera del udo
                oGeneralData.SetProperty("U_CardCode", cliente);
                oGeneralData.SetProperty("U_CardName", nombre);
                oGeneralData.SetProperty("U_Comentarios", comentarios);
                oGeneralData.SetProperty("U_Tipo_Doc", tipoDocumento);

                oGeneralChildren = oGeneralData.Child("SALIDA_DET");

                foreach (var detalle in detalles)
                {
                    oChild = oGeneralChildren.Add();
                    oChild.SetProperty("U_ItemCode", detalle.CodigoArticulo);
                    oChild.SetProperty("U_ItemName", detalle.Descripcion);
                    oChild.SetProperty("U_Quantity", detalle.Cantidad);
                    oChild.SetProperty("U_Lote", detalle.Lote);
                    oChild.SetProperty("U_Fecha_Vencimiento", detalle.FechaVencimiento);
                    oChild.SetProperty("U_Costo", detalle.Precio);
                    oChild.SetProperty("U_Cod_Proveedor", detalle.Proveedor);
                    if (detalle.CodigoBarra != null)
                    {
                        oChild.SetProperty("U_Cod_Barras", detalle.CodigoBarra);
                    }
                    oChild.SetProperty("U_OnHand", detalle.CantidadXLote);
                    oChild.SetProperty("U_Almacen", detalle.Almacen);
                    oChild.SetProperty("U_Ubicacion", detalle.Ubicacion);
                    oChild.SetProperty("U_Atributo1", detalle.Atributo);
                }

                oGeneralParams = oGeneralService.Add(oGeneralData);

                if (oGeneralParams != null)
                {
                    string newDocEntry = Convert.ToString(oGeneralParams.GetProperty("DocEntry"));
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oGeneralParams);
                    oGeneralParams = null;
                    if (oGeneralData != null)
                    {
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(oGeneralData);
                        oGeneralData = null;
                    }
                    if (oGeneralService != null)
                    {
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(oGeneralService);
                        oGeneralService = null;
                    }
                    if (oCompanyService != null)
                    {
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(oCompanyService);
                        oCompanyService = null;
                    }
                    return newDocEntry;
                }else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                return "";
            }
            
        }

        private void ClickAfter_btnCrearRegistro(object sboObject, SBOItemEventArg pVal)
        {
            this.MainForm.Freeze(true);
            string paso = "";
            string numeroEntrada = "";
            try
            {
                
                if (this.MainForm.Mode == BoFormMode.fm_OK_MODE &&
                    !btnCrearRegistro.Item.Enabled) return;
                Validaciones();
                if (AppContext.SBOCompany.InTransaction) { AppContext.SBOCompany.EndTransaction(BoWfTransOpt.wf_RollBack); }
                AppContext.SBOCompany.StartTransaction();
                paso = "despues de abrir transaccion";
                string DocEntry = crearRegistroUdo();
                paso = "despues de crear registro UDO";
                bool HasEM = new SalidaRepository().HasEM(DocEntry);
                if (!HasEM)
                {
                    string newDocNum = new EntregaMercaderiaRepository().GetDocNumUdo(DocEntry);
                    this.txtNoEntrada.Value = newDocNum;
                    paso = "antes de guardar entrega";
                    string tipoDocumento = this.cmbTipoDocumento.Value;
                    if (tipoDocumento == "SOLICITUD") {
                        numeroEntrada = GuardarEntrega();
                        paso = "entrada creada = " + numeroEntrada;
                        new SalidaRepository().Update(DocEntry, numeroEntrada);
                        if (AppContext.SBOCompany.InTransaction)
                        {
                            AppContext.SBOCompany.EndTransaction(BoWfTransOpt.wf_Commit);
                            this.MainForm.Mode = BoFormMode.fm_OK_MODE;
                        }
                        paso = "despues del commit";
                        this.btnCrearRegistro.Item.Enabled = false;
                        paso = "antes de deshabilitar todo";
                        this.txtNoEntradaMercaderia.Value = numeroEntrada;
                        this.mtxDetalles.FlushToDataSource();
                        AppContext
                        .SBOApplication
                        .StatusBar
                        .SetText("Proceso Finalizado. Entrada = " + numeroEntrada, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
                    }
                    else
                    {
                        if (AppContext.SBOCompany.InTransaction)
                        {
                            AppContext.SBOCompany.EndTransaction(BoWfTransOpt.wf_Commit);
                            paso = "antes de poner modo OK DVPROV";
                            this.MainForm.Mode = BoFormMode.fm_OK_MODE;
                        }
                    }
                }
                else
                {
                    paso = "EL UDO ya tiene registro sap";
                    if (AppContext.SBOCompany.InTransaction)
                    {
                        AppContext.SBOCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                    }
                }
            }
            catch (Exception ex)
            {
                if (AppContext.SBOCompany.InTransaction)
                {
                    AppContext.SBOCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                }
                AppContext
                  .SBOApplication
                  .StatusBar
                  .SetText(paso+", error al guardar consigna: "+ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                this.MainForm.Freeze(false);
            }
        }

        private void FormData_events(ref BusinessObjectInfo BusinessObjectInfo, out bool BubbleEvent)
        {
            BubbleEvent = false;
            //try
            //{
            //    if (BusinessObjectInfo.EventType == SAPbouiCOM.BoEventTypes.et_FORM_DATA_ADD && BusinessObjectInfo.FormTypeEx == SalidaComponents.FormID && BusinessObjectInfo.ActionSuccess == true)
            //    {
            //        System.Xml.XmlDocument xml = new System.Xml.XmlDocument();
            //        xml.LoadXml(BusinessObjectInfo.ObjectKey);
            //        string DocEntry = xml.GetElementsByTagName("DocEntry")[0].InnerText;
            //        bool HasEM = new SalidaRepository().HasEM(DocEntry);
            //        if (!HasEM)
            //        {
            //            string numeroEntrada = GuardarEntrega();
            //            new SalidaRepository().Update(DocEntry, numeroEntrada);
            //        }
            //    }

            //}
            //catch (Exception ex)
            //{
            //    AppContext
            //  .SBOApplication
            //  .StatusBar
            //  .SetText("[OS01] Ocurrio un error al crear entrada de mercancia: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            //}
        }

        //private void ClickBefore_btnGuardar(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
        //{
        //    //20251210 marvin solares
        //    //este codigo queda comentado para colocarlo en el botón nuevo
        //    this.MainForm.Freeze(true);
        //    BubbleEvent = true;
        //    try
        //    {
        //        if (this.MainForm.Mode == BoFormMode.fm_OK_MODE) return;
        //        Validaciones();
        //        //////GuardarEntrega();
        //    }
        //    catch (Exception ex)
        //    {
        //        AppContext
        //          .SBOApplication
        //          .StatusBar
        //          .SetText(ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
        //        BubbleEvent = false;
        //    }
        //    finally
        //    {
        //        this.MainForm.Freeze(false);
        //    }
        //}

        private void SBOApplication_ItemEvent(string FormUID, ref ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            string query = "";
            try
            {
                if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST && pVal.BeforeAction == false && FormUID.Contains("UDO_F_SMCON"))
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
                        if (colUID != this.colPrecio.UniqueID) 
                        {
                            query = @"select top 1 ""Price"" from ITM1 where ""PriceList"" = 9 and ""ItemCode""='"+val+"'";
                            Recordset recordset = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
                            recordset.DoQuery(query);
                            string costo = "";
                            if (recordset.RecordCount == 0)
                            {
                                costo = "0";
                            }
                            else
                            {
                                costo = Convert.ToString(recordset.Fields.Item("Price").Value);
                            }
                            AppContext
                                .SBOApplication
                                .StatusBar
                                .SetText(", query: " + query, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
                            Marshal.ReleaseComObject(recordset);
                            GC.Collect();
                            this.dataSourceDetalle.SetValue("U_Costo", pVal.Row - 1, costo); 
                        }
                        return;
                    }
                }
            }
            catch(Exception ex)
            {
                BubbleEvent = false;
                //AppContext
                //.SBOApplication
                //.StatusBar
                //.SetText(ex.Message+", query: " + query, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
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

        private void ClickAfter_btnEntradaMercaderia(object sboObject, SBOItemEventArg pVal)
        {
            this.MainForm.Freeze(true);
            try
            {
                if (string.IsNullOrEmpty(this.txtNoEntrada.Value)) throw new Exception("Se necesita No. Entrada para continuar");
                if (!string.IsNullOrEmpty(this.txtNoEntradaMercaderia.Value)) throw new Exception("La entrada de mercaderia ya se encuentra existente");

                string tipoDocumento = this.cmbTipoDocumento.Value;
                if (tipoDocumento == "SOLICITUD")
                {
                    string noEntradaMercancia = GuardarEntrega();

                    //int noEntradaMercancia = new EntregaMercaderiaRepository().GetBySalidaConsignacion(this.txtNoEntrada.Value);

                    new SalidaRepository().Update(this.txtNoEntrada.Value, noEntradaMercancia);
                    this.txtNoEntradaMercaderia.Value = noEntradaMercancia.ToString();
                }

                

                AppContext.SBOApplication.ActivateMenuItem("1304"); //Presiona Refrescar Formulario
            }
            catch (Exception ex)
            {
                AppContext
                  .SBOApplication
                  .StatusBar
                  .SetText("[OS02] Ocurrio un error al actualizar/crear entrada de mercancia: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                this.MainForm.Freeze(false);
            }
        }

        private void Validaciones()
        {


            if (this.MainForm.Mode == BoFormMode.fm_UPDATE_MODE) throw new Exception("No se permite actualizar entradas de consignación");

            if (string.IsNullOrEmpty(this.txtNoEntrada.Value)) throw new Exception("Se necesita No. Entrada para continuar");

            if (!string.IsNullOrEmpty(this.txtNoEntradaMercaderia.Value)) throw new Exception("No se puede volver a generar entrada de mercaderia");

            if (string.IsNullOrEmpty(this.txtCodCliente.Value)) throw new Exception("Se necesita el código de cliente para generar documento");


            for (int row = 1; row < this.mtxDetalles.RowCount + 1; row++)
            {
                string codigoArticulo = ((EditText)this.colCodigoArticulo.Cells.Item(row).Specific).Value;
                double cantidad = Convert.ToDouble(((EditText)this.colCantidad.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                string lote = ((EditText)this.colLote.Cells.Item(row).Specific).Value;
                string almacen = ((EditText)this.colAlmacen.Cells.Item(row).Specific).Value;
                double precio = Convert.ToDouble(((EditText)this.colPrecio.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                double existencia = Convert.ToDouble(((EditText)this.colExistencia.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                string ubicacion = ((EditText)this.colUbicacion.Cells.Item(row).Specific).Value;

                if (string.IsNullOrEmpty(codigoArticulo)) { throw new Exception(string.Format("Ingrese articulo, fila {0}", row)); }
                if (cantidad == 0) { throw new Exception(string.Format("Se necesita cantidad, fila {0}", row)); }
                if (precio == 0) { throw new Exception(string.Format("Se necesita precio, fila {0}", row)); }
                if (string.IsNullOrEmpty(almacen)) { throw new Exception(string.Format("Se necesita almacen, fila {0}", row)); }
                if (string.IsNullOrEmpty(ubicacion)) { throw new Exception(string.Format("Se necesita ubciacion del almacen, fila {0}", row)); }
                if (existencia <= 0) { throw new Exception(string.Format("Exitencia no puede ser cero, fila {0}", row)); }
                if (cantidad > existencia) { throw new Exception(string.Format("La cantidad no puede sobrepasar la existencia, fila {0}", row)); }
            }
        }

        private string GuardarEntrega()
        {
            string cliente = this.txtCodCliente.Value;

            List<Detalle> detalles = new List<Detalle>();
            for (int row = 1; row < this.mtxDetalles.RowCount + 1; row++)
            {
                string codigoArticulo = ((EditText)this.colCodigoArticulo.Cells.Item(row).Specific).Value;
                double cantidad = Convert.ToDouble(((EditText)this.colCantidad.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                string lote = ((EditText)this.colLote.Cells.Item(row).Specific).Value;
                string fechaVenc = ((EditText)this.colFechaVencimiento.Cells.Item(row).Specific).Value;
                DateTime fechaVencimiento = DateTime.ParseExact(fechaVenc, "yyyyMMdd", CultureInfo.InvariantCulture);
                string almacen = ((EditText)this.colAlmacen.Cells.Item(row).Specific).Value;
                double precio = Convert.ToDouble(((EditText)this.colPrecio.Cells.Item(row).Specific).Value, CultureInfo.InvariantCulture);
                string ubicacion = ((EditText)this.colUbicacion.Cells.Item(row).Specific).Value;
                string atributo = ((EditText)this.colAtributo.Cells.Item(row).Specific).Value;

                Detalle detalle = new Detalle()
                {
                    CodigoArticulo = codigoArticulo,
                    Cantidad = cantidad,
                    Lote = lote,
                    Almacen = almacen,
                    Precio = precio,
                    Ubicacion = ubicacion,
                    Atributo = atributo,
                    FechaVencimiento = fechaVencimiento
                };
                detalles.Add(detalle);
            }

            string noEntradaMercancia = new EntregaMercaderiaRepository().Add(cliente, detalles, this.txtNoEntrada.Value);
            //this.txtNoEntradaMercaderia.Value = noEntradaMercancia;
            return noEntradaMercancia;
        }
    }
}
