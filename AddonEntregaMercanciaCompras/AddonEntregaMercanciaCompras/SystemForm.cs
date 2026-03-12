using AddonEntregaMercanciaCompras.FormBehaviour;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AddonEntregaMercanciaCompras
{
    public class SystemForm
    {
        private string IdMainMenu = "UDO_F_EMCON";


        private EntradaBehaviour MercaderiaForm;
        private SalidaBehaviour SalidaMercaderiaForm;

        public SystemForm()
        {
            try
            {
                AppContext.SetApplication();

                AppContext
                   .SBOApplication
                   .StatusBar
                   .SetText("Iniciando Add-on de Mercaderias...", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);

                setMenuItems();
                setEvents();
                setFilters();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al inicial el Add-on", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Environment.Exit(0);
            }
        }



        private void setMenuItems()
        {

        }

        private void setFilters()
        {
            SAPbouiCOM.EventFilter eventFilter;
            SAPbouiCOM.EventFilters eventFilters = new SAPbouiCOM.EventFilters();

            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_KEY_DOWN);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_VISIBLE);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_COMBO_SELECT);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_LOST_FOCUS);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_GOT_FOCUS);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_ADD);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_UPDATE);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_DELETE);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_LOAD);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_MENU_CLICK);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_CLICK);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_DOUBLE_CLICK);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_DATASOURCE_LOAD);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_VALIDATE);
            eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_ACTIVATE);
            //eventFilter = eventFilters.Add(SAPbouiCOM.BoEventTypes.et_ALL_EVENTS);

            eventFilter.AddEx("UDO_FT_EMCON");
            eventFilter.AddEx("UDO_FT_SMCON");
            AppContext.SBOApplication.SetFilter(eventFilters);
        }

        private void setEvents()
        {
            AppContext
                .SBOApplication
                .MenuEvent += new SAPbouiCOM._IApplicationEvents_MenuEventEventHandler(SBOApp_MenuEvent);

            AppContext
                .SBOApplication
                .AppEvent += new SAPbouiCOM._IApplicationEvents_AppEventEventHandler(SBO_Application_AppEvent);

            AppContext
                .SBOApplication
                .ItemEvent += new SAPbouiCOM._IApplicationEvents_ItemEventEventHandler(ItemEvent_MainForm);
        }

        private void ItemEvent_MainForm(string FormUID, ref ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                if ((pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_VISIBLE) && FormUID.Contains(IdMainMenu) && pVal.BeforeAction == false)
                {
                    AppContext.ActivateFormIsOpen("UDO_FT_EMCON");
                    SAPbouiCOM.Form form = AppContext.SBOApplication.Forms.ActiveForm;
                    if (form.Items.Count > 0)
                    {
                        MercaderiaForm = new EntradaBehaviour();
                    }
                }

                if ((pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_VISIBLE) && FormUID.Contains("UDO_F_SMCON") && pVal.BeforeAction == false)
                {
                    AppContext.ActivateFormIsOpen("UDO_FT_SMCON");
                    SAPbouiCOM.Form form = AppContext.SBOApplication.Forms.ActiveForm;
                    if (form.Items.Count > 0)
                    {
                        SalidaMercaderiaForm = new SalidaBehaviour();
                    }
                }

                if ((pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_CLOSE) && FormUID.Contains(IdMainMenu) && pVal.BeforeAction == false)
                {
                    SalidaMercaderiaForm = null;
                    MercaderiaForm = null;
                    GC.Collect();
                }

            }
            catch (Exception ex)
            {
                AppContext
                 .SBOApplication
                 .StatusBar
                 .SetText(ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                BubbleEvent = false;
            }
        }

        private void SBO_Application_AppEvent(SAPbouiCOM.BoAppEventTypes EventType)
        {
            if (EventType == SAPbouiCOM.BoAppEventTypes.aet_ServerTerminition || EventType == SAPbouiCOM.BoAppEventTypes.aet_ShutDown)
            {
                AppContext
                   .SBOApplication
                   .StatusBar
                   .SetText("Finalizando Add-on de Mercaderias", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);

                System.Windows.Forms.Application.Exit();
            }
        }



        private void SBOApp_MenuEvent(ref MenuEvent pVal, out bool BubbleEvent)
        {

            try
            {
                if (!pVal.BeforeAction)
                {
                    switch (pVal.MenuUID)
                    {
                        case "EMCON":
                            if (MercaderiaForm == null) MercaderiaForm = new EntradaBehaviour();
                            break;
                        case "ESCON":
                            if (SalidaMercaderiaForm == null) SalidaMercaderiaForm = new SalidaBehaviour();
                            break;
                    }
                }

            }
            catch (Exception ex)
            {
                AppContext
                    .SBOApplication
                    .StatusBar
                    .SetText(ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            BubbleEvent = true;
        }


    }

}
