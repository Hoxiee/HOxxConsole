using UnityEngine;
using System;
namespace HOxxConsole.InfiniteScrollView
{
    public class InfiniteCell : MonoBehaviour
    {
        public event Action<InfiniteCell> onSelected;

        private RectTransform rectTransform;
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null)
                    rectTransform = GetComponent<RectTransform>();
                return rectTransform;
            }
        }
        
        private InfiniteCellData cellData;
        public InfiniteCellData CellData
        {
            set
            {
                OnReset();
                cellData = value;
                OnUpdate();
            }
            get
            {
                return cellData;
            }
        }

        public virtual void OnReset() { }
        public virtual void OnUpdate() { }

        public void InvokeSelected()
        {
            if (onSelected != null)
                onSelected.Invoke(this);
        }
    }
}

