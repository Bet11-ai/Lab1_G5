using System;
using System.Collections.Generic;
using System.Text;
//using static Enumeradores;

namespace Lab1_G5.Utilitarios
{
    public partial class Respuesta<T>
    {

        public bool blnIndicadorTransaccion { get; set; } = true;
    public byte enuTipoMensaje { get; set; } = (byte)Enumeradores.eTipoMensaje.Informativo;
    public string strTituloRespuesta { get; set; } = "Transacción Exitosa";
    public string strMensajeRespuesta { get; set; } = "Transacción realizada correctamente";
    public string? strMetodoError { get; set; }
    public string? strClaseError { get; set; }
    public string? xCantidadItems { get; set; }
    public string? bfaltante { get; set; }
    public T? ValorRetorno { get; set; }

    public void lpValidacion(string? strMensaje = null)
    {
        blnIndicadorTransaccion = false;
        enuTipoMensaje = (byte)Enumeradores.eTipoMensaje.Validacion;

        if (string.IsNullOrEmpty(strMensaje))
        {
            strMensajeRespuesta = "Se presentó un error inesperado, favor comunicarlo al encargado";
        }
        else
        {
            strMensajeRespuesta = strMensaje;
        }
    }

    public void lpError(string? strMensaje = null)
    {
        blnIndicadorTransaccion = false;
        enuTipoMensaje = (byte)Enumeradores.eTipoMensaje.Error;

        if (string.IsNullOrEmpty(strMensaje))
        {
            strMensajeRespuesta = "Se presentó un error inesperado, favor comunicarlo al encargado";
        }
        else
        {
            strMensajeRespuesta = strMensaje;
        }
    }

}

public class Enumeradores
{
    public enum eTipoMensaje
    {
        Satisfactorio = 1,
        Informativo = 2,
        Validacion = 3,
        Error = 4
    }
}


}
