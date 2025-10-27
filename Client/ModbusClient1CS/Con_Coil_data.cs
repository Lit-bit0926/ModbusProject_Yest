using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ModbusClientCS
{
    public class Con_Coil_data
    {
        public int id {  get; set; }
        public bool stop { get; set; }
        public bool valve_dry_pump { get; set; }
        public bool valve_O3 { get; set; }
        public bool valve_N2 { get; set; }
        public bool valve_ZrO2 { get; set; }
        public bool valve_HfO2 { get; set; }
        public bool valve_H2O2 { get; set; }
        public bool valve_TMA { get; set; }


        public Con_Coil_data() { }

        public Con_Coil_data(int _id , int data)
        {
            id = _id;
            stop = (data & (1 << 0)) != 0;
            valve_dry_pump = (data & (1 << 1)) != 0;
            valve_O3 = (data & (1 << 2)) != 0;
            valve_N2 = (data & (1 << 3)) != 0;
            valve_ZrO2 = (data & (1 << 4)) != 0;
            valve_HfO2 = (data & (1 << 5)) != 0;
            valve_H2O2 = (data & (1 << 6)) != 0;
            valve_TMA = (data & (1 << 7)) != 0;
        }

        public void UpdateData(int data, int check)
        {
            switch (check)
            {
                case 0: stop = (data & (1 << 0)) != 0; break;
                case 1: valve_dry_pump = (data & (1 << 1)) != 0; break;
                case 2: valve_O3 = (data & (1 << 2)) != 0; break;
                case 3: valve_N2 = (data & (1 << 3)) != 0; break;
                case 4: valve_ZrO2 = (data & (1 << 4)) != 0; break;
                case 5: valve_HfO2 = (data & (1 << 5)) != 0; break;
                case 6: valve_H2O2 = (data & (1 << 6)) != 0; break;
                case 7: valve_TMA = (data & (1 << 7)) != 0; break;
            }
        }

    }
}
