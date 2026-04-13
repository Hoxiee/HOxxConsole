using System.Text;
using HOxxConsole.Commands;
using UnityEngine;
using UnityEngine.AI;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class NavCmd
        {
            #region Helpers

            private static NavMeshAgent FindAgent(string name)
            {
                var go = GameObject.Find(name);
                
                if (!go) return null;

                var agent = go.GetComponent<NavMeshAgent>();
                
                return agent && agent.enabled ? agent : null;
            }

            private static string FormatVec3(Vector3 v)
                => $"({v.x:0.##}, {v.y:0.##}, {v.z:0.##})";

            #endregion
            
            #region General
            
            [ConsoleCommand("nav.status", "Check if NavMesh is present")]
            public static string Status()
            {
                var tri = NavMesh.CalculateTriangulation();
                var hasData = tri.vertices is { Length: > 0 };
                
                return $"{ValueKeyStr("NavMesh Present")}: {ValueStr(hasData)}";
            }
            
            [ConsoleCommand("nav.summary", "Global NavMesh stats")]
            public static string Summary()
            {
                var agents = Object.FindObjectsByType<NavMeshAgent>(FindObjectsSortMode.None);
                var tri = NavMesh.CalculateTriangulation();
                
                return "NavMesh Summary" +
                       $"{ValueKeyStr("Agents")}: {ValueStr(agents.Length)}\n" +
                       $"{ValueKeyStr("Vertices")}: {ValueStr(tri.vertices?.Length ?? 0)}\n" +
                       $"{ValueKeyStr("Indices")}: {ValueStr(tri.indices?.Length ?? 0)}\n" +
                       $"{ValueKeyStr("Has Data")}: {ValueStr((tri.vertices?.Length ?? 0) > 0)}";
            }
            
            #endregion

            #region Agents
            
            [ConsoleCommand("nav.agents", "List all NavMeshAgents")]
            public static string AgentList()
            {
                var agents = Object.FindObjectsByType<NavMeshAgent>(FindObjectsSortMode.None);
                if (agents.Length == 0) return ValueErrStr("No NavMeshAgents in scene");

                var sb = new StringBuilder("NavMesh Agents:\n");
                foreach (var agent in agents)
                {
                    var status = ValueStr(agent.isOnNavMesh ? "OnNavMesh" : "OffNavMesh");
                    var hasPath = ValueStr(agent.hasPath);
                    
                    sb.Append(agent.name)
                        .Append(" - ")
                        .Append(ValueKeyStr("Status")).Append(": ").Append(status)
                        .Append(" / ")
                        .Append(ValueKeyStr("Has Path")).Append(": ").Append(hasPath)
                        .AppendLine();
                }

                return sb.ToString();
            }
            
            [ConsoleCommand("nav.agent_info", "Get full info about agent")]
            public static string AgentInfo(string name)
            {
                var agent = FindAgent(name);
                if (!agent) return ValueErrStr($"NavMeshAgent not found or disabled: '{name}'");
                
                return $"{ValueStr(agent.name)}\n" +
                       $"{ValueKeyStr("Position")}: {ValueStr(FormatVec3(agent.transform.position))}\n" +
                       $"{ValueKeyStr("Velocity")}: {ValueStr(FormatVec3(agent.velocity))}\n" +
                       $"{ValueKeyStr("OnNavMesh")}: {ValueStr(agent.isOnNavMesh)}\n" +
                       $"{ValueKeyStr("PathPending")}: {ValueStr(agent.pathPending)}\n" +
                       $"{ValueKeyStr("HasPath")}: {ValueStr(agent.hasPath)}\n" +
                       $"{ValueKeyStr("PathStatus")}: {ValueStr(agent.pathStatus)}\n" +
                       $"{ValueKeyStr("Stopped")}: {ValueStr(agent.isStopped)}\n" +
                       $"{ValueKeyStr("Remaining")}: {ValueStr($"{agent.remainingDistance:0.##}")}";
            }
            
            [ConsoleCommand("nav.agent_status", "Check agent navigation flags")]
            public static string AgentStatus(string name)
            {
                var agent = FindAgent(name);
                if (!agent) return ValueErrStr($"NavMeshAgent not found or disabled: '{name}'");
                
                return $"{ValueStr(agent.name)}\n" +
                       $"{ValueKeyStr("OnNavMesh")}: {ValueStr(agent.isOnNavMesh)}\n" +
                       $"{ValueKeyStr("IsStopped")}: {ValueStr(agent.isStopped)}\n" +
                       $"{ValueKeyStr("HasPath")}: {ValueStr(agent.hasPath)}\n" +
                       $"{ValueKeyStr("PathPending")}: {ValueStr(agent.pathPending)}\n" +
                       $"{ValueKeyStr("ValidPath")}: {ValueStr(agent.pathStatus == NavMeshPathStatus.PathComplete)}";
            }
            
            [ConsoleCommand("nav.agent_stop", "Stop agent movement", CommandCallLevel.Dev)]
            public static string AgentStop(string name)
            {
                var agent = FindAgent(name);
                if (!agent) return ValueErrStr($"Agent '{name}' not found");

                agent.isStopped = true;
                
                return $"{ValueStr(name)} stopped";
            }
            
            [ConsoleCommand("nav.agent_resume", "Resume agent movement", CommandCallLevel.Dev)]
            public static string AgentResume(string name)
            {
                var agent = FindAgent(name);
                if (!agent) return ValueErrStr($"Agent '{name}' not found.");

                agent.isStopped = false;
                
                return $"{ValueStr(name)} resumed";
            }
            
            [ConsoleCommand("nav.agent_reset", "Reset agent path", CommandCallLevel.Dev)]
            public static string AgentReset(string name)
            {
                var agent = FindAgent(name);
                if (!agent) return ValueErrStr($"Agent '{name}' not found.");
                
                agent.ResetPath();
                
                return $"{ValueStr(name)} path reset";
            }
            
            [ConsoleCommand("nav.agent_warp", "Teleport agent to position", CommandCallLevel.Dev)]
            public static string AgentWarp(string name, float x, float y, float z)
            {
                var agent = FindAgent(name);
                if (!agent) return ValueErrStr($"Agent '{name}' not found");

                var target = new Vector3(x, y, z);
                
                return !agent.Warp(target) 
                    ? ValueErrStr("Warp failed (likely not on NavMesh)") 
                    : $"{ValueStr(name)} warped to {ValueStr(FormatVec3(target))}";
            }
            
            [ConsoleCommand("nav.agent_set_dest", "Set agent target destination", CommandCallLevel.Dev)]
            public static string AgentSetDest(string name, float x, float y, float z)
            {
                var agent = FindAgent(name);
                if (!agent) return ValueErrStr($"NavMeshAgent not found: '{name}'");
                
                var target = new Vector3(x, y, z);
                if (!agent.isOnNavMesh) return ValueErrStr("Agent is not on NavMesh");
                
                return !agent.SetDestination(target) 
                    ? ValueErrStr("Failed to set destination (invalid point or path)") 
                    : $"{ValueStr(name)} destination set to {ValueStr(FormatVec3(target))}";
            }
            
            #endregion
        }
    }
}