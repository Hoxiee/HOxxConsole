using HOxxConsole.Commands;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class Physics2DCmd
        {
            #region Gravity

            [ConsoleCommand("phys2d.gravity", "Get 2D gravity")]
            public static string Gravity()
            {
                return $"2D Gravity X: {ValueStr(Physics.gravity.x)}, Y: {ValueStr(Physics.gravity.y)}";
            }
            
            [ConsoleCommand("phys2d.gravity", "Set 2D gravity", CommandCallLevel.Dev)]
            public static string Gravity(float x, float y)
            {
                var from = ValueStr(Physics2D.gravity.ToString());
                Physics2D.gravity = new Vector2(x, y);
                var to = ValueStr(Physics2D.gravity.ToString());

                return $"2D Gravity changed: {from} {CHANGE_ARROW} {to}";
            }

            #endregion

            #region Bounce Threshold

            [ConsoleCommand("phys2d.bounce_threshold", "Get bounce threshold")]
            public static string BounceThreshold()
            {
                return $"Velocity Threshold: {ValueStr(Physics2D.bounceThreshold)}";
            }

            [ConsoleCommand("phys2d.bounce_threshold", "Set bounce threshold", CommandCallLevel.Dev)]
            public static string BounceThreshold(float value)
            {
                var from = ValueStr(Physics2D.bounceThreshold);
                Physics2D.bounceThreshold = value;
                var to = ValueStr(Physics2D.bounceThreshold);

                return $"Velocity Threshold changed: {from} {CHANGE_ARROW} {to}";
            }

            #endregion

            #region Max Angular Correction
            
            [ConsoleCommand("phys2d.max_angular_correction", "Get max angular correction")]
            public static string MaxAngularCorrection()
            {
                return $"Max Angular Speed: {ValueStr(Physics2D.maxAngularCorrection)}";
            }
            
            [ConsoleCommand("phys2d.max_angular_correction", "Set max angular correction", CommandCallLevel.Dev)]
            public static string MaxAngularCorrection(float value)
            {
                var from = ValueStr(Physics2D.maxAngularCorrection);
                Physics2D.maxAngularCorrection = value;
                var to = ValueStr(Physics2D.maxAngularCorrection);
                
                return $"Max Angular Correction changed: {from} {CHANGE_ARROW} {to}";
            }

            #endregion

            #region Auto Simulation

            [ConsoleCommand("phys2d.auto_sim", "Get auto simulation flag")]
            public static string AutoSim()
            {
                return $"Auto Simulation: {ValueStr(Physics2D.simulationMode)}";
            }

            [ConsoleCommand("phys2d.auto_sim", "Set simulation mode", CommandCallLevel.Dev)]
            public static string AutoSim(SimulationMode2D mode)
            {
                var from = ValueStr(Physics2D.simulationMode.ToString());
                Physics2D.simulationMode = mode;
                var to = ValueStr(Physics2D.simulationMode.ToString());

                return $"Simulation Mode changed: {from} {CHANGE_ARROW} {to}";
            }

            #endregion
        }
    }
}