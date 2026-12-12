using ConsultaDNIRUC.Conexion;
using ConsultaDNIRUC.Servicio;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsultaDNIRUC.Validaciones
{
    class Validaciones
    {
        private SAPbouiCOM.Form oForms;

        public Validaciones()
        {
            Conex.Open();
            Conex.SBOApplication.ItemEvent += new SAPbouiCOM._IApplicationEvents_ItemEventEventHandler(SBO_Application_ItemEvent);
            Conex.SBOApplication.AppEvent += new SAPbouiCOM._IApplicationEvents_AppEventEventHandler(SBO_Application_AppEvent);
        }

        private void SBO_Application_AppEvent(SAPbouiCOM.BoAppEventTypes EventType)
        {
            if (EventType == SAPbouiCOM.BoAppEventTypes.aet_ShutDown)
                System.Windows.Forms.Application.ExitThread();
        }

        public void SBO_Application_ItemEvent(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;


            try
            {
                if (pVal.FormTypeEx == "134" && pVal.EventType == BoEventTypes.et_FORM_LOAD && pVal.BeforeAction == false)
                {
                    oForms = Conex.SBOApplication.Forms.Item(FormUID);
                    Item oItem;
                    Item cancelar = oForms.Items.Item("41");

                    SAPbouiCOM.Button oButton;
                    oItem = oForms.Items.Add("btnValidar", BoFormItemTypes.it_BUTTON);
                    oButton = oItem.Specific;

                    //Propiedades de botton

                    oButton.Caption = "Validar";
                    oItem.Left = cancelar.Left + cancelar.Width + 8;
                    oItem.Top = cancelar.Top;
                    oItem.Width = 80;
                    oItem.Height = cancelar.Height;
                    oItem.AffectsFormMode = false;

                }
                else
                
                    if (pVal.FormTypeEx == "134" && pVal.EventType == BoEventTypes.et_ITEM_PRESSED && pVal.ItemUID == "btnValidar" && pVal.ActionSuccess)
                    {

                        //Conex.SBOApplication.MessageBox("Accion de boton validar");
                        new Servicio.ConsultaDNIRUC().consultar(FormUID);
                    }
                

            }
            catch (Exception ex)
            {
                Conex.SBOApplication.StatusBar.SetText("Error de sdk" + ex.ToString(), BoMessageTime.bmt_Medium, BoStatusBarMessageType.smt_Error);
            }

        }
    }
}
