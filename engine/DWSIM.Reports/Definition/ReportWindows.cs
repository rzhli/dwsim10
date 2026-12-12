using System;
using System.Runtime.CompilerServices;
using DWSIM.Interfaces;

namespace DWSIM.Reports
{
    /// <summary>
    /// Lets a tool open the report window of the program on a report of its own. The windows live in
    /// the programs (the classic and the cross-platform one), which an extension doesn't reference,
    /// so each program registers here how it opens its window for a flowsheet, and a tool calls
    /// <see cref="Open"/> with the report it wants to show.
    /// </summary>
    public static class ReportWindows
    {
        static readonly ConditionalWeakTable<IFlowsheet, Action<ReportDefinition>> Openers = new ConditionalWeakTable<IFlowsheet, Action<ReportDefinition>>();

        /// <summary>
        /// Registers how the program opens the report window of a flowsheet. The window receives the
        /// report to show, and it gives it to <see cref="ReportEditor.Show"/>.
        /// </summary>
        public static void Register(IFlowsheet flowsheet, Action<ReportDefinition> open)
        {
            if (flowsheet == null || open == null) return;
            lock (Openers)
            {
                Openers.Remove(flowsheet);
                Openers.Add(flowsheet, open);
            }
        }

        /// <summary>True when the program that holds the flowsheet can open its report window.</summary>
        public static bool CanOpen(IFlowsheet flowsheet)
        {
            if (flowsheet == null) return false;
            lock (Openers) return Openers.TryGetValue(flowsheet, out _);
        }

        /// <summary>
        /// Opens the report window of the flowsheet on a report. If the simulation already has a report
        /// with the same name, the window shows that one. It returns false when the program didn't
        /// register a window for the flowsheet.
        /// </summary>
        public static bool Open(IFlowsheet flowsheet, ReportDefinition definition)
        {
            if (flowsheet == null) return false;
            Action<ReportDefinition> open;
            lock (Openers)
            {
                if (!Openers.TryGetValue(flowsheet, out open)) return false;
            }
            open(definition);
            return true;
        }
    }
}
