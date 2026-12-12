# Python 脚本

DWSIM 的脚本子系统使用户能够通过 Python 脚本自动执行任务、扩展计算逻辑，并以编程方式与模拟交互。脚本可以完全访问所有流程图对象、求解器和模拟环境。

典型用途包括：操作流程图对象，在常规求解器顺序之外进行物性包计算，从外部数据源读取数据，在两次求解器调用之间改变性质以进行参数研究，以及对结果进行后处理。

脚本块可以与流程图中的事件关联，即可以在计算某个特定对象时或计算出错时运行。脚本也可以在模拟打开、关闭和保存时运行。




![Python 脚本管理器（<em>Python Script Manager</em>）（经典界面）](images/screens67/pythonscripting.png)

*Python 脚本管理器（<em>Python Script Manager</em>）（经典界面）*



#### Python 解释器

DWSIM 使用两种 Python 解释器：**IronPython** 和 **Python.NET**。

IronPython 是 Python 语言的 .NET 实现，直接嵌入在 DWSIM 中。它附带与 Python 2.7 相对应的标准库，但脚本也可以直接访问完整的 .NET Framework 类库（例如用于文件操作的 System.IO），这通常是更好的选择。

Python.NET 将 DWSIM 连接到计算机上安装的 Python。它使用该外部 Python 环境运行脚本。

除非需要特定的外部 Python 包（例如 NumPy、SciPy、TensorFlow、Matplotlib），而这正是 Python.NET 解释器存在的主要原因，否则推荐使用 IronPython，因为它的执行速度明显更快，并且与 DWSIM 的内部对象模型集成得更紧密。

#### IronPython 交互式控制台（经典界面）

IronPython 交互式控制台提供一个 REPL（读取-求值-输出循环），用于与流程图进行实时交互。用户可以修改物流或单元操作的参数、触发求解器计算，并以交互方式检查结果。该控制台在动态模拟中特别有用，因为它允许在积分器运行时修改变量，并立即观察其对其他流程图变量的影响。

IronPython 交互式控制台中提供 **[Intellisense](https://en.wikipedia.org/wiki/Intelligent_code_completion#Visual_Studio)**。




![IronPython 交互式控制台（经典界面）](images/screens67/interactiveconsole.png)

*IronPython 交互式控制台（经典界面）*



##### 可用函数







solve()



请求计算流程图。







save()



将当前流程图保存到其当前关联的文件中。







apihelp()



在新的浏览器窗口中打开 API 帮助（*API Help*）页面。

##### 修改对象性质

从控制台访问流程图对象时，需去掉对象名称中的空格和下划线。例如，要修改名为 *’MSTR-01*’ 的物料物流（*Material Stream*）的温度值，按如下操作：

    MSTR01.SetTemperature(400)

上述代码将 MSTR-01 的温度设为 400 K。

也可以用指定的单位设置物流变量，例如：

    MSTR01.SetPressure('10 bar')

上述代码将 MSTR-01 的压力设为 10 bar，即 1000000 Pa。

