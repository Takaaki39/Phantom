using Battle;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Core
{
    public interface IStateMachineBase<TEnum>
    {
        public void Initialize(BattleModel battleModel);

        public void Tick();

        public void SetFinishEvent(Action<TEnum> onFinishEvent);

        public void CallFinishEvent(TEnum nextState);
    }
}