using System;
using System.Reflection;
using HOxxConsole.CommandDSL.Access;

#if UNITY_5_3_OR_NEWER
using UnityEngine.Scripting;
#endif

namespace HOxxConsole.CommandDSL
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class CommandMetaAttribute :
#if UNITY_5_3_OR_NEWER
        PreserveAttribute
#else
        Attribute
#endif
    {
        public readonly string Name;
        public readonly CommandAccessLevel Access;
        
        /// <summary>
        /// Краткое описание команды, 
        /// </summary>
        public string Desc;
        public string Help;
        public HideMode Hide;
        
        public CommandMetaAttribute()
        {
        }
        
        public CommandMetaAttribute(string name)
        {
            Name = name;
        }
        
        public CommandMetaAttribute(string name, CommandAccessLevel access) : this(name)
        {
            Access = access;
        }
    }
}