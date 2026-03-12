using AddonEntregaMercanciaCompras.Models;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AddonEntregaMercanciaCompras.DataAccess
{
    public class EntregaMercaderiaRepository
    {
        public int GetBySalidaConsignacion(string salidaConsignacion)
        {
            int docEntry = 0;

            string query = string.Format("select \"DocEntry\" from \"OPDN\" where \"U_EMCON\" = '{0}' ", salidaConsignacion);
            Recordset recordset = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
            recordset.DoQuery(query);

            if (recordset.RecordCount == 0)
            {
                throw new Exception("No se encontro entrada de mercaderia asociado a salida de consignación");
            }
            else
            {
                docEntry = recordset.Fields.Item("DocEntry").Value;
            }

            Marshal.ReleaseComObject(recordset);
            GC.Collect();
            return docEntry;
        }

        public string GetDocNumUdo(string docEntry)
        {
            string docNum = "0";

            string query = string.Format("select \"DocNum\" from \"@SALIDA_ENC\" where \"DocEntry\" = '{0}' ", docEntry);
            Recordset recordset = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
            recordset.DoQuery(query);

            if (recordset.RecordCount == 0)
            {
                throw new Exception("No se encontro entrada de mercaderia asociado a salida de consignación");
            }
            else
            {
                docNum = Convert.ToString(recordset.Fields.Item("DocNum").Value);
            }

            Marshal.ReleaseComObject(recordset);
            GC.Collect();
            return docNum;
        }

        public string Add(string cliente, List<Detalle> detalles, string salidaConsignacion)
        {

            string key;
            Documents document = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);
            Items item = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.oItems);

            document.Series = 100;
            document.DocDate = new DateTime();
            document.CardCode = cliente;
            document.UserFields.Fields.Item("U_Consignacion").Value = "SI";
            document.UserFields.Fields.Item("U_EMCON").Value = salidaConsignacion;

            foreach (Detalle detalle in detalles)
            {
                item.GetByKey(detalle.CodigoArticulo);
                double cantidadXlote = item.PurchaseItemsPerUnit;
                string unidadMedida = item.SalesUnit;

                document.Lines.ItemCode = detalle.CodigoArticulo;
                document.Lines.Quantity = detalle.Cantidad;
                document.Lines.PriceAfterVAT = detalle.Precio;
                document.Lines.MeasureUnit = unidadMedida;
                document.Lines.WarehouseCode = detalle.Almacen;
                if (item.ManageBatchNumbers == BoYesNoEnum.tYES)
                {
                    if (string.IsNullOrEmpty(detalle.Lote)) { throw new Exception("El articulo esta gestionado por lotes"); }

                    document.Lines.BatchNumbers.BatchNumber = detalle.Lote;
                    document.Lines.BatchNumbers.Quantity = detalle.Cantidad;
                    document.Lines.BatchNumbers.ExpiryDate = detalle.FechaVencimiento;
                    document.Lines.BatchNumbers.ManufacturerSerialNumber = detalle.Atributo;
                    document.Lines.BatchNumbers.Add();
                    document.Lines.BinAllocations.BinAbsEntry = GetUbicacion(detalle.Almacen, detalle.Ubicacion);
                    document.Lines.BinAllocations.SerialAndBatchNumbersBaseLine = 0;
                    document.Lines.BinAllocations.Quantity = detalle.Cantidad;
                    document.Lines.BinAllocations.Add();
                }
                document.Lines.Add();
            }

            int result = document.Add();
            if (result != 0) { throw new Exception(AppContext.SBOError); }
            AppContext.SBOCompany.GetNewObjectCode(out key);

            return key;
        }

        public Detalle GetDetalle(string Campo, string Valor)
        {
            Detalle detalle = new Detalle();
            string query = string.Format("SELECT \"ItemCode\",\"ItemName\",\"CodeBars\", \"NumInBuy\"  FROM \"OITM\" WHERE \"{0}\" = '{1}' ", Campo, Valor);


            Recordset recordset = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
            recordset.DoQuery(query);

            if (recordset.RecordCount == 0) { return null; }

            detalle.CodigoArticulo = recordset.Fields.Item("ItemCode").Value;
            detalle.Descripcion = recordset.Fields.Item("ItemName").Value;
            detalle.CodigoBarra = recordset.Fields.Item("CodeBars").Value;
            detalle.CantidadXLote = recordset.Fields.Item("NumInBuy").Value;

            System.Runtime.InteropServices.Marshal.ReleaseComObject(recordset);
            recordset = null;
            GC.Collect();


            return detalle;
        }

        public int GetUbicacion(string Almacen, string Ubicacion)
        {

            string query = string.Format("SELECT \"AbsEntry\" FROM OBIN  WHERE \"BinCode\" = '{0}' AND \"WhsCode\" = '{1}' ", Ubicacion, Almacen);


            Recordset recordset = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
            recordset.DoQuery(query);

            if (recordset.RecordCount == 0) { throw new Exception(string.Format("No se encontro la ubicacion \"{0}\" para el almacen \"{1}\" ", Ubicacion, Almacen)); }

            int value = recordset.Fields.Item("AbsEntry").Value;

            System.Runtime.InteropServices.Marshal.ReleaseComObject(recordset);
            recordset = null;
            GC.Collect();


            return value;
        }

    }
}
