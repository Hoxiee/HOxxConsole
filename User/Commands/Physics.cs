using HOxxConsole.Commands;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class PhysicsCmd
        {
            #region Gravity
            
            [ConsoleCommand("phys.gravity", "Set gravity vector", CommandCallLevel.Dev)]
            public static string Gravity(float? x = null, float? y = null, float? z = null)
            {
                if (!x.HasValue && !y.HasValue && !z.HasValue)
                {
                    return $"Gravity X: {ValueStr(Physics.gravity.x)}, Y: {ValueStr(Physics.gravity.y)}, Z: {ValueStr(Physics.gravity.z)}";
                }
                
                var from = ValueStr(Physics.gravity.ToString());
                Physics.gravity = new Vector3(x ?? Physics.gravity.x, y ?? Physics.gravity.y, z ?? Physics.gravity.z);
                var to = ValueStr(Physics.gravity.ToString());
                
                return $"Gravity changed: {from} {CHANGE_ARROW} {to}";
            }
            
            #endregion
            
            #region Contact Offset
            
            [ConsoleCommand("phys.contact_offset", "Get default contact offset")]
            public static string ContactOffset()
            {
                return $"Contact Offset: {ValueStr(Physics.defaultContactOffset)}";
            }
            
            [ConsoleCommand("phys.contact_offset", "Set default contact offset", CommandCallLevel.Dev)]
            public static string ContactOffset(float value)
            {
                var from = ValueStr(Physics.defaultContactOffset);
                Physics.defaultContactOffset = value;
                var to = ValueStr(Physics.defaultContactOffset);
                
                return $"Contact Offset changed: {from} {CHANGE_ARROW} {to}";
            }
            
            #endregion
            
            #region Bounce Threshold
            
            [ConsoleCommand("phys.bounce_threshold", "Get bounce threshold")]
            public static string BounceThreshold()
            {
                return $"Bounce Threshold: {ValueStr(Physics.bounceThreshold)}";
            }
            
            [ConsoleCommand("phys.bounce_threshold", "Set bounce threshold", CommandCallLevel.Dev)]
            public static string BounceThreshold(float value)
            {
                var from = ValueStr(Physics.bounceThreshold);
                Physics.bounceThreshold = value;
                var to = ValueStr(Physics.bounceThreshold);
                
                return $"Bounce Threshold changed: {from} {CHANGE_ARROW} {to}";
            }
            
            #endregion
            
            #region Sleep Threshold

            [ConsoleCommand("phys.sleep_threshold", "Get sleep threshold")]
            public static string SleepThreshold()
            {
                return $"Sleep Threshold: {ValueStr(Physics.sleepThreshold)}";
            }

            [ConsoleCommand("phys.sleep_threshold", "Set sleep threshold", CommandCallLevel.Dev)]
            public static string SleepThreshold(float value)
            {
                var from = ValueStr(Physics.sleepThreshold);
                Physics.sleepThreshold = value;
                var to = ValueStr(Physics.sleepThreshold);
                
                return $"Sleep Threshold changed: {from} {CHANGE_ARROW} {to}";
            }

            #endregion
            
            #region Solver Iterations

            [ConsoleCommand("phys.solver_iterations", "Get default solver iterations")]
            public static string SolverIterations()
            {
                return $"Solver Iterations: {ValueStr(Physics.defaultSolverIterations)}";
            }

            [ConsoleCommand("phys.solver_iterations", "Set default solver iterations", CommandCallLevel.Dev)]
            public static string SolverIterations(int value)
            {
                var from = ValueStr(Physics.defaultSolverIterations);
                Physics.defaultSolverIterations = value;
                var to = ValueStr(Physics.defaultSolverIterations);
                
                return $"Solver Iterations changed: {from} {CHANGE_ARROW} {to}";
            }

            [ConsoleCommand("phys.solver_velocity_iterations", "Get solver velocity iterations")]
            public static string VelocityIterations()
            {
                return $"Solver Velocity Iterations: {ValueStr(Physics.defaultSolverVelocityIterations)}";
            }

            [ConsoleCommand("phys.solver_velocity_iterations", "Set solver velocity iterations", CommandCallLevel.Dev)]
            public static string VelocityIterations(int value)
            {
                var from = ValueStr(Physics.defaultSolverVelocityIterations);
                Physics.defaultSolverVelocityIterations = value;
                var to = ValueStr(Physics.defaultSolverVelocityIterations);
                
                return $"Solver Velocity Iterations changed: {from} {CHANGE_ARROW} {to}";
            }

            #endregion
            
            #region Queries Settings

            [ConsoleCommand("phys.hit_backfaces", "Get queriesHitBackfaces flag")]
            public static string HitBackfaces()
            {
                return $"queriesHitBackfaces: {ValueStr(Physics.queriesHitBackfaces)}";
            }

            [ConsoleCommand("phys.hit_backfaces", "Set queriesHitBackfaces flag", CommandCallLevel.Dev)]
            public static string HitBackfaces(bool enable)
            {
                var from = ValueStr(Physics.queriesHitBackfaces);
                Physics.queriesHitBackfaces = enable;
                var to = ValueStr(Physics.queriesHitBackfaces);
                
                return $"queriesHitBackfaces changed: {from} {CHANGE_ARROW} {to}";
            }

            [ConsoleCommand("phys.hit_triggers", "Get queriesHitTriggers flag")]
            public static string HitTriggers()
            {
                return $"queriesHitTriggers: {ValueStr(Physics.queriesHitTriggers)}";
            }

            [ConsoleCommand("phys.hit_triggers", "Set queriesHitTriggers flag", CommandCallLevel.Dev)]
            public static string HitTriggers(bool enable)
            {
                var from = ValueStr(Physics.queriesHitTriggers);
                Physics.queriesHitTriggers = enable;
                var to = ValueStr(Physics.queriesHitTriggers);
                
                return $"queriesHitTriggers changed: {from} {CHANGE_ARROW} {to}";
            }

            [ConsoleCommand("phys.sync_transforms", "Get autoSyncTransforms flag")]
            public static string SyncTransforms()
            {
                return $"autoSyncTransforms: {ValueStr(Physics.autoSyncTransforms)}";
            }

            [ConsoleCommand("phys.sync_transforms", "Set autoSyncTransforms flag", CommandCallLevel.Dev)]
            public static string SyncTransforms(bool enable)
            {
                var from = ValueStr(Physics.autoSyncTransforms);
                Physics.autoSyncTransforms = enable;
                var to = ValueStr(Physics.autoSyncTransforms);
                
                return $"autoSyncTransforms changed: {from} {CHANGE_ARROW} {to}";
            }

            #endregion
        }
    }
}