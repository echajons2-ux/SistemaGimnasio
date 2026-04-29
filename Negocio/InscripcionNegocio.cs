using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidad;

namespace Negocio
{
    public class InscripcionNegocio
    {
        InscripcionDatos gimnacioDatos = new InscripcionDatos();

        /*---------------Consultar---------------*/
        public List<InscripcionEntidad> MtdConsultarInscripcion()
        {
            return gimnacioDatos.MtdConsultarInscripciones();
        }

        /*---------------Agregar---------------*/
        /*  ----- AGREGAR ----- */

        public bool MtdAgregarInscripcion(InscripcionEntidad planilla)
        {
            return gimnacioDatos.MtdAgregarInscripcion(planilla);
        }

    }
}
