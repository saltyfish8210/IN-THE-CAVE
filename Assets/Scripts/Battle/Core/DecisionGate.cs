namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 异步决策的 epoch/exactly-once 门：
    /// 旧请求的回调、重复回调都会被拒绝；每次 Begin 开启新一轮。
    /// </summary>
    public sealed class DecisionGate
    {
        private int _epoch;
        private int _settledEpoch = int.MinValue;

        public int Begin()
        {
            _epoch++;
            _settledEpoch = int.MinValue;
            return _epoch;
        }

        public bool TrySettle(int epoch)
        {
            if (epoch != _epoch || _settledEpoch == epoch)
            {
                return false;
            }

            _settledEpoch = epoch;
            return true;
        }

        public bool IsCurrent(int epoch)
        {
            return epoch == _epoch && _settledEpoch != epoch;
        }

        public void Invalidate()
        {
            _epoch++;
            _settledEpoch = int.MinValue;
        }
    }
}
