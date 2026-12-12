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
            try
            {
                if (string.IsNullOrWhiteSpace(formUID))
                {
                    Conex.SBOApplication.StatusBar.SetText(
                        "No se pudo identificar el formulario.",
                        SAPbouiCOM.BoMessageTime.bmt_Medium,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                    return;
                }

                SAPbouiCOM.Form formulario = Conex.SBOApplication.Forms.Item(formUID);
                SAPbouiCOM.EditText campoNombre =
                    (SAPbouiCOM.EditText)formulario.Items.Item("7").Specific;
                SAPbouiCOM.EditText campoDocumento =
                    (SAPbouiCOM.EditText)formulario.Items.Item("41").Specific;

                string doc = campoDocumento.Value.Trim();
                bool esNumero = doc.All(char.IsDigit);

                if (!esNumero || (doc.Length != 8 && doc.Length != 11))
                {
                    campoDocumento.Value = string.Empty;
                    campoNombre.Value = string.Empty;
                    Conex.SBOApplication.StatusBar.SetText(
                        "Es necesario ingresar un número válido: 8 dígitos para DNI o 11 para RUC.",
                        SAPbouiCOM.BoMessageTime.bmt_Medium,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                    return;
                }

                Api consultaApi = new Api();
                string url = doc.Length == 8
                    ? "https://api.apis.net.pe/v1/dni?numero=" + doc
                    : "https://api.apis.net.pe/v1/ruc?numero=" + doc;
                dynamic respuesta = consultaApi.Get(url);

                string nombreCompleto = doc.Length == 8
                    ? Convert.ToString(respuesta.nombres) + " " +
                      Convert.ToString(respuesta.apellidoPaterno) + " " +
                      Convert.ToString(respuesta.apellidoMaterno)
                    : Convert.ToString(respuesta.nombre);

                campoNombre.Value = nombreCompleto.Trim();

            }
            catch (Exception ex)
            {
                Conex.SBOApplication.StatusBar.SetText(
                    "Error al consultar el documento: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Medium,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
        }


    }
}
