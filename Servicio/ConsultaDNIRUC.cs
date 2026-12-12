using ConsultaDNIRUC.Conexion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using RestSharp;
using ConsultaDNIRUC.Servicio;

namespace ConsultaDNIRUC.Servicio
{
    public class ConsultaDNIRUC
    {
        public void consultar(string formUID)
        {

            Api consultaApi = new Api();

            string dni = "";

            try
            {
                dynamic respuesta = consultaApi.Get(
                    "https://api.apis.net.pe/v1/dni?numero=74367485");

                string nombreCompleto =
                    Convert.ToString(respuesta.nombres) + " " +
                    Convert.ToString(respuesta.apellidoPaterno) + " " +
                    Convert.ToString(respuesta.apellidoMaterno);

                SAPbouiCOM.Form formulario =
                    Conex.SBOApplication.Forms.Item(formUID);

                SAPbouiCOM.EditText campoNombre =
                    (SAPbouiCOM.EditText)formulario.Items.Item("7").Specific;

                campoNombre.Value = nombreCompleto.Trim();
            }
            catch (Exception ex)
            {
                Conex.SBOApplication.StatusBar.SetText(
                    "Error al consultar el DNI: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Medium,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
        }


    }
}
