# Clarifiers, sludge line and digester

The **Secondary Clarifier** is the Takacs clarifier as its own block, for a flowsheet with separate tanks and clarifier and a Recycle on the return sludge. The **Primary Clarifier** follows Otterpohl and Freund as in BSM2: the removal of the particulates grows with the hydraulic retention time and depends on the share of particulate COD. The **Sludge Thickener** and the **Sludge Dewatering** are the ideal separators of BSM2: the solids reach a set content with a set capture.

The **Sludge Digester (ADM1)** runs the ADM1 of DWSIM (Batstone et al. 2002, BSM2 parameters) through the ASM/ADM1 interfaces of BSM2, ported from the Lund reference code. The interfaces need the digester pH, which comes from the digester, so the block repeats them a few times with the pH bounded between 6 and 8.5. It gives the biogas and its composition, the volatile acids, the ammonia, the COD and volatile solids destruction and the heating duty, and it can hold the solids longer than the water with a solids retention time.

