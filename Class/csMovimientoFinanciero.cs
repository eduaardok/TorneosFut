using Guna.UI2.WinForms.Suite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TorneosFut.Class;

namespace TorneosFut
{
    class csMovimientoFinanciero
    {
        csConexion conexion;
        public csMovimientoFinanciero(string u, string c)
        {
            conexion = new csConexion(u, c);
        }
        private int _idTorneo;
        private string _tipoMovimiento;
        private decimal _monto;
        private string _categoria;
        private DateTime _fechaPago;
        private string _descripcion;
        private decimal _dineroDisponible;
        public int IDTorneo
        {
            get => _idTorneo;
            set => _idTorneo = value;
        }
        public string TipoMovimiento
        {
            get => _tipoMovimiento;
            set => _tipoMovimiento = value;
        }
        public decimal Monto
        {
            get => _monto;
            set => _monto = value;
        }
        public string Categoria
        {
            get => _categoria;
            set => _categoria = value;
        }
        public DateTime FechaPago
        {
            get => _fechaPago;
            set => _fechaPago = value;
        }
        public string Descripcion
        {
            get => _descripcion;
            set => _descripcion = value;
        }
        public decimal DineroDisponible
        {
            get => _dineroDisponible;
            set => _dineroDisponible = value;
        }
        public DataTable ListaMovimiento(int id)
        {
            if (id > 0)
            {
                DataTable dt = conexion.ListDGV($"select * from MovimientoFinanciero where IDTorneo = {id}");
                return dt;
            }
            DataTable dts = conexion.ListDGV("select * from MovimientoFinanciero");
            return dts;
        }
        public DataTable ListaMovimientoE(int id)
        {
            if (id > 0)
            {
                DataTable dt = conexion.ListDGV($"select * from InscripcionEquipo where IDTorneo = {id}");
                return dt;
            }
            DataTable dts = conexion.ListDGV("select * from InscripcionEquipo");
            return dts;
        }
        public DataTable ListaMovimientoA(int id) 
        {
            DataTable dt = conexion.ListDGV("select * from TernaArbitral");
            return dt;
        }
        public DataTable ListaMovimientoP(int id)
        {
            if (id > 0)
            {
                DataTable dt = conexion.ListDGV($"select Pt.IDPatrocinador, Pt.IDTorneo, NombreEmpresa, Pt.TipoPatrocinio, Pt.PrecioPatrocinio, Pt.Estado from Patrocinador P\r\ninner join\r\n(select IDPatrocinador, IDTorneo, TipoPatrocinio, PrecioPatrocinio, Estado from Patrocinador_Torneo) Pt on P.IDPatrocinador = Pt.IDPatrocinador where Pt.IDTorneo ={id}");
                return dt;
            }
            DataTable dts = conexion.ListDGV("select Pt.IDPatrocinador, Pt.IDTorneo, NombreEmpresa, Pt.TipoPatrocinio, Pt.PrecioPatrocinio, Pt.Estado from Patrocinador P\r\ninner join\r\n(select IDPatrocinador, IDTorneo, TipoPatrocinio, PrecioPatrocinio, Estado from Patrocinador_Torneo) Pt on P.IDPatrocinador = Pt.IDPatrocinador ");
            return dts;
        }
        private bool RegistrarMovimiento(string categoria, decimal dineroActual)
        {
            XElement movimientos = new XElement("MovimientosFinancieros",
                new XElement("MovimientoFinanciero",
                    new XElement("IDTorneo", IDTorneo),
                    new XElement("TipoMovimiento", "Ingreso"),
                    new XElement("Monto", Monto.ToString("N2").Trim()),
                    new XElement("Categoria", categoria),
                    new XElement("Fecha", DateTime.Now.ToString("yyyy-MM-dd")),
                    new XElement("Descripcion", Descripcion),
                    new XElement("DineroDisponible", dineroActual.ToString("F2").Trim())));
            return conexion.Consulta("exec spRegistraMovimientoFinanciero @cadenaa;", new SqlParameter("@cadenaa", movimientos.ToString()));
        }
        public bool AgregarMovimientoInscripcion(int iDTorneo, decimal monto, string descripcion)
        {
            DataTable torneo = conexion.ListDGV($"SELECT TOP 1 DineroDisponible FROM MovimientoFinanciero ORDER BY Fecha DESC, IDMovimiento DESC");
            DineroDisponible = decimal.Parse(torneo.Rows[0]["DineroDisponible"].ToString());
            decimal DineroActual = DineroDisponible + monto;
            IDTorneo = iDTorneo;
            Monto = monto;
            Descripcion = descripcion;
            return RegistrarMovimiento("Inscripción", DineroActual);
        }
        public bool AgregarMovimientoPatro(int iDTorneo, string IDPatrocinador, string descripcion)
        {
            DataTable torneo = conexion.ListDGV($"SELECT TOP 1 DineroDisponible \r\nFROM MovimientoFinanciero \r\nORDER BY Fecha DESC, IDMovimiento DESC;;");
            DineroDisponible = decimal.Parse(torneo.Rows[0]["DineroDisponible"].ToString());

            DataTable patro_torneo = conexion.ListDGV("select PrecioPatrocinio from Patrocinador_Torneo where IDPatrocinador = @idPatrocinador and IDTorneo = @idTorneo",
                new SqlParameter("@idPatrocinador", IDPatrocinador), new SqlParameter("@idTorneo", iDTorneo));
            Monto = decimal.Parse(patro_torneo.Rows[0]["PrecioPatrocinio"].ToString());
            decimal DineroActual = DineroDisponible + Monto;
            IDTorneo = iDTorneo;
            Descripcion = descripcion;
            return RegistrarMovimiento("Patrocinio", DineroActual);
        }
    }
}
