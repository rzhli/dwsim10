# Caustic Neutralizer

The oil and the lye enter the retention mixer, and a disc separator takes off the soapstock. If the wash water is connected, a second separator washes the oil.

- **Reactions:** the lye neutralizes the phosphoric acid first and then the free fatty acids, down to the residual FFA given (0.03 %).

- **Neutral oil in the soapstock:** the block takes it from the lye excess with the table of Logan \[18\], or the user gives the refining factor. A share of the lye excess (67 % by default) saponifies neutral oil to soap and glycerol, which gives the real refining factors of the same table.

- **Separator and washing:** after the separator the oil keeps 10 ppm of phosphorus and 250 ppm of soap, and after washing 2 ppm and 40 ppm. The neutral oil keeps 0.5 % moisture.

- **Energy:** DWSIM stream enthalpies leave out the formation enthalpies, so the block adds the heats of reaction: $-$<!-- -->55.84 kJ/mol per fatty acid, $-$<!-- -->156.6 kJ/mol for $\ce{H3PO4}$, and three neutralizations per saponified triglyceride.

The block doesn’t change the lye stream. It reports the lye excess and the lye flow that gives the target excess, so the user can set the lye or use an adjust. It also reports the lye strength in wt %, Baumé and normality, the refining factors, the refining loss, the yield, the soap and phosphorus in the neutral oil, the soapstock, the heat of reaction and the sizes. For the 2.5 % FFA oil of Logan \[18\] at 5, 40 and 80 % excess, the real refining factors are 1.85, 1.61 and 1.81, against 1.86, 1.61 and 1.81.

