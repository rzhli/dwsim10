'    Copyright 2008-2020 Daniel Wagner O. de Medeiros
'
'    This file is part of DWSIM.
'
'    DWSIM is free software: you can redistribute it and/or modify
'    it under the terms of the GNU General Public License as published by
'    the Free Software Foundation, either version 3 of the License, or
'    (at your option) any later version.
'
'    DWSIM is distributed in the hope that it will be useful,
'    but WITHOUT ANY WARRANTY; without even the implied warranty of
'    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
'    GNU General Public License for more details.
'
'    You should have received a copy of the GNU General Public License
'    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

Imports DWSIM.Interfaces.Enums
Imports DWSIM.SharedClasses
Imports DWSIM.UnitOperations.SpecialOps.Helpers
Imports OxyPlot
Imports OxyPlot.Axes
Imports OxyPlot.Series
Imports DWSIM.Localization

Namespace SpecialOps

    ''' <summary>
    ''' Proportional-integral-derivative (PID) feedback controller for dynamic simulations. At each control
    ''' step it reads the controlled (process) variable of one flowsheet object, compares it with the
    ''' setpoint and writes a new value to the manipulated variable of another object. Supports manual
    ''' override, cascade control, feedforward from a measured disturbance and integral anti-windup.
    ''' </summary>
    <System.Serializable()> Public Partial Class PIDController

        Inherits UnitOperations.SpecialOpBaseClass

        Implements Interfaces.IAdjust, IControllableObject

        Public Overrides Property ObjectClass As SimulationObjectClass = SimulationObjectClass.Controllers

        ''' <summary>
        ''' The classic (WinForms) editor window open for this controller, if any. Not saved with the flowsheet.
        ''' </summary>
        <NonSerialized> <Xml.Serialization.XmlIgnore> Public f As Object

        <Xml.Serialization.XmlIgnore> Public Property ControlPanel As Object Implements IControllableObject.ControlPanel

        Protected m_ManipulatedObject As SharedClasses.UnitOperations.BaseClass
        Protected m_ControlledObject As SharedClasses.UnitOperations.BaseClass
        Protected m_ReferenceObject As SharedClasses.UnitOperations.BaseClass

        Protected m_ManipulatedVariable As String = ""
        Protected m_ControlledVariable As String = ""
        Protected m_ReferenceVariable As String = ""

        Protected m_Status As String = ""

        Protected m_AdjustValue As Double = 1.0#

        'the setpoint entered for the controller (editor, Fluent API, an event); a ratio or a cascade master writes the
        'setpoint in use into m_AdjustValue without touching it. Nothing until a setpoint is first set or loaded.
        Private m_EnteredSetPoint As Nullable(Of Double) = Nothing

        Protected m_IsReferenced As Boolean = False
        Protected m_IsSimultAdjustEnabled As Boolean = False

        Protected m_StepSize As Double = 0.1
        Protected m_Tolerance As Double = 0.0001
        Protected m_MaxIterations As Integer = 10

        Protected m_ManipulatedObjectData As New SpecialOps.Helpers.SpecialOpObjectInfo
        Protected m_ControlledObjectData As New SpecialOps.Helpers.SpecialOpObjectInfo
        Protected m_ReferencedObjectData As New SpecialOps.Helpers.SpecialOpObjectInfo

        Protected m_CV_OK As Boolean = False
        Protected m_MV_OK As Boolean = False
        Protected m_RV_OK As Boolean = False

        Protected m_minVal As Nullable(Of Double) = Nothing
        Protected m_maxVal As Nullable(Of Double) = Nothing
        Protected m_initialEstimate As Nullable(Of Double) = Nothing

        ''' <summary>
        ''' Manipulated variable value at zero controller output, in the manipulated variable's units. With <see
        ''' cref="ManipulatedVariableSpan"/> at zero it enters the normalized output as a bias of Offset / |SP|;
        ''' with a positive span the manipulated variable is Offset -/+ Output * Span. Default 0.
        ''' </summary>
        Public Property Offset As Double = 0.0

        ''' <summary>
        ''' Range of the MANIPULATED variable, in its own units. Left at zero the controller keeps its
        ''' original arithmetic, in which the output is scaled by the magnitude of the setpoint:
        ''' OutputAbs = (1 -/+ Output) * |SP|. That only holds while the manipulated and the controlled
        ''' variable are of the same order, which is true of a level held by a valve opening and false
        ''' of, say, a flow held by a pressure setpoint, where the controller ends up with an authority
        ''' of a few pascals and pins itself against a limit on the first step.
        '''
        ''' Set to a positive value and the output rides on the manipulated variable's own scale:
        ''' OutputAbs = Offset -/+ Output * Span, with Offset the MV at zero controller output.
        ''' OutputMax - OutputMin is the natural value for it.
        ''' </summary>
        Public Property ManipulatedVariableSpan As Double = 0.0

        ''' <summary>
        ''' Proportional gain, dimensionless, applied to the error normalized by the setpoint magnitude <see
        ''' cref="BaseSP"/>. Default 10.
        ''' </summary>
        Public Property Kp As Double = 10.0

        ''' <summary>
        ''' Derivative gain, in s, applied to the rate of change of the normalized error (or of the process
        ''' variable when <see cref="UseDerivativeOnPV"/> is set). Default 2.
        ''' </summary>
        Public Property Kd As Double = 2.0

        ''' <summary>
        ''' Integral gain, in 1/s, applied to the time integral of the normalized error <see cref="ITerm"/>. In
        ''' the ISA form the integral time is Kp / Ki. Default 2.
        ''' </summary>
        Public Property Ki As Double = 2.0

        ''' <summary>
        ''' Anti-windup limit: the integral term <see cref="ITerm"/> is clamped to the range [-WindupGuard,
        ''' WindupGuard], in normalized error times seconds. Default 20.
        ''' </summary>
        Public Property WindupGuard As Double = 20.0

        ''' <summary>
        ''' Normalized error of the last control step, (PV - SP) / <see cref="BaseSP"/>, dimensionless.
        ''' </summary>
        Public Property CurrentError As Double = 0.0

        ''' <summary>Normalized error of the previous control step, dimensionless.</summary>
        Public Property LastError As Double = 0.0

        ''' <summary>
        ''' Running sum of the absolute normalized error, one term per control step, since the last reset.
        ''' Reported as the integral of the error.
        ''' </summary>
        Public Property CumulativeError As Double = 0.0

        ''' <summary>
        ''' Proportional contribution of the last step: Kp * SetpointWeightP * CurrentError. In the series form
        ''' (<see cref="PIDForm"/> = 2) it carries the interaction factor, Kp * (1 + Td / Ti) * SetpointWeightP *
        ''' CurrentError.
        ''' </summary>
        Public Property PTerm As Double = 0.0

        ''' <summary>
        ''' Time integral of the normalized error, in seconds, accumulated since the last reset. It is clamped
        ''' by <see cref="WindupGuard"/> and held while the output sits at a limit.
        ''' </summary>
        Public Property ITerm As Double = 0.0

        ''' <summary>
        ''' Derivative of the last step, in 1/s: the rate of change of the normalized derivative error (PV -
        ''' <see cref="SetpointWeightD"/> * SP) / <see cref="BaseSP"/>, or of the negative normalized process
        ''' variable when <see cref="UseDerivativeOnPV"/> is set, after the optional derivative filter.
        ''' </summary>
        Public Property DTerm As Double = 0.0

        ''' <summary>
        ''' Normalized (dimensionless) controller output of the last step. It is converted into the manipulated
        ''' variable value <see cref="OutputAbs"/> using the setpoint magnitude or <see
        ''' cref="ManipulatedVariableSpan"/>.
        ''' </summary>
        Public Property Output As Double = 0.0

        ''' <summary>
        ''' Manipulated variable value of the last step, in the manipulated variable's units, clamped to [<see
        ''' cref="OutputMin"/>, <see cref="OutputMax"/>]. Setting it through <c>SetPropertyValue</c> also sets
        ''' the value held in manual mode.
        ''' </summary>
        Public Property OutputAbs As Double = 0.0

        ''' <summary>
        ''' Process variable values recorded at each control step, divided by <see cref="BaseSP"/>, for the
        ''' history chart. Not saved in the XML flowsheet file.
        ''' </summary>
        <Xml.Serialization.XmlIgnore> Public Property PVHistory As New List(Of Double)

        ''' <summary>
        ''' Normalized controller output recorded at each control step, for the history chart. Not saved in the
        ''' XML flowsheet file.
        ''' </summary>
        <Xml.Serialization.XmlIgnore> Public Property MVHistory As New List(Of Double)

        ''' <summary>
        ''' Setpoint values recorded at each control step, divided by <see cref="BaseSP"/>, for the history
        ''' chart. Not saved in the XML flowsheet file.
        ''' </summary>
        <Xml.Serialization.XmlIgnore> Public Property SPHistory As New List(Of Double)

        ''' <summary>
        ''' Setpoint magnitude |SP| captured at the first control step after a reset, used to normalize the
        ''' error, the output and the histories. <c>Nothing</c> until the first step.
        ''' </summary>
        Public BaseSP As Nullable(Of Double)

        ''' <summary>
        ''' Gets or sets whether the controller acts during a dynamic run. The integrator skips an inactive
        ''' controller. Default <c>True</c>.
        ''' </summary>
        Public Property Active As Boolean = True

        ''' <summary>
        ''' When <c>True</c> the controller is in manual: it writes the operator's value <see cref="MVValue"/>
        ''' to the manipulated object and back-calculates <see cref="Output"/> from it. Returning to automatic
        ''' sets the integral term so the output continues from the manual value. Default <c>False</c>.
        ''' </summary>
        Public Property ManualOverride As Boolean = False

        ''' <summary>
        ''' Controller action. <c>False</c> (default): a process variable above the setpoint lowers the
        ''' manipulated variable. <c>True</c>: a process variable above the setpoint raises it.
        ''' </summary>
        Public Property ReverseActing As Boolean = False

        ''' <summary>
        ''' Lower limit of the manipulated variable value <see cref="OutputAbs"/>, in the manipulated variable's
        ''' units. Default -1000.
        ''' </summary>
        Public Property OutputMin As Double = -1000.0

        ''' <summary>
        ''' Upper limit of the manipulated variable value <see cref="OutputAbs"/>, in the manipulated variable's
        ''' units. Default 1000.
        ''' </summary>
        Public Property OutputMax As Double = 1000.0

        ''' <summary>
        ''' Process (controlled) variable value read at the last update, in the controlled variable's units.
        ''' </summary>
        Public Property PVValue As Double = 0.0

        ''' <summary>Setpoint value at the last update, in the controlled variable's units.</summary>
        Public Property SPValue As Double = 0.0

        ''' <summary>
        ''' Manipulated variable value, always in SI units: the value written to the manipulated object at the
        ''' end of each step. In manual mode it holds the operator's value. In automatic mode <see
        ''' cref="UpdateVars"/> refreshes it from the manipulated object and the calculation replaces it with
        ''' <see cref="OutputAbs"/> converted to SI. <see cref="MVValueDisplay"/> gives it in the manipulated
        ''' variable's units.
        ''' </summary>
        Public Property MVValue As Double = 0.0

        ''' <summary>
        ''' <see cref="MVValue"/> converted from SI to the manipulated variable's units (the units of <see
        ''' cref="ManipulatedObjectData"/>, the same as <see cref="OutputAbs"/>, <see cref="PVValue"/> and <see
        ''' cref="SPValue"/> use). Read-only; not saved.
        ''' </summary>
        <Xml.Serialization.XmlIgnore> <Newtonsoft.Json.JsonIgnore> Public ReadOnly Property MVValueDisplay As Double
            Get
                If ManipulatedObjectData Is Nothing Then Return MVValue
                Return SystemsOfUnits.Converter.ConvertFromSI(ManipulatedObjectData.Units, MVValue)
            End Get
        End Property

        ''' <summary>
        ''' Coefficient alpha of the first-order derivative filter, DTerm = alpha * DTerm_previous + (1 - alpha)
        ''' * DTerm_raw. Values outside the open range (0, 1) disable the filter. Default 0.
        ''' </summary>
        Public Property DerivativeFilterCoefficient As Double = 0.0

        ''' <summary>
        ''' When <c>True</c> the derivative term acts on the rate of change of the process variable (derivative
        ''' on measurement), which avoids a derivative kick when the setpoint changes. Default <c>False</c>
        ''' (derivative on the error).
        ''' </summary>
        Public Property UseDerivativeOnPV As Boolean = False

        ''' <summary>
        ''' Setpoint weight (beta) of the proportional term: PTerm = Kp * beta * CurrentError. Default 1.
        ''' </summary>
        Public Property SetpointWeightP As Double = 1.0

        ''' <summary>
        ''' Setpoint weight (gamma) of the derivative term on error: the derivative acts on (PV - gamma * SP) /
        ''' <see cref="BaseSP"/>. At 1 (default) it is the derivative of the error, at 0 the derivative of the
        ''' process variable alone, with no kick when the setpoint moves. Not used when <see
        ''' cref="UseDerivativeOnPV"/> is set.
        ''' </summary>
        Public Property SetpointWeightD As Double = 1.0

        ''' <summary>
        ''' PID algorithm form, with Ti = Kp / Ki and Td = Kd / Kp. 0 = parallel (default): Output = PTerm + Ki *
        ''' ITerm + Kd * DTerm. 1 = ISA (standard, non-interacting): Output = Kp * (beta * e + ITerm / Ti + Td *
        ''' DTerm). 2 = series (interacting), Kp * (1 + 1 / (Ti s)) * (1 + Td s): Output = Kp * ((1 + Td / Ti) *
        ''' beta * e + ITerm / Ti + Td * DTerm), the same as the ISA form with Kp * (1 + Td / Ti), Ti + Td and Ti
        ''' * Td / (Ti + Td). Any other value is calculated with the ISA form.
        ''' Since Ti and Td are taken from Ki and Kd, the ISA output equals the parallel one and both are
        ''' calculated as PTerm + Ki * ITerm + Kd * DTerm, which stays finite at Kp = 0.
        ''' </summary>
        Public Property PIDForm As Integer = 0

        Private FilteredDerivative As Double = 0.0

        Private LastPV As Double = 0.0

        Private WasManualOverride As Boolean = False

        'setpoint of the previous step, for the derivative setpoint weight
        Private LastSetPoint As Nullable(Of Double) = Nothing

        ''' <summary>
        ''' Position of this controller in the order the dynamic integrator runs the PID controllers, in
        ''' ascending order. Default 0.
        ''' </summary>
        Public Property ExecutionOrder As Integer = 0

        ''' <summary>
        ''' Name (ID) of the master PID controller of a cascade. When set, this controller takes its setpoint
        ''' from the master's <see cref="OutputAbs"/> at every step. Empty (default) for no cascade.
        ''' </summary>
        Public Property CascadeMasterID As String = ""

        Protected m_DisturbanceObjectData As New SpecialOps.Helpers.SpecialOpObjectInfo

        ''' <summary>
        ''' Measured disturbance for feedforward control: the object, property and units read at every step.
        ''' </summary>
        Public Property DisturbanceObjectData() As SpecialOps.Helpers.SpecialOpObjectInfo
            Get
                Return m_DisturbanceObjectData
            End Get
            Set(value As SpecialOps.Helpers.SpecialOpObjectInfo)
                m_DisturbanceObjectData = value
            End Set
        End Property

        ''' <summary>
        ''' Feedforward gain, in manipulated variable units per disturbance unit, applied to the deviation of the
        ''' disturbance from its first reading after a reset, after the lead-lag of <see cref="FeedforwardLeadTime"/>
        ''' and <see cref="FeedforwardLagTime"/>, and added to the manipulated variable value for as long as the
        ''' deviation lasts. Zero (default) disables feedforward.
        ''' </summary>
        Public Property FeedforwardGain As Double = 0.0

        ''' <summary>
        ''' Lead time constant, in s, of the feedforward lead-lag (FeedforwardLeadTime s + 1) /
        ''' (<see cref="FeedforwardLagTime"/> s + 1) applied to the disturbance deviation before the feedforward
        ''' gain. Zero or less (default 0) leaves the plain lag.
        ''' </summary>
        Public Property FeedforwardLeadTime As Double = 0.0

        ''' <summary>
        ''' Lag time constant, in s, of the feedforward lead-lag applied to the disturbance deviation before the
        ''' feedforward gain. Zero or less disables the lag. Default 1.
        ''' </summary>
        Public Property FeedforwardLagTime As Double = 1.0

        Private FeedforwardFilterState As Double = 0.0

        'disturbance deviation of the previous step, for the lead without a lag
        Private LastFeedforwardInput As Double = 0.0

        'disturbance reading the feedforward deviation is measured from
        Private FeedforwardReference As Double = 0.0

        Private FeedforwardInitialized As Boolean = False

        ''' <summary>The log already says that the feedforward gain is set without a measured disturbance.</summary>
        Private FeedforwardWarned As Boolean = False

        ''' <summary>
        ''' Whether the feedforward can act: it needs a gain and a measured disturbance (object and property). A gain
        ''' without a disturbance does nothing, and the editors and the log say so.
        ''' </summary>
        Public ReadOnly Property FeedforwardActive As Boolean
            Get
                Return FeedforwardGain <> 0 AndAlso m_DisturbanceObjectData IsNot Nothing AndAlso
                    Not String.IsNullOrEmpty(m_DisturbanceObjectData.ID) AndAlso Not String.IsNullOrEmpty(m_DisturbanceObjectData.PropertyName)
            End Get
        End Property

        Protected m_RatioObjectData As New SpecialOps.Helpers.SpecialOpObjectInfo

        ''' <summary>
        ''' Ratio control: the wild variable the setpoint follows (object, property and units). When it is set,
        ''' the setpoint is <see cref="Ratio"/> times its value plus <see cref="RatioBias"/>, read at every step
        ''' before the error is formed. Empty (default) for a fixed setpoint.
        ''' </summary>
        Public Property RatioObjectData() As SpecialOps.Helpers.SpecialOpObjectInfo
            Get
                Return m_RatioObjectData
            End Get
            Set(value As SpecialOps.Helpers.SpecialOpObjectInfo)
                m_RatioObjectData = value
            End Set
        End Property

        ''' <summary>
        ''' Ratio of the setpoint to the wild variable, in the controlled variable's units per the wild variable's
        ''' units (both as chosen on the controller). Default 1.
        ''' </summary>
        Public Property Ratio As Double = 1.0

        ''' <summary>Added to <see cref="Ratio"/> times the wild variable, in the controlled variable's units. Default 0.</summary>
        Public Property RatioBias As Double = 0.0

        ''' <summary>Whether the setpoint follows the wild variable: an object and a property are set on <see cref="RatioObjectData"/>.</summary>
        Public ReadOnly Property RatioActive As Boolean
            Get
                Return m_RatioObjectData IsNot Nothing AndAlso Not String.IsNullOrEmpty(m_RatioObjectData.ID) AndAlso
                    Not String.IsNullOrEmpty(m_RatioObjectData.PropertyName)
            End Get
        End Property

        ''' <summary>The log already says that a cascade master and a ratio both claim the setpoint.</summary>
        Private RatioCascadeWarned As Boolean = False

        ''' <summary>The log already says that the ratio variable's object is gone.</summary>
        Private RatioMissingWarned As Boolean = False

        ''' <summary>The log already says that the split range doesn't fit the output limits.</summary>
        Private SplitLimitsWarned As Boolean = False

        ''' <summary>The log already says that the on-off switch points are the wrong way round.</summary>
        Private OnOffSwitchWarned As Boolean = False

        Protected m_SplitRangeObjectData As New SpecialOps.Helpers.SpecialOpObjectInfo

        ''' <summary>
        ''' Split-range control: the second manipulated variable (object, property and units). When it is set, the
        ''' absolute output <see cref="OutputAbs"/>, between <see cref="OutputMin"/> and <see cref="OutputMax"/>,
        ''' is split at <see cref="SplitPoint"/>: the first manipulated variable acts below it, from
        ''' <see cref="SplitFirstAtMinimum"/> to <see cref="SplitFirstAtSplit"/>, and this one above it, from
        ''' <see cref="SplitSecondAtSplit"/> to <see cref="SplitSecondAtMaximum"/>; each holds its end value on the
        ''' other side. Empty (default) for one manipulated variable.
        ''' </summary>
        Public Property SplitRangeObjectData() As SpecialOps.Helpers.SpecialOpObjectInfo
            Get
                Return m_SplitRangeObjectData
            End Get
            Set(value As SpecialOps.Helpers.SpecialOpObjectInfo)
                m_SplitRangeObjectData = value
            End Set
        End Property

        ''' <summary>The output at which the first manipulated variable hands over to the second, in the units of <see cref="OutputAbs"/>. Default 50.</summary>
        Public Property SplitPoint As Double = 50.0

        ''' <summary>The first manipulated variable at <see cref="OutputMin"/>, in its own units. Default 100 (a valve fully open).</summary>
        Public Property SplitFirstAtMinimum As Double = 100.0

        ''' <summary>The first manipulated variable at <see cref="SplitPoint"/> and above it, in its own units. Default 0 (shut).</summary>
        Public Property SplitFirstAtSplit As Double = 0.0

        ''' <summary>The second manipulated variable at <see cref="SplitPoint"/> and below it, in its own units. Default 0 (shut).</summary>
        Public Property SplitSecondAtSplit As Double = 0.0

        ''' <summary>The second manipulated variable at <see cref="OutputMax"/>, in its own units. Default 100 (fully open).</summary>
        Public Property SplitSecondAtMaximum As Double = 100.0

        ''' <summary>Whether the output is split between two manipulated variables: an object and a property are set on <see cref="SplitRangeObjectData"/>.</summary>
        Public ReadOnly Property SplitRangeActive As Boolean
            Get
                Return m_SplitRangeObjectData IsNot Nothing AndAlso Not String.IsNullOrEmpty(m_SplitRangeObjectData.ID) AndAlso
                    Not String.IsNullOrEmpty(m_SplitRangeObjectData.PropertyName)
            End Get
        End Property

        ''' <summary>The first manipulated variable for an absolute output, in its own units (the split-range map).</summary>
        Public Function SplitFirstValue(outputAbs As Double) As Double
            If outputAbs >= SplitPoint Then Return SplitFirstAtSplit
            Dim span = SplitPoint - OutputMin
            If span <= 0.0 Then Return SplitFirstAtSplit
            Return SplitFirstAtMinimum + (SplitFirstAtSplit - SplitFirstAtMinimum) * (Math.Max(outputAbs, OutputMin) - OutputMin) / span
        End Function

        ''' <summary>The second manipulated variable for an absolute output, in its own units (the split-range map).</summary>
        Public Function SplitSecondValue(outputAbs As Double) As Double
            If outputAbs <= SplitPoint Then Return SplitSecondAtSplit
            Dim span = OutputMax - SplitPoint
            If span <= 0.0 Then Return SplitSecondAtSplit
            Return SplitSecondAtSplit + (SplitSecondAtMaximum - SplitSecondAtSplit) * (Math.Min(outputAbs, OutputMax) - SplitPoint) / span
        End Function

        ''' <summary>
        ''' The absolute output that puts the two manipulated variables where they are now: read from the first
        ''' while it is off its split-point value, from the second otherwise. Used to start from a stored state.
        ''' </summary>
        Private Function SplitInverse(first As Double, second As Double) As Double
            If Math.Abs(first - SplitFirstAtSplit) > 1.0E-9 * Math.Max(1.0, Math.Abs(SplitFirstAtMinimum - SplitFirstAtSplit)) AndAlso
                SplitFirstAtMinimum <> SplitFirstAtSplit Then
                Return OutputMin + (SplitPoint - OutputMin) * (first - SplitFirstAtMinimum) / (SplitFirstAtSplit - SplitFirstAtMinimum)
            End If
            If SplitSecondAtMaximum <> SplitSecondAtSplit Then
                Return SplitPoint + (OutputMax - SplitPoint) * (second - SplitSecondAtSplit) / (SplitSecondAtMaximum - SplitSecondAtSplit)
            End If
            Return SplitPoint
        End Function

        ''' <summary>
        ''' On-off control: instead of the PID law the output switches to <see cref="OnOffOutputHigh"/> when the
        ''' process variable reaches <see cref="OnOffSwitchHigh"/> and to <see cref="OnOffOutputLow"/> when it
        ''' falls to <see cref="OnOffSwitchLow"/>, and keeps its last value between the two (the dead band). The
        ''' outputs are absolute, in the manipulated variable's units, and go through the split-range map when
        ''' there is one. Default off.
        ''' </summary>
        Public Property OnOffControl As Boolean = False

        ''' <summary>The process variable, in the controlled variable's units, at or above which the output switches to <see cref="OnOffOutputHigh"/>.</summary>
        Public Property OnOffSwitchHigh As Double = 1.0

        ''' <summary>The process variable, in the controlled variable's units, at or below which the output switches to <see cref="OnOffOutputLow"/>.</summary>
        Public Property OnOffSwitchLow As Double = 0.0

        ''' <summary>The absolute output once the process variable has reached <see cref="OnOffSwitchHigh"/>. Default 100.</summary>
        Public Property OnOffOutputHigh As Double = 100.0

        ''' <summary>The absolute output once the process variable has fallen to <see cref="OnOffSwitchLow"/>. Default 0.</summary>
        Public Property OnOffOutputLow As Double = 0.0

        'the last switch of the on-off output: Nothing until the process variable first reaches a switch point
        Private OnOffState As Nullable(Of Double) = Nothing

        ''' <summary>
        ''' Gets or sets the controller setpoint, in the controlled variable's units. Same value as <see
        ''' cref="AdjustValue"/>.
        ''' </summary>
        Public Property SetPoint As Double
            Get
                Return AdjustValue
            End Get
            Set(value As Double)
                AdjustValue = value
            End Set
        End Property

        ''' <summary>Gets a value indicating whether this controller runs in dynamic mode. Always <c>True</c>.</summary>
        Public Overrides ReadOnly Property SupportsDynamicMode As Boolean = True

        ''' <summary>Creates a deep copy of this object by round-tripping through XML serialization.</summary>
        ''' <returns>A new <see cref="PIDController"/> instance with the same property values.</returns>
        Public Overrides Function CloneXML() As Object
            Dim obj As ICustomXMLSerialization = New PIDController()
            obj.LoadData(Me.SaveData)
            Return obj
        End Function

        Public Property SimultaneousAdjust() As Boolean Implements Interfaces.IAdjust.SimultaneousAdjust
            Get
                Return m_IsSimultAdjustEnabled
            End Get
            Set(ByVal value As Boolean)
                m_IsSimultAdjustEnabled = value
            End Set
        End Property

        ''' <summary>
        ''' Optional initial estimate of the manipulated variable. The PID calculation does not use it.
        ''' </summary>
        Public Property InitialEstimate() As Nullable(Of Double)
            Get
                Return m_initialEstimate
            End Get
            Set(ByVal value As Nullable(Of Double))
                m_initialEstimate = value
            End Set
        End Property

        ''' <summary>
        ''' Optional upper bound of the manipulated variable. The PID calculation does not use it; the output
        ''' limit is <see cref="OutputMax"/>.
        ''' </summary>
        Public Property MaxVal() As Nullable(Of Double)
            Get
                Return m_maxVal
            End Get
            Set(ByVal value As Nullable(Of Double))
                m_maxVal = value
            End Set
        End Property

        ''' <summary>
        ''' Optional lower bound of the manipulated variable. The PID calculation does not use it; the output
        ''' limit is <see cref="OutputMin"/>.
        ''' </summary>
        Public Property MinVal() As Nullable(Of Double)
            Get
                Return m_minVal
            End Get
            Set(ByVal value As Nullable(Of Double))
                m_minVal = value
            End Set
        End Property

        ''' <summary>
        ''' Flag indicating that the reference variable is defined. The PID calculation does not use it.
        ''' </summary>
        Public Property RvOk() As Boolean
            Get
                Return m_RV_OK
            End Get
            Set(ByVal value As Boolean)
                m_RV_OK = value
            End Set
        End Property

        ''' <summary>
        ''' Flag indicating that the manipulated variable is defined. The PID calculation does not use it.
        ''' </summary>
        Public Property MvOk() As Boolean
            Get
                Return m_MV_OK
            End Get
            Set(ByVal value As Boolean)
                m_MV_OK = value
            End Set
        End Property

        ''' <summary>
        ''' Flag indicating that the controlled variable is defined. The PID calculation does not use it.
        ''' </summary>
        Public Property CvOk() As Boolean
            Get
                Return m_CV_OK
            End Get
            Set(ByVal value As Boolean)
                m_CV_OK = value
            End Set
        End Property

        Public Property ManipulatedObjectData() As Interfaces.ISpecialOpObjectInfo Implements Interfaces.IAdjust.ManipulatedObjectData
            Get
                Return Me.m_ManipulatedObjectData
            End Get
            Set(ByVal value As Interfaces.ISpecialOpObjectInfo)
                Me.m_ManipulatedObjectData = value
            End Set
        End Property

        Public Property ControlledObjectData() As Interfaces.ISpecialOpObjectInfo Implements Interfaces.IAdjust.ControlledObjectData
            Get
                Return Me.m_ControlledObjectData
            End Get
            Set(ByVal value As Interfaces.ISpecialOpObjectInfo)
                Me.m_ControlledObjectData = value
            End Set
        End Property

        Public Property ReferencedObjectData() As Interfaces.ISpecialOpObjectInfo Implements Interfaces.IAdjust.ReferencedObjectData
            Get
                Return Me.m_ReferencedObjectData
            End Get
            Set(ByVal value As Interfaces.ISpecialOpObjectInfo)
                Me.m_ReferencedObjectData = value
            End Set
        End Property

        ''' <summary>
        ''' The flowsheet object whose property the controller manipulates. <see cref="UpdateVars"/> resolves it
        ''' from <see cref="ManipulatedObjectData"/> at every step. Not serialized.
        ''' </summary>
        <Xml.Serialization.XmlIgnore()> Public Property ManipulatedObject() As SharedClasses.UnitOperations.BaseClass
            Get
                Return Me.m_ManipulatedObject
            End Get
            Set(ByVal value As SharedClasses.UnitOperations.BaseClass)
                Me.m_ManipulatedObject = value
            End Set
        End Property

        ''' <summary>
        ''' The flowsheet object whose property is controlled, linked when the flowsheet or the graphic connects
        ''' it. The calculation resolves the object from <see cref="ControlledObjectData"/>. Not serialized.
        ''' </summary>
        <Xml.Serialization.XmlIgnore()> Public Property ControlledObject() As SharedClasses.UnitOperations.BaseClass
            Get
                Return Me.m_ControlledObject
            End Get
            Set(ByVal value As SharedClasses.UnitOperations.BaseClass)
                Me.m_ControlledObject = value
            End Set
        End Property

        ''' <summary>
        ''' Reference object, linked from <see cref="ReferencedObjectData"/> when the flowsheet loads. The PID
        ''' calculation does not use it. Not serialized.
        ''' </summary>
        <Xml.Serialization.XmlIgnore()> Public Property ReferenceObject() As SharedClasses.UnitOperations.BaseClass
            Get
                Return Me.m_ReferenceObject
            End Get
            Set(ByVal value As SharedClasses.UnitOperations.BaseClass)
                Me.m_ReferenceObject = value
            End Set
        End Property

        ''' <summary>
        ''' Name of the manipulated property. The PID calculation does not read it; the property comes from <see
        ''' cref="ManipulatedObjectData"/>.
        ''' </summary>
        Public Property ManipulatedVariable() As String
            Get
                Return Me.m_ManipulatedVariable
            End Get
            Set(ByVal value As String)
                Me.m_ManipulatedVariable = value
            End Set
        End Property

        ''' <summary>
        ''' Name of the controlled property. The PID calculation does not read it; the property comes from <see
        ''' cref="ControlledObjectData"/>.
        ''' </summary>
        Public Property ControlledVariable() As String
            Get
                Return Me.m_ControlledVariable
            End Get
            Set(ByVal value As String)
                Me.m_ControlledVariable = value
            End Set
        End Property

        ''' <summary>Name of the reference property. The PID calculation does not use it.</summary>
        Public Property ReferenceVariable() As String
            Get
                Return Me.m_ReferenceVariable
            End Get
            Set(ByVal value As String)
                Me.m_ReferenceVariable = value
            End Set
        End Property

        ''' <summary>Free-text status string. The PID calculation does not set it.</summary>
        Public Property Status() As String
            Get
                Return Me.m_Status
            End Get
            Set(ByVal value As String)
                Me.m_Status = value
            End Set
        End Property

        ''' <summary>
        ''' The setpoint in use, in the controlled variable's units. Setting it enters a setpoint (<see
        ''' cref="EnteredSetPoint"/>); while a ratio or a cascade master acts, the controller writes the setpoint it
        ''' computes here at every step, and <see cref="Reset"/> puts the entered one back.
        ''' </summary>
        Public Property AdjustValue() As Double Implements Interfaces.IAdjust.AdjustValue
            Get
                Return Me.m_AdjustValue
            End Get
            Set(ByVal value As Double)
                Me.m_AdjustValue = value
                Me.m_EnteredSetPoint = value
            End Set
        End Property

        ''' <summary>
        ''' The setpoint entered for the controller - in the editor, through the Fluent API or by an event - as opposed
        ''' to the one a ratio or a cascade master computes into <see cref="AdjustValue"/>; <c>Nothing</c> while none
        ''' has been entered (a new controller, or a file saved before it). A ratio takes the base of its normalized
        ''' error from it, so every run of the same flowsheet has the same scale whatever setpoint the last run ended
        ''' on, and <see cref="Reset"/> puts it back as the setpoint in use. Saved with the controller, as its own
        ''' element (SaveData): the serializer would write it only when it has a value, and read it never.
        ''' </summary>
        <Xml.Serialization.XmlIgnore> Public ReadOnly Property EnteredSetPoint As Nullable(Of Double)
            Get
                Return m_EnteredSetPoint
            End Get
        End Property

        Public Property Referenced() As Boolean Implements Interfaces.IAdjust.Referenced
            Get
                Return Me.m_IsReferenced
            End Get
            Set(ByVal value As Boolean)
                Me.m_IsReferenced = value
            End Set
        End Property

        ''' <summary>
        ''' Step size inherited from the adjust layout. The PID calculation does not use it. Default 0.1.
        ''' </summary>
        Public Property StepSize() As Double
            Get
                Return Me.m_StepSize
            End Get
            Set(ByVal value As Double)
                Me.m_StepSize = value
            End Set
        End Property

        Public Property Tolerance() As Double Implements IAdjust.Tolerance
            Get
                Return Me.m_Tolerance
            End Get
            Set(ByVal value As Double)
                Me.m_Tolerance = value
            End Set
        End Property

        ''' <summary>
        ''' Maximum number of iterations inherited from the adjust layout. The PID calculation does not use it.
        ''' Default 10.
        ''' </summary>
        Public Property MaximumIterations() As Integer
            Get
                Return Me.m_MaxIterations
            End Get
            Set(ByVal value As Integer)
                Me.m_MaxIterations = value
            End Set
        End Property

        Public Overrides Function LoadData(data As System.Collections.Generic.List(Of System.Xml.Linq.XElement)) As Boolean

            Dim ci As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

            MyBase.LoadData(data)

            Dim xel As XElement

            xel = (From xel2 As XElement In data Select xel2 Where xel2.Name = "ManipulatedObjectData").SingleOrDefault

            If Not xel Is Nothing Then

                With m_ManipulatedObjectData
                    .ID = xel.@ID
                    .Name = xel.@Name
                    .PropertyName = xel.@Property
                    .ObjectType = xel.@ObjectType
                    .Units = xel.@PropertyUnits
                    .UnitsType = [Enum].Parse(.UnitsType.GetType, xel.@PropertyUnitsType)
                End With

            End If

            xel = (From xel2 As XElement In data Select xel2 Where xel2.Name = "ControlledObjectData").SingleOrDefault

            If Not xel Is Nothing Then

                With m_ControlledObjectData
                    .ID = xel.@ID
                    .Name = xel.@Name
                    .PropertyName = xel.@Property
                    .ObjectType = xel.@ObjectType
                    .Units = xel.@PropertyUnits
                    .UnitsType = [Enum].Parse(.UnitsType.GetType, xel.@PropertyUnitsType)
                End With

            End If

            xel = (From xel2 As XElement In data Select xel2 Where xel2.Name = "ReferencedObjectData").SingleOrDefault

            If Not xel Is Nothing Then

                With m_ReferencedObjectData
                    .ID = xel.@ID
                    .Name = xel.@Name
                    .PropertyName = xel.@Property
                    .ObjectType = xel.@ObjectType
                    .Units = xel.@PropertyUnits
                    .UnitsType = [Enum].Parse(.UnitsType.GetType, xel.@PropertyUnitsType)
                End With

            End If

            ' the measured disturbance of the feedforward (files saved before it was written don't have it)
            xel = (From xel2 As XElement In data Select xel2 Where xel2.Name = "DisturbanceObjectData").SingleOrDefault

            If Not xel Is Nothing Then

                If m_DisturbanceObjectData Is Nothing Then m_DisturbanceObjectData = New SpecialOps.Helpers.SpecialOpObjectInfo
                With m_DisturbanceObjectData
                    .ID = xel.@ID
                    .Name = xel.@Name
                    .PropertyName = xel.@Property
                    .ObjectType = xel.@ObjectType
                    .Units = xel.@PropertyUnits
                    .UnitsType = [Enum].Parse(.UnitsType.GetType, xel.@PropertyUnitsType)
                End With

            End If

            ' the wild variable of a ratio and the second manipulated variable of a split range (files saved
            ' before them don't have either)
            m_RatioObjectData = ReadObjectData(data, "RatioObjectData")
            m_SplitRangeObjectData = ReadObjectData(data, "SplitRangeObjectData")

            ' the entered setpoint: MyBase.LoadData went through the AdjustValue setter, which would take the saved
            ' setpoint in use - perhaps the last one a ratio computed - as entered. Only the saved element says it.
            m_EnteredSetPoint = Nothing
            Dim entered = (From xel2 As XElement In data Select xel2 Where xel2.Name = "EnteredSetPoint").SingleOrDefault
            If entered IsNot Nothing Then
                Dim v As Double
                If Double.TryParse(entered.Value, Globalization.NumberStyles.Float, ci, v) Then m_EnteredSetPoint = v
            End If

            Return True
        End Function

        Private Shared Function ReadObjectData(data As List(Of XElement), name As String) As SpecialOps.Helpers.SpecialOpObjectInfo
            Dim info As New SpecialOps.Helpers.SpecialOpObjectInfo
            Dim xel = (From xel2 As XElement In data Select xel2 Where xel2.Name = name).SingleOrDefault
            If xel Is Nothing Then Return info
            With info
                .ID = If(xel.@ID, "")
                .Name = If(xel.@Name, "")
                .PropertyName = If(xel.@Property, "")
                .ObjectType = If(xel.@ObjectType, "")
                .Units = If(xel.@PropertyUnits, "")
                If xel.@PropertyUnitsType IsNot Nothing Then .UnitsType = [Enum].Parse(.UnitsType.GetType, xel.@PropertyUnitsType)
            End With
            Return info
        End Function

        Private Shared Function ObjectDataElement(name As String, info As SpecialOps.Helpers.SpecialOpObjectInfo) As XElement
            If info Is Nothing Then info = New SpecialOps.Helpers.SpecialOpObjectInfo
            Return New XElement(name, New XAttribute("ID", If(info.ID, "")),
                                New XAttribute("Name", If(info.Name, "")),
                                New XAttribute("Property", If(info.PropertyName, "")),
                                New XAttribute("ObjectType", If(info.ObjectType, "")),
                                New XAttribute("PropertyUnitsType", info.UnitsType),
                                New XAttribute("PropertyUnits", If(info.Units, "")))
        End Function

        Public Overrides Function SaveData() As System.Collections.Generic.List(Of System.Xml.Linq.XElement)

            Dim elements As System.Collections.Generic.List(Of System.Xml.Linq.XElement) = MyBase.SaveData()
            Dim ci As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

            If m_ManipulatedObjectData Is Nothing Then m_ManipulatedObjectData = New SpecialOpObjectInfo()
            If m_ControlledObjectData Is Nothing Then m_ControlledObjectData = New SpecialOpObjectInfo()
            If m_ReferencedObjectData Is Nothing Then m_ReferencedObjectData = New SpecialOpObjectInfo()
            If m_DisturbanceObjectData Is Nothing Then m_DisturbanceObjectData = New SpecialOpObjectInfo()

            If m_ManipulatedObjectData.ObjectType = Nothing Then m_ManipulatedObjectData.ObjectType = ""
            If m_ControlledObjectData.ObjectType = Nothing Then m_ControlledObjectData.ObjectType = ""
            If m_ReferencedObjectData.ObjectType = Nothing Then m_ReferencedObjectData.ObjectType = ""
            If m_DisturbanceObjectData.ObjectType = Nothing Then m_DisturbanceObjectData.ObjectType = ""

            With elements
                .Add(New XElement("ManipulatedObjectData", New XAttribute("ID", m_ManipulatedObjectData.ID),
                                  New XAttribute("Name", m_ManipulatedObjectData.Name),
                                  New XAttribute("Property", m_ManipulatedObjectData.PropertyName),
                                  New XAttribute("ObjectType", m_ManipulatedObjectData.ObjectType),
                                  New XAttribute("PropertyUnitsType", m_ManipulatedObjectData.UnitsType),
                                  New XAttribute("PropertyUnits", m_ManipulatedObjectData.Units)))
                .Add(New XElement("ControlledObjectData", New XAttribute("ID", m_ControlledObjectData.ID),
                                  New XAttribute("Name", m_ControlledObjectData.Name),
                                  New XAttribute("Property", m_ControlledObjectData.PropertyName),
                                  New XAttribute("ObjectType", m_ControlledObjectData.ObjectType),
                                  New XAttribute("PropertyUnitsType", m_ControlledObjectData.UnitsType),
                                  New XAttribute("PropertyUnits", m_ControlledObjectData.Units)))
                .Add(New XElement("ReferencedObjectData", New XAttribute("ID", m_ReferencedObjectData.ID),
                                  New XAttribute("Name", m_ReferencedObjectData.Name),
                                  New XAttribute("Property", m_ReferencedObjectData.PropertyName),
                                  New XAttribute("ObjectType", m_ReferencedObjectData.ObjectType),
                                  New XAttribute("PropertyUnitsType", m_ReferencedObjectData.UnitsType),
                                  New XAttribute("PropertyUnits", m_ReferencedObjectData.Units)))
                .Add(New XElement("DisturbanceObjectData", New XAttribute("ID", If(m_DisturbanceObjectData.ID, "")),
                                  New XAttribute("Name", If(m_DisturbanceObjectData.Name, "")),
                                  New XAttribute("Property", If(m_DisturbanceObjectData.PropertyName, "")),
                                  New XAttribute("ObjectType", m_DisturbanceObjectData.ObjectType),
                                  New XAttribute("PropertyUnitsType", m_DisturbanceObjectData.UnitsType),
                                  New XAttribute("PropertyUnits", If(m_DisturbanceObjectData.Units, ""))))
                .Add(ObjectDataElement("RatioObjectData", m_RatioObjectData))
                .Add(ObjectDataElement("SplitRangeObjectData", m_SplitRangeObjectData))
                If m_EnteredSetPoint.HasValue Then .Add(New XElement("EnteredSetPoint", m_EnteredSetPoint.Value.ToString("R", ci)))
            End With

            Return elements

        End Function

        ''' <summary>Initializes a new default instance of the <see cref="PIDController"/> class.</summary>
        Public Sub New()
            MyBase.New()
        End Sub

        ''' <summary>
        ''' Initializes a new instance of the <see cref="PIDController"/> class with a name and description.
        ''' </summary>
        ''' <param name="name">The name of this controller.</param>
        ''' <param name="description">A brief description of this controller.</param>
        Public Sub New(ByVal name As String, ByVal description As String)

            MyBase.CreateNew()
            m_ManipulatedObjectData = New SpecialOps.Helpers.SpecialOpObjectInfo
            m_ControlledObjectData = New SpecialOps.Helpers.SpecialOpObjectInfo
            m_ReferencedObjectData = New SpecialOps.Helpers.SpecialOpObjectInfo
            Me.ComponentName = name
            Me.ComponentDescription = description

        End Sub

        ''' <summary>Readable names for the property identifiers, which are the .NET property names.</summary>
        Public Overrides Function GetPropertyDescription(prop As String) As String
            Select Case prop
                Case "Active" : Return L10n.T("Active")
                Case "ManualOverride" : Return L10n.T("Manual Override")
                Case "LastError" : Return L10n.T("Previous Error")
                Case "CurrentError" : Return L10n.T("Current Error")
                Case "CumulativeError" : Return L10n.T("Integral of the Error")
                Case "SetPointAbs" : Return L10n.T("Set Point")
                Case "Kp" : Return L10n.T("Proportional Gain (Kp)")
                Case "Ki" : Return L10n.T("Integral Gain (Ki)")
                Case "Kd" : Return L10n.T("Derivative Gain (Kd)")
                Case "Output" : Return L10n.T("Controller Output (normalized)")
                Case "OutputMin" : Return L10n.T("Controller Output Minimum")
                Case "OutputMax" : Return L10n.T("Controller Output Maximum")
                Case "OutputAbs" : Return L10n.T("Manipulated Variable Value")
                Case "Offset" : Return L10n.T("Manipulated Variable at Zero Output")
                Case "ManipulatedVariableSpan" : Return L10n.T("Manipulated Variable Span")
                Case "Ratio" : Return L10n.T("Ratio to the Wild Variable")
                Case "RatioBias" : Return L10n.T("Ratio Bias")
                Case "SplitPoint" : Return L10n.T("Split Point")
                Case "SplitFirstAtMinimum" : Return L10n.T("First Manipulated Variable at Minimum Output")
                Case "SplitFirstAtSplit" : Return L10n.T("First Manipulated Variable at the Split Point")
                Case "SplitSecondAtSplit" : Return L10n.T("Second Manipulated Variable at the Split Point")
                Case "SplitSecondAtMaximum" : Return L10n.T("Second Manipulated Variable at Maximum Output")
                Case "OnOffControl" : Return L10n.T("On-Off Control")
                Case "OnOffSwitchHigh" : Return L10n.T("On-Off High Switch Point")
                Case "OnOffSwitchLow" : Return L10n.T("On-Off Low Switch Point")
                Case "OnOffOutputHigh" : Return L10n.T("On-Off Output at the High Switch")
                Case "OnOffOutputLow" : Return L10n.T("On-Off Output at the Low Switch")
                Case Else : Return MyBase.GetPropertyDescription(prop)
            End Select
        End Function

        Public Overrides Function GetPropertyValue(ByVal prop As String, Optional ByVal su As Interfaces.IUnitsOfMeasure = Nothing) As Object
            Dim val0 As Object = MyBase.GetPropertyValue(prop, su)

            If Not val0 Is Nothing Then
                Return val0
            Else
                Select Case prop
                    Case "ManualOverride"
                        Return ManualOverride
                    Case "Active"
                        Return Active
                    Case "LastError"
                        Return LastError
                    Case "CurrentError"
                        Return CurrentError
                    Case "CumulativeError"
                        Return CumulativeError
                    Case "SetPointAbs"
                        Return AdjustValue
                    Case "Kp"
                        Return Kp
                    Case "Ki"
                        Return Ki
                    Case "Kd"
                        Return Kd
                    Case "Offset"
                        Return Offset
                    Case "ManipulatedVariableSpan"
                        Return ManipulatedVariableSpan
                    Case "Output"
                        Return Output
                    Case "OutputMin"
                        Return OutputMin
                    Case "OutputMax"
                        Return OutputMax
                    Case "OutputAbs"
                        Return OutputAbs
                    Case "Offset"
                        Return Offset
                    Case "ManipulatedVariableSpan"
                        Return ManipulatedVariableSpan
                    Case "Ratio"
                        Return Ratio
                    Case "RatioBias"
                        Return RatioBias
                    Case "SplitPoint"
                        Return SplitPoint
                    Case "SplitFirstAtMinimum"
                        Return SplitFirstAtMinimum
                    Case "SplitFirstAtSplit"
                        Return SplitFirstAtSplit
                    Case "SplitSecondAtSplit"
                        Return SplitSecondAtSplit
                    Case "SplitSecondAtMaximum"
                        Return SplitSecondAtMaximum
                    Case "OnOffControl"
                        Return OnOffControl
                    Case "OnOffSwitchHigh"
                        Return OnOffSwitchHigh
                    Case "OnOffSwitchLow"
                        Return OnOffSwitchLow
                    Case "OnOffOutputHigh"
                        Return OnOffOutputHigh
                    Case "OnOffOutputLow"
                        Return OnOffOutputLow
                    Case Else
                        Return Nothing
                End Select
            End If
        End Function

        Public Overloads Overrides Function GetProperties(ByVal proptype As Interfaces.Enums.PropertyType) As String()
            Dim i As Integer = 0
            Dim proplist As New ArrayList
            Dim basecol = MyBase.GetProperties(proptype)
            If basecol.Length > 0 Then proplist.AddRange(basecol)
            proplist.Add("Active")
            proplist.Add("ManualOverride")
            proplist.Add("LastError")
            proplist.Add("CurrentError")
            proplist.Add("CumulativeError")
            proplist.Add("SetPointAbs")
            proplist.Add("Kp")
            proplist.Add("Ki")
            proplist.Add("Kd")
            proplist.Add("Output")
            proplist.Add("OutputMin")
            proplist.Add("OutputMax")
            proplist.Add("OutputAbs")
            proplist.Add("Offset")
            proplist.Add("ManipulatedVariableSpan")
            proplist.Add("Ratio")
            proplist.Add("RatioBias")
            proplist.Add("SplitPoint")
            proplist.Add("SplitFirstAtMinimum")
            proplist.Add("SplitFirstAtSplit")
            proplist.Add("SplitSecondAtSplit")
            proplist.Add("SplitSecondAtMaximum")
            proplist.Add("OnOffControl")
            proplist.Add("OnOffSwitchHigh")
            proplist.Add("OnOffSwitchLow")
            proplist.Add("OnOffOutputHigh")
            proplist.Add("OnOffOutputLow")
            Return proplist.ToArray(GetType(System.String))
            proplist = Nothing
        End Function

        Public Overrides Function SetPropertyValue(ByVal prop As String, ByVal propval As Object, Optional ByVal su As Interfaces.IUnitsOfMeasure = Nothing) As Boolean

            If MyBase.SetPropertyValue(prop, propval, su) Then Return True

            Select Case prop
                Case "ManualOverride"
                    ManualOverride = propval
                Case "Active"
                    Active = propval
                Case "SetPointAbs"
                    'when another controller drives the setpoint (a cascade master, or a controller that manipulates
                    'it), every write is the setpoint in use, since that controller replaces it at the next step;
                    'otherwise a write from an event or a script enters a setpoint
                    If SetPointDrivenByAController() Then m_AdjustValue = propval Else AdjustValue = propval
                Case "OutputMin"
                    OutputMin = propval
                Case "OutputMax"
                    OutputMax = propval
                Case "Kp"
                    Kp = propval
                Case "Ki"
                    Ki = propval
                Case "Kd"
                    Kd = propval
                Case "Offset"
                    Offset = propval
                Case "ManipulatedVariableSpan"
                    ManipulatedVariableSpan = propval
                Case "Ratio"
                    Ratio = Convert.ToDouble(propval)
                Case "RatioBias"
                    RatioBias = Convert.ToDouble(propval)
                Case "SplitPoint"
                    SplitPoint = Convert.ToDouble(propval)
                Case "SplitFirstAtMinimum"
                    SplitFirstAtMinimum = Convert.ToDouble(propval)
                Case "SplitFirstAtSplit"
                    SplitFirstAtSplit = Convert.ToDouble(propval)
                Case "SplitSecondAtSplit"
                    SplitSecondAtSplit = Convert.ToDouble(propval)
                Case "SplitSecondAtMaximum"
                    SplitSecondAtMaximum = Convert.ToDouble(propval)
                Case "OnOffControl"
                    OnOffControl = Convert.ToBoolean(propval)
                Case "OnOffSwitchHigh"
                    OnOffSwitchHigh = Convert.ToDouble(propval)
                Case "OnOffSwitchLow"
                    OnOffSwitchLow = Convert.ToDouble(propval)
                Case "OnOffOutputHigh"
                    OnOffOutputHigh = Convert.ToDouble(propval)
                Case "OnOffOutputLow"
                    OnOffOutputLow = Convert.ToDouble(propval)
                Case "OutputAbs"
                    'the output in the manipulated variable's own units: in manual it is what the controller
                    'holds and writes to the manipulated object at every step
                    OutputAbs = propval
                    If ManipulatedObjectData IsNot Nothing Then
                        MVValue = SystemsOfUnits.Converter.ConvertToSI(ManipulatedObjectData.Units, Convert.ToDouble(propval))
                    Else
                        MVValue = Convert.ToDouble(propval)
                    End If
                Case Else
                    Return False
            End Select
            Return True
        End Function

        Public Overrides Function GetPropertyUnit(ByVal prop As String, Optional ByVal su As Interfaces.IUnitsOfMeasure = Nothing) As String
            Dim u0 As String = MyBase.GetPropertyUnit(prop, su)

            If u0 <> "NF" Then
                Return u0
            Else
                Return ""
            End If
        End Function

        ''' <summary>Returns the raw bytes of the icon image for this controller.</summary>
        ''' <returns>A byte array containing the PNG image data for the icon.</returns>
        Public Overrides Function GetIconBitmapBytes() As Byte()

            Return GetBytesFromResource("DWSIM.UnitOperations.control_panel.png")

        End Function

        ''' <summary>Returns the localized description string for this controller type.</summary>
        ''' <returns>A translated description string identifying this controller type.</returns>
        Public Overrides Function GetDisplayDescription() As String
            Return ResMan.GetLocalString("PID_Desc")
        End Function

        ''' <summary>Returns the localized display name for this controller type.</summary>
        ''' <returns>A translated name string for this controller type.</returns>
        Public Overrides Function GetDisplayName() As String
            Return ResMan.GetLocalString("PID_Name")
        End Function

        ''' <summary>Gets a value indicating whether this controller is compatible with mobile interfaces.</summary>
        Public Overrides ReadOnly Property MobileCompatible As Boolean
            Get
                Return True
            End Get
        End Property

        Private InitializeFromMV As Boolean = False

        ''' <summary>
        ''' Resets the controller and makes its first step start from the manipulated variable as it is now:
        ''' the output is read back from the valve opening (or whatever the controller moves) and the
        ''' integral term is set to hold it, the same handover as leaving manual. A run that starts from a
        ''' stored flowsheet state continues from the opening the state carries, whatever the tuning.
        ''' </summary>
        Public Sub StartFromManipulatedVariable()
            Reset()
            InitializeFromMV = True
        End Sub

        ''' <summary>
        ''' True when another controller drives this controller's setpoint: the cascade master chosen for it, or an
        ''' active PID, Python or MPC controller whose manipulated variable is this controller's SetPointAbs. A write
        ''' to the setpoint is then the setpoint in use, and <see cref="EnteredSetPoint"/> is left alone.
        ''' </summary>
        Private Function SetPointDrivenByAController() As Boolean
            If CascadeMasterID <> "" Then Return True
            Dim fs = FlowSheet
            If fs Is Nothing Then Return False
            Dim drives = Function(data As Interfaces.ISpecialOpObjectInfo)
                             Return data IsNot Nothing AndAlso data.ID = Name AndAlso data.PropertyName = "SetPointAbs"
                         End Function
            For Each obj In fs.SimulationObjects.Values
                If obj Is Me Then Continue For
                Dim pid = TryCast(obj, PIDController)
                If pid IsNot Nothing AndAlso pid.Active AndAlso drives(pid.ManipulatedObjectData) Then Return True
                Dim py = TryCast(obj, PythonController)
                If py IsNot Nothing AndAlso py.Active AndAlso drives(py.ManipulatedObjectData) Then Return True
                Dim mpc = TryCast(obj, MPCController)
                If mpc IsNot Nothing AndAlso mpc.Active AndAlso
                    mpc.ManipulatedVariables.Any(Function(v) v.ObjectID = Name AndAlso v.PropertyName = "SetPointAbs") Then Return True
            Next
            Return False
        End Function

        ''' <summary>
        ''' Clears the controller state: the P, I and D terms, the errors, the output, the derivative filter,
        ''' the histories and <see cref="BaseSP"/>. Tuning, limits and the setpoint are kept.
        ''' </summary>
        Public Sub Reset()

            PTerm = 0.0
            ITerm = 0.0
            DTerm = 0.0

            LastError = 0.0

            Output = 0.0

            CumulativeError = 0.0

            FilteredDerivative = 0.0
            LastPV = 0.0
            LastSetPoint = Nothing
            WasManualOverride = False

            FeedforwardFilterState = 0.0
            LastFeedforwardInput = 0.0
            FeedforwardReference = 0.0
            FeedforwardInitialized = False
            FeedforwardWarned = False

            OnOffState = Nothing
            RatioCascadeWarned = False
            RatioMissingWarned = False
            SplitLimitsWarned = False
            OnOffSwitchWarned = False

            PVHistory.Clear()
            MVHistory.Clear()
            SPHistory.Clear()

            BaseSP = Nothing

            'a ratio or a cascade master left the last setpoint it computed: the next run starts from the entered one
            If m_EnteredSetPoint.HasValue Then m_AdjustValue = m_EnteredSetPoint.Value

        End Sub

        ''' <summary>
        ''' Estimates starting values for the tuning from the current error and the current integrator time
        ''' step: Kp and Kd are set from the mid-point of the output range, and Ki is set to zero.
        ''' </summary>
        Public Sub EstimateParameters()

            Dim integratorID = FlowSheet.DynamicsManager.ScheduleList(FlowSheet.DynamicsManager.CurrentSchedule).CurrentIntegrator
            Dim integrator = FlowSheet.DynamicsManager.IntegratorList(integratorID)

            Dim timestep = integrator.IntegrationStep.TotalSeconds
            'in real time the plant moves with the real-time step, and so must the controller
            If integrator.RealTime Then timestep = Convert.ToDouble(integrator.RealTimeStepMs) / 1000.0
            'the controllers run every CalculationRateControl steps
            timestep *= Math.Max(1, integrator.CalculationRateControl)

            Dim ControlledObject = GetFlowsheet.SimulationObjects.Values.Where(Function(x) x.Name = ControlledObjectData.ID).SingleOrDefault

            Dim ManipulatedObject = GetFlowsheet.SimulationObjects.Values.Where(Function(x) x.Name = ManipulatedObjectData.ID).SingleOrDefault

            ' Nothing to estimate from when either link is unresolved - see UpdateVars.
            If ControlledObject Is Nothing Or ManipulatedObject Is Nothing Then Exit Sub

            Dim CurrentValue = SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(ControlledObjectData.Units, ControlledObject.GetPropertyValue(ControlledObjectData.PropertyName))

            Dim CurrentManipulatedValue = SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(ManipulatedObjectData.Units, ManipulatedObject.GetPropertyValue(ManipulatedObjectData.PropertyName))

            Dim BaseSP = Math.Abs(AdjustValue)

            Dim CurrentError = (CurrentValue - AdjustValue) / BaseSP

            Dim delta_error = 0.01 * CurrentError

            Dim newout As Double

            newout = (OutputMin + OutputMax) / 2

            Dim pidout, dterm As Double

            If Not ReverseActing Then
                pidout = 1.0 - newout / BaseSP
            Else
                pidout = newout / BaseSP - 1.0
            End If

            If Math.Abs(CurrentError) > 0.0 Then dterm = delta_error / timestep

            Ki = 0.0

            If Math.Abs(CurrentError) > 0.0 Then

                Kp = (newout - Offset / BaseSP) * 0.9 / Math.Abs(CurrentError)

            Else

                Kp = 0.0

            End If

            If Math.Abs(dterm) > 0.0 Then

                Kd = (newout - Offset / BaseSP) * 0.1 / Math.Abs(dterm)

            Else

                Kd = 0.0

            End If

        End Sub

        ''' <summary>
        ''' Reads the setpoint, the process variable and, in automatic mode, the manipulated variable from the
        ''' flowsheet into <see cref="SPValue"/>, <see cref="PVValue"/> (both in display units) and <see
        ''' cref="MVValue"/> (in SI), and resolves
        ''' <see cref="ManipulatedObject"/>. Leaves the values unchanged when the controller is not fully
        ''' configured.
        ''' </summary>
        Public Sub UpdateVars()

            ' An unconfigured controller (freshly added, or one being drawn on the flowsheet before its
            ' objects are set) has no controlled/manipulated data, or an id that resolves to nothing.
            ' Leave the last known SP/PV/MV instead of dereferencing Nothing, which otherwise surfaced as
            ' "Error drawing PID-1: Object reference not set to an instance of an object" beside the icon.
            If ControlledObjectData Is Nothing OrElse ManipulatedObjectData Is Nothing Then Exit Sub

            Dim controlled = GetFlowsheet.SimulationObjects.Values.Where(Function(x) x.Name = ControlledObjectData.ID).SingleOrDefault

            Dim manipulated = GetFlowsheet.SimulationObjects.Values.Where(Function(x) x.Name = ManipulatedObjectData.ID).SingleOrDefault

            ' Keep the resolved object on the property, not only in a local: the last line of Calculate()
            ' writes the new MV through Me.ManipulatedObject, and nothing but the object editors ever
            ' assigned it. A controller driven from the Automation API or from MCP, or restored from a
            ' file whose editor was never opened, dereferenced Nothing there.
            ManipulatedObject = TryCast(manipulated, SharedClasses.UnitOperations.BaseClass)
            ControlledObject = TryCast(controlled, SharedClasses.UnitOperations.BaseClass)

            ' A linked object can be gone: deleted after the controller was pointed at it, or saved
            ' with an ID that no longer resolves (a file cloned from another one keeps the old GUIDs).
            ' The graphic calls this on every repaint, so dereferencing Nothing here killed the whole
            ' UI - leave the last known reading in place and let the block report itself uncalculated.
            If controlled Is Nothing Or manipulated Is Nothing Then
                SPValue = AdjustValue
                Return
            End If

            If controlled Is Nothing OrElse manipulated Is Nothing Then Exit Sub

            Dim CurrentValue = SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(ControlledObjectData.Units, controlled.GetPropertyValue(ControlledObjectData.PropertyName))

            SPValue = AdjustValue

            PVValue = CurrentValue

            ' In manual the MV is what the operator asked for, not what the valve reports: refreshing it
            ' from the manipulated object here threw the operator's value away before Calculate could use it.
            ' MVValue is in SI, as the manipulated object reports it and as Calculate writes it back.
            If Not ManualOverride Then MVValue = CDbl(manipulated.GetPropertyValue(ManipulatedObjectData.PropertyName))

            ' With a split range the first manipulated variable alone doesn't say where the output is: MVValue holds the
            ' output that puts both where they are, which is what the manual branch of Calculate starts from (the
            ' drawing calls this on every redraw, and an operator ticking Manual otherwise sent the first valve's
            ' opening through the map as if it were the output - DanWBR/dwsim11#175).
            If Not ManualOverride Then
                Dim second = SecondManipulatedObject()
                If second IsNot Nothing Then
                    Dim first = SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(ManipulatedObjectData.Units, MVValue)
                    Dim other = SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(m_SplitRangeObjectData.Units,
                        Convert.ToDouble(second.GetPropertyValue(m_SplitRangeObjectData.PropertyName)))
                    MVValue = SharedClasses.SystemsOfUnits.Converter.ConvertToSI(ManipulatedObjectData.Units, SplitInverse(first, other))
                End If
            End If

        End Sub


        Public Overrides Sub Calculate(Optional args As Object = Nothing)

            ' Calculates PID value for given reference feedback
            ' u(t) = K_p e(t) + K_i \int_{0}^{t} e(t)dt + K_d {de}/{dt}

            UpdateVars()

            ' An unresolved link is a configuration error, not a crash: the solver catches this per
            ' object, marks the block with an error status and carries on with the rest of the
            ' flowsheet. Without it the run ended on a NullReferenceException from the SetPropertyValue
            ' on the last line. Checked before the integrator lookup so the message names the broken
            ' link rather than the dynamics schedule the lookup would fail on first.
            If ControlledObject Is Nothing Then
                Throw New Exception("The controlled object '" + ControlledObjectData.Name +
                                    "' is not on the flowsheet. Point the controller at an existing object.")
            End If

            If ManipulatedObject Is Nothing Then
                Throw New Exception("The manipulated object '" + ManipulatedObjectData.Name +
                                    "' is not on the flowsheet. Point the controller at an existing object.")
            End If

            Dim integratorID = FlowSheet.DynamicsManager.ScheduleList(FlowSheet.DynamicsManager.CurrentSchedule).CurrentIntegrator
            Dim integrator = FlowSheet.DynamicsManager.IntegratorList(integratorID)

            Dim timestep = integrator.IntegrationStep.TotalSeconds
            'in real time the plant moves with the real-time step, and so must the controller
            If integrator.RealTime Then timestep = Convert.ToDouble(integrator.RealTimeStepMs) / 1000.0
            'the controllers run every CalculationRateControl steps
            timestep *= Math.Max(1, integrator.CalculationRateControl)

            If CascadeMasterID <> "" Then
                Try
                    Dim master = DirectCast(FlowSheet.SimulationObjects.Values.Where(
                        Function(x) x.Name = CascadeMasterID).SingleOrDefault(), PIDController)
                    If master IsNot Nothing Then
                        m_AdjustValue = master.OutputAbs
                    End If
                Catch
                End Try
            End If

            'ratio control: the setpoint follows the wild variable, read in this step, so the loop sees a change
            'of the wild variable in the same step; a cascade master, when there is one, keeps the setpoint
            If RatioActive Then
                If CascadeMasterID <> "" Then
                    If Not RatioCascadeWarned Then
                        RatioCascadeWarned = True
                        FlowSheet?.ShowMessage(L10n.T("{0}: the controller has both a cascade master and a ratio variable; the cascade master sets the setpoint and the ratio is not used.", GraphicObject?.Tag),
                            Interfaces.IFlowsheet.MessageType.Warning)
                    End If
                Else
                    Dim wild = FlowSheet.SimulationObjects.Values.Where(Function(x) x.Name = m_RatioObjectData.ID).SingleOrDefault()
                    If wild IsNot Nothing Then
                        Dim wildValue = SystemsOfUnits.Converter.ConvertFromSI(m_RatioObjectData.Units,
                            wild.GetPropertyValue(m_RatioObjectData.PropertyName))
                        m_AdjustValue = Ratio * wildValue + RatioBias
                    ElseIf Not RatioMissingWarned Then
                        RatioMissingWarned = True
                        FlowSheet?.ShowMessage(L10n.T("{0}: the ratio variable's object is no longer in the flowsheet; the setpoint stays at {1}.", GraphicObject?.Tag, AdjustValue.ToString(Globalization.CultureInfo.InvariantCulture)),
                            Interfaces.IFlowsheet.MessageType.Warning)
                    End If
                End If
            End If

            SPValue = AdjustValue

            'the error is normalized by the first setpoint. A ratio takes the setpoint entered for the controller
            'instead, when one was entered: the scale its tuning was made for, the same in every run whatever the wild
            'variable is when the run starts. When neither gives a scale (a ratio whose first setpoint is 0 and nothing
            'entered, or a fixed setpoint of 0) the scale is 1, and the first setpoint away from zero becomes the base,
            'the integral, the error and the histories carried over to it - with a span the output doesn't move;
            'without one the output is (1 -/+ normalized output) times the base, and it moves to the new base
            If BaseSP Is Nothing AndAlso RatioActive AndAlso CascadeMasterID = "" AndAlso
                m_EnteredSetPoint.GetValueOrDefault() <> 0.0 Then
                BaseSP = Math.Abs(m_EnteredSetPoint.Value)
            ElseIf BaseSP Is Nothing OrElse (BaseSP.Value = 0.0 AndAlso AdjustValue <> 0.0) Then
                Dim newBase = Math.Abs(AdjustValue)
                If BaseSP.HasValue AndAlso newBase > 0.0 Then
                    ITerm /= newBase
                    CurrentError /= newBase
                    LastPV /= newBase
                    FilteredDerivative /= newBase
                End If
                BaseSP = newBase
            End If
            Dim scale = ErrorScale()

            SPHistory.Add(AdjustValue / scale)

            PVHistory.Add(PVValue / scale)

            Dim prevPV = LastPV
            LastPV = PVValue / scale

            LastError = CurrentError

            CurrentError = (PVValue - AdjustValue) / scale

            CumulativeError += Math.Abs(CurrentError)

            Dim beta = SetpointWeightP

            'integral and derivative times of the ISA and series forms
            Dim Ti As Double = If(Ki > 0, Kp / Ki, 1.0E+20)
            Dim Td As Double = If(Kp > 0, Kd / Kp, 0.0)

            'series (interacting) form: Kp (1 + 1/(Ti s)) (1 + Td s) = Kp [(1 + Td/Ti) + 1/(Ti s) + Td s], so the
            'proportional action carries the interaction factor 1 + Td/Ti and the I and D actions are those of
            'the ISA form with the same Kp, Ti and Td
            Dim seriesFactor As Double = 1.0
            If PIDForm = 2 AndAlso Kp > 0 AndAlso Ki > 0 Then seriesFactor = 1.0 + Td / Ti

            PTerm = Kp * seriesFactor * beta * CurrentError

            Dim rawDerivative As Double = 0.0

            If UseDerivativeOnPV Then
                'the error is (PV - SP) / BaseSP, so on a constant setpoint its change is the change of PV / BaseSP
                If prevPV <> 0.0 Then rawDerivative = (LastPV - prevPV) / timestep
            Else
                Dim delta_error = CurrentError - LastError
                'derivative setpoint weight gamma: the derivative acts on (PV - gamma SP) / BaseSP, which is the
                'error plus (1 - gamma) SP / BaseSP, so its change adds (1 - gamma) times the setpoint change
                If SetpointWeightD <> 1.0 AndAlso LastSetPoint.HasValue Then
                    delta_error += (1.0 - SetpointWeightD) * (AdjustValue - LastSetPoint.Value) / scale
                End If
                If Math.Abs(LastError) > 0.0 Then rawDerivative = delta_error / timestep
            End If

            LastSetPoint = AdjustValue

            Dim alpha = DerivativeFilterCoefficient
            If alpha > 0.0 AndAlso alpha < 1.0 Then
                FilteredDerivative = alpha * FilteredDerivative + (1.0 - alpha) * rawDerivative
                DTerm = FilteredDerivative
            Else
                DTerm = rawDerivative
            End If

            Dim integralBeforeStep = ITerm
            ITerm += CurrentError * timestep

            If ITerm < -WindupGuard Then
                ITerm = -WindupGuard
            ElseIf ITerm > WindupGuard Then
                ITerm = WindupGuard
            End If

            If InitializeFromMV Then
                InitializeFromMV = False
                If Not ManualOverride AndAlso ManipulatedObject IsNot Nothing Then
                    Dim mvNow = SystemsOfUnits.Converter.ConvertFromSI(ManipulatedObjectData.Units,
                        ManipulatedObject.GetPropertyValue(ManipulatedObjectData.PropertyName))
                    Dim second = SecondManipulatedObject()
                    If second IsNot Nothing Then
                        mvNow = SplitInverse(mvNow, SystemsOfUnits.Converter.ConvertFromSI(m_SplitRangeObjectData.Units,
                            second.GetPropertyValue(m_SplitRangeObjectData.PropertyName)))
                    End If
                    If ManipulatedVariableSpan > 0.0 Then
                        Output = If(ReverseActing, (mvNow - Offset) / ManipulatedVariableSpan, (Offset - mvNow) / ManipulatedVariableSpan)
                    ElseIf ReverseActing Then
                        Output = mvNow / scale - 1.0
                    Else
                        Output = 1.0 - mvNow / scale
                    End If
                    WasManualOverride = True
                End If
            End If

            If Not ManualOverride Then

                If WasManualOverride Then
                    Dim manualOutput = Output
                    Dim pContrib = PTerm
                    Dim dContrib = Kd * DTerm
                    Dim handoverBias = If(ManipulatedVariableSpan > 0.0, 0.0, Offset / scale)
                    ITerm = (manualOutput - handoverBias - pContrib - dContrib) / Math.Max(Ki, 1.0E-20)
                    If ITerm < -WindupGuard Then ITerm = -WindupGuard
                    If ITerm > WindupGuard Then ITerm = WindupGuard
                    integralBeforeStep = ITerm
                    WasManualOverride = False
                End If

                If Not OnOffControl Then

                    ' with a span, the bias is applied on the manipulated variable's own scale further down,
                    ' so it must not be folded into the dimensionless controller output here
                    Dim bias As Double = If(ManipulatedVariableSpan > 0.0, 0.0, Offset / scale)

                    'with Ti = Kp / Ki and Td = Kd / Kp, the ISA form Kp (beta e + ITerm / Ti + Td DTerm) is
                    'PTerm + Ki ITerm + Kd DTerm, which stays finite at Kp = 0; the series form differs only by the
                    'interaction factor already in PTerm
                    Output = PTerm + Ki * ITerm + Kd * DTerm + bias

                    Dim ffOutput As Double = 0.0

                    If FeedforwardGain <> 0 AndAlso Not FeedforwardActive AndAlso Not FeedforwardWarned Then
                        FeedforwardWarned = True
                        FlowSheet?.ShowMessage(L10n.T("{0}: the feedforward gain is {1}, but the controller doesn't have a measured disturbance, so the feedforward doesn't act. Choose the disturbance in the controller's editor.", GraphicObject?.Tag, FeedforwardGain.ToString(Globalization.CultureInfo.InvariantCulture)),
                            Interfaces.IFlowsheet.MessageType.Warning)
                    End If

                    If FeedforwardActive Then
                        Try
                            Dim dvObj = FlowSheet.SimulationObjects.Values.Where(
                                Function(x) x.Name = m_DisturbanceObjectData.ID).SingleOrDefault()
                            If dvObj IsNot Nothing Then
                                Dim dvVal = SystemsOfUnits.Converter.ConvertFromSI(
                                    m_DisturbanceObjectData.Units,
                                    dvObj.GetPropertyValue(m_DisturbanceObjectData.PropertyName))

                                'the first reading is the reference, so the feedforward starts at zero; it then holds
                                'gain times the deviation from it, as the PID output is positional
                                If Not FeedforwardInitialized Then
                                    FeedforwardReference = dvVal
                                    FeedforwardInitialized = True
                                End If
                                Dim dvDeviation = dvVal - FeedforwardReference

                                If FeedforwardLagTime > 0 Then
                                    Dim alphaFF = Math.Exp(-timestep / FeedforwardLagTime)
                                    FeedforwardFilterState = alphaFF * FeedforwardFilterState + (1.0 - alphaFF) * dvDeviation
                                    If FeedforwardLeadTime > 0 Then
                                        'lead-lag (Tlead s + 1)/(Tlag s + 1) = Tlead/Tlag + (1 - Tlead/Tlag)/(Tlag s + 1):
                                        'a direct share of the input plus the rest through the same lag
                                        Dim leadRatio = FeedforwardLeadTime / FeedforwardLagTime
                                        ffOutput = FeedforwardGain * (leadRatio * dvDeviation + (1.0 - leadRatio) * FeedforwardFilterState)
                                    Else
                                        ffOutput = FeedforwardGain * FeedforwardFilterState
                                    End If
                                ElseIf FeedforwardLeadTime > 0 Then
                                    'lead without a lag, Tlead s + 1, with a backward difference
                                    ffOutput = FeedforwardGain * (dvDeviation + FeedforwardLeadTime * (dvDeviation - LastFeedforwardInput) / timestep)
                                Else
                                    ffOutput = FeedforwardGain * dvDeviation
                                End If
                                LastFeedforwardInput = dvDeviation
                            End If
                        Catch
                        End Try
                    End If

                    If ManipulatedVariableSpan > 0.0 Then
                        If Not ReverseActing Then
                            OutputAbs = Offset - Output * ManipulatedVariableSpan + ffOutput
                        Else
                            OutputAbs = Offset + Output * ManipulatedVariableSpan + ffOutput
                        End If
                    ElseIf Not ReverseActing Then
                        OutputAbs = (1.0 - Output) * scale + ffOutput
                    Else
                        OutputAbs = (1.0 + Output) * scale + ffOutput
                    End If

                    'Do not accumulate an integral change that pushes an already saturated actuator
                    'further into its limit. Integration in the recovery direction remains enabled.
                    Dim integralGain = Ki
                    If PIDForm <> 0 Then integralGain = Kp / If(Ki > 0, Kp / Ki, 1.0E+20)
                    Dim integralChange = integralGain * (ITerm - integralBeforeStep)
                    Dim outputScale = If(ManipulatedVariableSpan > 0.0, ManipulatedVariableSpan, scale) * If(ReverseActing, 1.0, -1.0)
                    Dim absoluteChange = integralChange * outputScale
                    If (OutputAbs > OutputMax AndAlso absoluteChange > 0.0) OrElse
                       (OutputAbs < OutputMin AndAlso absoluteChange < 0.0) Then
                        ITerm = integralBeforeStep
                        Output -= integralChange
                        OutputAbs -= absoluteChange
                    End If

                    If OutputAbs > OutputMax Then OutputAbs = OutputMax

                    If OutputAbs < OutputMin Then OutputAbs = OutputMin

                Else

                    'on-off: the output switches at the two switch points and keeps its value between them; before the
                    'process variable first reaches one, the manipulated variables stay where they are
                    If OnOffSwitchHigh <= OnOffSwitchLow Then
                        'switch points the wrong way round: the output holds until they are corrected
                        If Not OnOffSwitchWarned Then
                            OnOffSwitchWarned = True
                            FlowSheet?.ShowMessage(L10n.T("{0}: the on-off high switch point ({1}) is not above the low switch point ({2}); the output holds its value until they are corrected.", GraphicObject?.Tag, OnOffSwitchHigh.ToString(Globalization.CultureInfo.InvariantCulture), OnOffSwitchLow.ToString(Globalization.CultureInfo.InvariantCulture)),
                                Interfaces.IFlowsheet.MessageType.Warning)
                        End If
                    ElseIf PVValue >= OnOffSwitchHigh Then
                        OnOffState = OnOffOutputHigh
                    ElseIf PVValue <= OnOffSwitchLow Then
                        OnOffState = OnOffOutputLow
                    End If
                    If OnOffState.HasValue Then
                        OutputAbs = Math.Max(OutputMin, Math.Min(OutputMax, OnOffState.Value))
                    Else
                        'MVValue is the output that puts the manipulated variables where they are (UpdateVars)
                        OutputAbs = SystemsOfUnits.Converter.ConvertFromSI(ManipulatedObjectData.Units, MVValue)
                    End If
                    Output = NormalizedOutput(OutputAbs)
                    'the PID law is not acting: its integral stays where it was, and when on-off is switched off the PID
                    'takes over from this output, as it does from manual
                    ITerm = integralBeforeStep
                    WasManualOverride = True

                End If

                MVValue = SystemsOfUnits.Converter.ConvertToSI(ManipulatedObjectData.Units, OutputAbs)

            Else

                WasManualOverride = True

                OutputAbs = SystemsOfUnits.Converter.ConvertFromSI(ManipulatedObjectData.Units, MVValue)

                Output = NormalizedOutput(OutputAbs)

            End If

            MVHistory.Add(Output)

            'split range: the output is mapped onto the two manipulated variables, each in its own units
            Dim firstSI = MVValue
            Dim secondObject = SecondManipulatedObject()
            If secondObject IsNot Nothing AndAlso Not SplitLimitsWarned AndAlso
                ((OutputMin <= -1000.0 AndAlso OutputMax >= 1000.0) OrElse SplitPoint <= OutputMin OrElse SplitPoint >= OutputMax) Then
                SplitLimitsWarned = True
                FlowSheet?.ShowMessage(L10n.T("{0}: the split range is spread over the output limits {1} to {2}, with the split point at {3}; set the minimum and maximum output to the range the split is meant for (0 and 100 for valve openings).", GraphicObject?.Tag, OutputMin.ToString(Globalization.CultureInfo.InvariantCulture), OutputMax.ToString(Globalization.CultureInfo.InvariantCulture), SplitPoint.ToString(Globalization.CultureInfo.InvariantCulture)),
                    Interfaces.IFlowsheet.MessageType.Warning)
            End If
            If secondObject IsNot Nothing Then
                firstSI = SystemsOfUnits.Converter.ConvertToSI(ManipulatedObjectData.Units, SplitFirstValue(OutputAbs))
                secondObject.SetPropertyValue(m_SplitRangeObjectData.PropertyName,
                    SystemsOfUnits.Converter.ConvertToSI(m_SplitRangeObjectData.Units, SplitSecondValue(OutputAbs)))
            End If

            ManipulatedObject.SetPropertyValue(ManipulatedObjectData.PropertyName, firstSI)

        End Sub

        ''' <summary>The normalized controller output that gives an absolute output, by the action and the span.</summary>
        Private Function NormalizedOutput(outputAbs As Double) As Double
            If ManipulatedVariableSpan > 0.0 Then
                Return If(ReverseActing, (outputAbs - Offset) / ManipulatedVariableSpan, (Offset - outputAbs) / ManipulatedVariableSpan)
            ElseIf Not ReverseActing Then
                Return 1.0 - outputAbs / ErrorScale()
            Else
                Return outputAbs / ErrorScale() - 1.0
            End If
        End Function

        ''' <summary>What the error is divided by: <see cref="BaseSP"/>, or 1 while it is zero or not set yet.</summary>
        Private Function ErrorScale() As Double
            Return If(BaseSP.GetValueOrDefault() > 0.0, BaseSP.Value, 1.0)
        End Function

        ''' <summary>The second manipulated object of a split range, or Nothing without one.</summary>
        Private Function SecondManipulatedObject() As Interfaces.ISimulationObject
            If Not SplitRangeActive Then Return Nothing
            Return FlowSheet.SimulationObjects.Values.Where(Function(x) x.Name = m_SplitRangeObjectData.ID).SingleOrDefault()
        End Function

        ''' <summary>
        ''' Builds the history chart with the normalized setpoint, process variable and controller output per
        ''' control step.
        ''' </summary>
        ''' <param name="name">The chart name, shown as the subtitle ("History").</param>
        ''' <returns>An OxyPlot <c>PlotModel</c> with the SP, PV and MV series.</returns>
        Public Overrides Function GetChartModel(name As String) As Object

            Dim model = New PlotModel() With {.Subtitle = name, .Title = GraphicObject.Tag}

            Dim xavals = New List(Of Double)
            For i = 0 To PVHistory.Count - 1
                xavals.Add(i)
            Next

            model.TitleFontSize = 12
            model.SubtitleFontSize = 10

            model.Axes.Add(New LinearAxis() With {
                .MajorGridlineStyle = LineStyle.Dash,
                .MinorGridlineStyle = LineStyle.Dot,
                .Position = AxisPosition.Bottom,
                .FontSize = 10,
                .Title = "Step"
            })

            model.Axes.Add(New LinearAxis() With {
                .MajorGridlineStyle = LineStyle.Dash,
                .MinorGridlineStyle = LineStyle.Dot,
                .Position = AxisPosition.Left,
                .FontSize = 10,
                .Title = "SP/PV",
                .Key = "0"
            })

            model.Axes.Add(New LinearAxis() With {
                .MajorGridlineStyle = LineStyle.Dash,
                .MinorGridlineStyle = LineStyle.Dot,
                .Position = AxisPosition.Right,
                .FontSize = 10,
                .Title = "MV",
                .Key = "1"
            })

            model.LegendFontSize = 10
            model.LegendPlacement = LegendPlacement.Outside
            model.LegendOrientation = LegendOrientation.Horizontal
            model.LegendPosition = LegendPosition.BottomCenter
            model.TitleHorizontalAlignment = TitleHorizontalAlignment.CenteredWithinView

            model.AddLineSeries(xavals, PVHistory, "PV")
            model.AddLineSeries(xavals, SPHistory, "SP")
            model.AddLineSeries(xavals, MVHistory, "MV")

            DirectCast(model.Series.Item(2), LineSeries).YAxisKey = "1"

            Return model

        End Function

        ''' <summary>Returns the names of the charts this controller can embed in the flowsheet.</summary>
        ''' <returns>A list with the single chart name "History".</returns>
        Public Overrides Function GetChartModelNames() As List(Of String)
            Return New List(Of String)({"History"})
        End Function

    End Class

End Namespace



