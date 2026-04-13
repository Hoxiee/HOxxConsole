using System;
using UnityEngine;

namespace HOxxConsole.UI.Window
{
    public interface IWindow :  IDisposable
    {
        bool IsVisible { get; }
        bool IsMaximized { get; }
        bool IsBottomVisible { get; }
        bool NewerShown { get; }
        
        void ShowWindow(bool show = true, bool instant = false);
        void ShowBottomBar(bool show = true, bool instant = false);
        void MaximizeWindow(bool maximize = true, bool instant = false);

        void AppendContent(RectTransform content, RectTransform headerLeft, RectTransform headerRight, 
            RectTransform bottom);
        void ChangeContent(RectTransform content, RectTransform headerLeft, RectTransform headerRight,
            RectTransform bottom, string title = null, Action changeCallback = null, bool instant = false);
        
        void SetTitle(string title);
    }
}