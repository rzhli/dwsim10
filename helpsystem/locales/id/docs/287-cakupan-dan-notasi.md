# Cakupan dan Notasi

Untuk komponen $i$ , koefisien fugasitas pada suatu fasa adalah $\varphi_{i}$ , koefisien aktivitas cairan adalah $\gamma_{i}$ , dan rasio kesetimbangan adalah $K_{i}=y_{i}/x_{i}$ . Turunan terhadap temperatur diambil pada tekanan dan komposisi tetap, sedangkan turunan terhadap komposisi diambil pada temperatur dan tekanan tetap.

Turunan terhadap komposisi dilaporkan dengan basis bilangan mol, dievaluasi pada total satu mol. Karena besaran intensif bergantung pada komposisi hanya melalui fraksi mol $x_{j}=n_{j}/\sum_{k}n_{k}$ , turunan terhadap bilangan mol diperoleh dari turunan terhadap fraksi mol melalui proyeksi berikut



<a id="eq:d-project"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial n_{j}}=\frac{\partial\ln\gamma_{i}}{\partial x_{j}}-\sum_{k}x_{k}\frac{\partial\ln\gamma_{i}}{\partial x_{k}}\tag{1}
\]


yang secara otomatis memenuhi kendala Gibbs-Duhem $\sum_{j}x_{j}\,\partial\ln\varphi_{i}/\partial n_{j}=0$ .

Nilai K dan turunannya adalah



<a id="eq:d-kdef"></a>

\[
K_{i}=\frac{\varphi_{i}^{L}}{\varphi_{i}^{V}}\;\text{(EOS)},\qquad K_{i}=\frac{\gamma_{i}P_{i}^{\mathrm{sat}}}{\varphi_{i}^{V}P}\;\text{(activity)}\tag{2}
\]




<a id="eq:d-kderiv"></a>

\[
\begin{aligned}\frac{\partial K_{i}}{\partial T} & =K_{i}\!\left(\frac{\partial\ln\varphi_{i}^{L}}{\partial T}-\frac{\partial\ln\varphi_{i}^{V}}{\partial T}\right)\\
\frac{\partial K_{i}}{\partial n_{j}} & =K_{i}\,\frac{\partial\ln\varphi_{i}^{L}}{\partial n_{j}}
\end{aligned}\tag{3}
\]


dengan turunan terhadap komposisi diambil terhadap bilangan mol cairan, yang membuat koefisien fugasitas uap tidak bergantung pada komposisi cairan. Pekerjaan yang tersisa, untuk setiap model, adalah turunan dari $\ln\varphi_{i}$ (EOS) atau dari $\ln\gamma_{i}$ (model aktivitas).

