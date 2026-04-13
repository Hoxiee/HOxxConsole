using HOxxConsole.Logging.OnScreen.Conditions;
using UnityEngine;

namespace HOxxConsole.Logging.OnScreen.Builder
{
    public interface IOnScreenMessageBuilder
    {
        IOnScreenMessageBuilder WithColor(Color color);
        IOnScreenMessageBuilder WithMark(Color mark);
        IOnScreenMessageBuilder WithSize(uint size);
        IOnScreenMessageBuilder WithAlpha(float alpha);
        IOnScreenMessageBuilder WithBold(bool isBold = true);
        IOnScreenMessageBuilder WithItalic(bool isItalic = true);
        
        IOnScreenMessageBuilder WithCondition(IMessageDisplayCondition condition);
        
        void Build();
    }
}