using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDAQTest1.Models
{
    public enum AlarmExpressionJoin : byte
    {
        /// <summary> 逻辑与：所有条件必须同时满足 </summary>
        And = 0,
        /// <summary> 逻辑或：任一条件满足即可触发 </summary>
        Or = 1
    }

    /// <summary>
    /// 报警定义的确认策略。
    /// </summary>
    public enum AlarmAckPolicy : byte
    {
        /// <summary> 不需要操作员确认 </summary>
        NotRequired = 0,
        /// <summary> 必须确认（可在清除前或清除后） </summary>
        Required = 1,
        /// <summary> 必须在报警条件清除前确认 </summary>
        RequiredBeforeClear = 2
    }

    /// <summary>
    /// 活跃报警返回清除状态的方式。
    /// </summary>
    public enum AlarmClearPolicy : byte
    {
        /// <summary> 当报警条件不再满足时自动清除 </summary>
        AutoClearWhenConditionFalse = 0,
        /// <summary> 通过显式的清除表达式判定 </summary>
        ExplicitClearExpression = 1,
        /// <summary> 需要人工重置 </summary>
        ManualReset = 2
    }

    /// <summary>
    /// 请求的工作流家族。
    /// 可执行的工作流由 RuleBuilder 独立生成，并可在运行时热切。
    /// </summary>
    public enum AlarmWorkflowType : byte
    {
        /// <summary> 基于表达式触发的简单报警 </summary>
        Expression = 0,
        /// <summary> 组合报警（依赖多个标签或条件） </summary>
        Composite = 1,
        /// <summary> 状态敏感报警（根据设备当前状态改变策略） </summary>
        StateAware = 2
    }
    public enum AlarmOperator : byte
    {
        /// <summary>大于</summary>
        GreaterThan = 0,

        /// <summary>大于等于</summary>
        GreaterThanOrEqual = 1,

        /// <summary>小于</summary>
        LessThan = 2,

        /// <summary>小于等于</summary>
        LessThanOrEqual = 3,

        /// <summary>等于</summary>
        Equal = 4,

        /// <summary>不等于</summary>
        NotEqual = 5,

        /// <summary>区间内（Low &lt;= Value &lt;= High）</summary>
        InRange = 6,

        /// <summary>区间外（Value &lt; Low 或 Value &gt; High）</summary>
        OutOfRange = 7,

        /// <summary>变化率超过阈值</summary>
        RateOfChange = 8
    }
}
