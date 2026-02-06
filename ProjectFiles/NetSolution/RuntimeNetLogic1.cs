#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.NetLogic;
using FTOptix.DataLogger;
using FTOptix.Store;
using FTOptix.ODBCStore;
using FTOptix.SerialPort;
using FTOptix.System;
using FTOptix.EventLogger;
using FTOptix.WebUI;
using FTOptix.OPCUAClient;
#endregion

public class RuntimeNetLogic1 : BaseNetLogic
{
    private double temp;
    private double pres;
    private double fluj;
    private bool enable;
    private double arg;
    private PeriodicTask periodicTask;
    private Random random = new Random();

    public override void Start()
    {
        arg = 0.0;
        periodicTask = new PeriodicTask(simulacion, 250, LogicObject);
        periodicTask.Start();
    }

    public override void Stop()
    {
        if (periodicTask != null)
        {
            periodicTask.Dispose();
            periodicTask = null;
        }
    }

    public void simulacion()
    {
        enable = LogicObject.GetVariable("RunN").Value;
        if (enable)
        {
            arg = +0.5;

            // Generando números aleatorios en los rangos solicitados
            var random1 = random.NextDouble() * 100;    // De 0 a 100
            var random2 = random.NextDouble() * 1000 + 1000;  // De 1000 a 2000
            var random3 = random.NextDouble() * 50;    // De 0 a 50

            LogicObject.GetVariable("TemperaturaN").Value = (float)random1;
            LogicObject.GetVariable("PresionN").Value = (float)random2;
            LogicObject.GetVariable("FlujoN").Value = (float)random3;
        }
    }
}
