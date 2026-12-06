# Verification

Each phase of the work has a validation script in the Patreon sources (`plus/DWSIM.Extensions.Wastewater/validation`). The main results:







| Check | Result |
|:---|:---|
| BSM1 open loop (Alex et al. 2008, Appendix 4) | every state of the five tanks and the ten layers within $2\times10^{-4}$ |
| ASM1 at 10 and 20 C, BSM and Henze sets | 225 checks against an independent Python model |
| BSM2 plant-wide, constant influent | effluent within 0.3 % of the Lund Matlab model after 200 days |
| ADM1 digester of BSM2 | 21 states within the printed digits, pH 7.264 (7.263) |
| ASM2d matrix and plant | matrix within $4\times10^{-4}$ of STR 9; plant within 0.05 % of an independent solution |
| UASB on Brazilian sewage | inside the ranges of Saliba (2016), Souza (2010), Lobato and UFMG |
| API, DAF, coagulation, neutralization | API 421 example, BREF bands, US EPA example 9-2 |
| Chlorine and UV | Kesar and Bhatti (2022) data within 4 %, WSA 2008 |
| Dynamic BSM1, diurnal influent | effluent ammonia within 0.001 mg N/L of an accurate solution with 15 min steps |
| BSM1 dry and rain weather (Alex et al. 2008, open loop) | averages, EQ, sludge production and 95th percentiles within 0.5 % |
| BSM1 closed loop, Appendix 5 and the weather files | steady state within 0.002 %; averages and indices within 0.2 % of a Python model |
| BSM influent generator | the Python reference to $1.3\times10^{-7}$; 609-day loads within 0.2 % of the Lund file |
| ASM3, BSM1 ring test (Saagi 2014) | effluent within 0.0015 % |
| NDHA $\ce{N2O}$ model | rates and matrix against a Python reference; N balance with $\ce{N2}$ and the gases |
| IWA biofilm benchmark BM1 | bulk substrate and fluxes within 3 % |
| MBR, oxidation ditch, SBR | Python models to $4\times10^{-12}$ and 0.03 %; textbook membrane design exact |
| Speciation, minerals, digester chemistry | minteq.v4 against PHREEQC-style references; Flores-Alsina (2016) digester |
| Biogas use | bsm2-python CHP (248.9 kW$_{el}$), Probiogas yields |
| Activated Sludge Designer | the worked examples of A 131, Metcalf and Eddy and NBR 12209 within their rounding |
| Uncertainty and estimation | statistics against numpy and scipy; synthetic BSM1 parameters recovered |



Through the BSM1 storm weather file, DWSIM and an independent Python model agree with each other within 0.4 %, but both give an effluent ammonia about 6 % below the BSM1 report (5.36 against 5.68 mg N/L) and an effluent quality index 2 % below it, while the solids, the COD and the nitrate agree within 1.6 %. The file gives the published influent quality index, and the cause isn’t identified.

The WaterTAP ASM2d regression flowsheet differs from the published model in five states (soluble substrate, phosphate, PHA and alkalinity), and the independent solution agrees with DWSIM on them; the WaterTAP code writes the alkalinity coefficients in mass and drops a factor of 1.5 in two rows.

