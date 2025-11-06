using System.Text;

namespace Dorlet.FireDS.Test
{
    public class PruebaHandlers
    {
        public delegate void FalloEnergiaSalidaEventHandler(object a, oGenericStruct obSupplyFaultOut);
        public event FalloEnergiaSalidaEventHandler FalloEnergiaSalida;

        public delegate void PanelResetEventHandler(object a, oGenericStruct obPanelReset);
        public event PanelResetEventHandler PanelReset;

        private const int MAX_HILOS = 4;
        private StringBuilder[] vZDescription = new StringBuilder[MAX_HILOS];

        public struct oGenericStruct
        {
            public ushort Panel;
            public byte Lazo;
            public byte SubSystem;
            public byte Address;
            public byte Channel;
            public byte Input;
            public byte Output;
            public byte Role;
            public byte Type;
            public ushort Zone;
            public byte MCP;
            public StringBuilder Fecha;
            public StringBuilder ZDescription;
            public StringBuilder Description;
        }

        public PruebaHandlers()
        {
        }

        public void Prueba()
        {
            oGenericStruct vFalloEnergiaSalida = new oGenericStruct();
            vFalloEnergiaSalida.Panel = 1;
            vFalloEnergiaSalida.ZDescription = vZDescription[1];

            oGenericStruct vPanelResetStruct = new oGenericStruct();
            vPanelResetStruct.Panel = 2;

            FalloEnergiaSalida?.Invoke(1, vFalloEnergiaSalida);
            PanelReset?.Invoke(2, vPanelResetStruct);
        }
    }
}
