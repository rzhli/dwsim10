'    The simultaneous adjust solver's Newton iteration: full steps under a backtracking line search, the Jacobian by
'    differences once and then updated by Broyden's rule. Nothing in it has a unit of its own: the errors are weighed
'    by their tolerances, and a step is measured against the size of the variable it moves.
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

Imports System.Collections.Generic
Imports DWSIM.Localization

''' <summary>
''' Solves the simultaneous adjusts' errors F(x) = 0 for their manipulated variables x, each evaluation of F a solve of
''' the whole flowsheet. The Jacobian is built by differences of 1 % once (2n flowsheet solves) and then updated by
''' Broyden's rule from every step taken, so later iterations cost one or two flowsheet solves instead of 1 + 2n; it is
''' built again only when its step no longer lowers the errors. The whole Newton step is tried first; when the
''' flowsheet cannot be solved there or the errors do not come down, the step is shortened until no variable moves by
''' more than its own size, and then halved, four times at most.
'''
''' The manipulated variables arrive in SI (a duty in kW, a pressure in Pa, a flow in kg/s) and the errors in the
''' flowsheet's units, each adjust in its own, so neither can be added up or compared as plain numbers. The errors are
''' weighed by their tolerances - a step is accepted when the sum of (error / tolerance)^2 comes down, the measure the
''' convergence test already uses - and a step and Broyden's update are measured against each variable's own size.
''' </summary>
Public NotInheritable Class SimultaneousAdjustSolver

    ''' <summary>
    ''' Returns x where every |F_i| is below its tolerance; F was last evaluated there, so the flowsheet is left in that
    ''' state. Throws when the iterations run out or no step lowers the errors from a fresh Jacobian.
    ''' </summary>
    ''' <param name="x0">The manipulated variables' current values, in SI.</param>
    ''' <param name="tols">Each adjust's tolerance, in the units of its error.</param>
    ''' <param name="F">The adjusts' errors after a flowsheet solve at x, each in its own units.</param>
    ''' <param name="report">Called at each iteration with its number and the sum of squared errors, as given.</param>
    ''' <param name="maxIterations">Iterations allowed.</param>
    ''' <param name="tags">The adjusts' tags, named in the messages of a solve that stops short of the targets.</param>
    Public Shared Function Solve(x0 As Double(), tols As Double(), F As Func(Of Double(), Double()),
                                 report As Action(Of Integer, Double), maxIterations As Integer,
                                 Optional tags As String = "") As Double()

        Dim n = x0.Length
        Dim x = CType(x0.Clone(), Double())
        Dim fx = F(x)
        Dim err = SumSq(fx)
        Dim merit = Weighed(fx, tols)
        If Converged(fx, tols) Then Return x

        Dim J = Gradient(F, x)
        Dim fresh As Boolean = True
        ' the Jacobian's evaluations left the flowsheet at a perturbed point; the next F call restores it

        For it = 1 To maxIterations

            report(it, err)
            If Double.IsNaN(err) Then Throw New Exception(L10n.T("The simultaneous adjust solver got an error that is not a number for {0}.", tags))

            Dim dx = SolveLinear(J, fx.Select(Function(v) -v).ToArray())
            If dx Is Nothing OrElse dx.Any(Function(v) Double.IsNaN(v) OrElse Double.IsInfinity(v)) Then
                If fresh Then Throw New Exception(L10n.T("The simultaneous adjust solver found a singular Jacobian for {0}: the manipulated variables don't change the controlled ones. Check that each target can be reached within the range of its manipulated variable.", tags))
                fx = F(x)
                J = Gradient(F, x)
                fresh = True
                Continue For
            End If

            ' The whole Newton step is tried first: a variable that starts at zero or far from its answer gets there in
            ' one step when the adjust is near linear (a pressure of 300 bar is 3e7 Pa). Only when that step fails or
            ' does not lower the errors is it shortened, until no variable moves by more than its own size - the larger
            ' of its value now and its starting one, so that 0.002 kg/s is not measured against 1 kg/s; a variable that
            ' is and started at zero has no size and does not shorten the step - and then halved, four times at most.
            Dim worst As Double = 0.0
            For i = 0 To n - 1
                Dim size = Math.Max(Math.Abs(x(i)), Math.Abs(x0(i)))
                If size > 0.0 Then worst = Math.Max(worst, Math.Abs(dx(i)) / size)
            Next
            Dim trials As New List(Of Double())
            trials.Add(dx)
            Dim capped = If(worst > 1.0, dx.Select(Function(v) v / worst).ToArray(), dx)
            Dim t As Double = If(worst > 1.0, 1.0, 0.5)
            For k = 1 To If(worst > 1.0, 5, 4)
                trials.Add(capped.Select(Function(v) v * t).ToArray())
                t *= 0.5
            Next

            Dim xt(n - 1) As Double
            Dim ft As Double() = Nothing
            Dim accepted As Boolean = False
            For Each st In trials
                For i = 0 To n - 1
                    xt(i) = x(i) + st(i)
                Next
                ' a trial point the flowsheet cannot be solved at (a split fraction above 1, a negative flow) is a step
                ' that did not lower the errors: the next, shorter one is tried
                Try
                    ft = F(xt)
                Catch oex As OperationCanceledException
                    Throw
                Catch exf As Exception
                    ft = Nothing
                End Try
                If ft IsNot Nothing AndAlso Weighed(ft, tols) < merit Then
                    accepted = True
                    Exit For
                End If
            Next

            If Not accepted Then
                If fresh Then
                    ' the flowsheet was last solved at the last rejected trial point: leave it at x, the best point found
                    Try
                        F(x)
                    Catch oex As OperationCanceledException
                        Throw
                    Catch exf As Exception
                    End Try
                    Throw New Exception(L10n.T("The simultaneous adjust solver stopped without meeting the targets of {0} (sum of squared errors {1:G4}): no step along the Newton direction lowers the errors. Check that each target can be reached within the range of its manipulated variable.", tags, err))
                End If
                ' a Broyden Jacobian that no longer points downhill: the real one at x (the flowsheet is at the last
                ' trial point, so F is evaluated at x again first)
                fx = F(x)
                J = Gradient(F, x)
                fresh = True
                Continue For
            End If

            ' Broyden's update with the step taken, in variables divided by their sizes d (a duty in kW beside a
            ' pressure in Pa): J += (y - J s) (s / d^2)' / sum((s / d)^2). J s = y after it, whatever d is.
            Dim s(n - 1), y(n - 1), sd(n - 1) As Double
            Dim ss As Double = 0.0
            For i = 0 To n - 1
                s(i) = xt(i) - x(i)
                y(i) = ft(i) - fx(i)
                Dim d = Math.Max(Math.Max(Math.Abs(xt(i)), Math.Abs(x(i))), Math.Abs(x0(i)))
                If d = 0.0 Then d = 1.0
                sd(i) = s(i) / (d * d)
                ss += s(i) * sd(i)
            Next
            If ss > 0.0 Then
                For r = 0 To n - 1
                    Dim Js As Double = 0.0
                    For c = 0 To n - 1
                        Js += J(r, c) * s(c)
                    Next
                    Dim k = (y(r) - Js) / ss
                    For c = 0 To n - 1
                        J(r, c) += k * sd(c)
                    Next
                Next
            End If
            fresh = False

            x = CType(xt.Clone(), Double())
            fx = ft
            err = SumSq(fx)
            merit = Weighed(fx, tols)
            If Converged(fx, tols) Then Return x

        Next

        Throw New Exception(L10n.T("The simultaneous adjust solver used its {0} iterations without meeting the targets of {1} (sum of squared errors {2:G4}).", maxIterations, tags, err))

    End Function

    Private Shared Function Converged(fx As Double(), tols As Double()) As Boolean
        For i = 0 To fx.Length - 1
            If Not Math.Abs(fx(i)) < tols(i) Then Return False
        Next
        Return True
    End Function

    ''' <summary>
    ''' The sum of (error / tolerance)^2: the errors as the convergence test measures them, so that an error in Pa
    ''' and one in K can be added. A tolerance that is not positive weighs its error as it is.
    ''' </summary>
    Private Shared Function Weighed(fx As Double(), tols As Double()) As Double
        Dim s As Double = 0.0
        For i = 0 To fx.Length - 1
            Dim e = If(tols(i) > 0.0, fx(i) / tols(i), fx(i))
            s += e * e
        Next
        Return s
    End Function

    Private Shared Function SumSq(v As Double()) As Double
        Dim s As Double = 0.0
        For Each e In v
            s += e * e
        Next
        Return s
    End Function

    ''' <summary>
    ''' The Jacobian by differences, at the points the solver took them at before: 1 % above and below each variable,
    ''' and, where a variable is zero, at zero and 0.01 above it - never below, because a flow, a pressure or a split
    ''' fraction that starts at zero cannot be solved at a negative value.
    ''' </summary>
    Private Shared Function Gradient(F As Func(Of Double(), Double()), x As Double()) As Double(,)
        Dim n = x.Length
        Dim g(n - 1, n - 1) As Double
        For i = 0 To n - 1
            Dim x2 = CType(x.Clone(), Double()), x3 = CType(x.Clone(), Double())
            If x(i) <> 0.0 Then
                x2(i) = x(i) * 1.01
                x3(i) = x(i) * 0.99
            Else
                x2(i) = 0.01
            End If
            Dim f2 = F(x2), f3 = F(x3)
            For k = 0 To n - 1
                g(k, i) = (f2(k) - f3(k)) / (x2(i) - x3(i))
            Next
        Next
        Return g
    End Function

    Private Shared Function SolveLinear(A As Double(,), b As Double()) As Double()
        Dim n = b.Length
        Dim M(n - 1, n) As Double
        For r = 0 To n - 1
            For c = 0 To n - 1
                M(r, c) = A(r, c)
            Next
            M(r, n) = b(r)
        Next
        For c = 0 To n - 1
            Dim piv = c
            For r = c + 1 To n - 1
                If Math.Abs(M(r, c)) > Math.Abs(M(piv, c)) Then piv = r
            Next
            If M(piv, c) = 0.0 Then Return Nothing
            If piv <> c Then
                For q = 0 To n
                    Dim tmp = M(c, q)
                    M(c, q) = M(piv, q)
                    M(piv, q) = tmp
                Next
            End If
            For r = c + 1 To n - 1
                Dim fct = M(r, c) / M(c, c)
                For q = c To n
                    M(r, q) -= fct * M(c, q)
                Next
            Next
        Next
        Dim xs(n - 1) As Double
        For r = n - 1 To 0 Step -1
            Dim sm = M(r, n)
            For q = r + 1 To n - 1
                sm -= M(r, q) * xs(q)
            Next
            xs(r) = sm / M(r, r)
        Next
        Return xs
    End Function

End Class
