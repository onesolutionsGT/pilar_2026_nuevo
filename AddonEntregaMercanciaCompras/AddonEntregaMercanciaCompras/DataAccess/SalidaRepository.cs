using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AddonEntregaMercanciaCompras.DataAccess
{
    public class SalidaRepository
    {

        public  void Update(string docEntry, string entradaMercaderia)
        {
            string query = string.Format("update \"@SALIDA_ENC\" set \"U_DocSAP\" = '{0}' WHERE \"DocEntry\" = '{1}' ", entradaMercaderia, docEntry);
            Recordset recordset = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
            recordset.DoQuery(query);

            Marshal.ReleaseComObject(recordset);
            GC.Collect();
        }

        public bool HasEM(string docEntry)
        {
            bool resp = true;
            string query = string.Format("select * from \"@SALIDA_ENC\" WHERE \"DocEntry\" = '{0}' and \"U_DocSAP\" is not null ", docEntry);
            Recordset recordset = AppContext.SBOCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
            recordset.DoQuery(query);

            resp = recordset.RecordCount != 0; 

            Marshal.ReleaseComObject(recordset);
            GC.Collect();
            return resp;
        }
    }
}
