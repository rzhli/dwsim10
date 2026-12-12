# Oil Bleacher

The oil and the bleaching earth enter a vacuum bleacher, and a filter separates the bleached oil from the spent earth.

- **Colour, chlorophyll and peroxide value:** streams don’t carry them, so they are block inputs, and the block gives their values at the outlet with the relative Freundlich isotherm $(1-r)/m = \alpha\,r^{b}$, where $r$ is the fraction left and $m$ the clay dose in % of the oil \[19\]. With $b = 1$, the defaults of $\alpha$ reproduce the bleaching of Medina-Juárez and Gámez-Meza \[19\]. Fit $\alpha$ and $b$ to the data of the clay.

- **What the earth takes:** all the soap, the phosphatides down to the phosphorus given (2 ppm), and a share of the tocopherols (8.26 %).

- **Free fatty acid rise:** acid-activated earth raises the free fatty acids (0.106 points by default) by hydrolysis of the triglycerides, so the flowsheet needs glycerol.

- **Spent earth and water:** the spent earth holds 30 % oil, the bleached oil keeps 0.05 % moisture, and the rest of the water goes to the vacuum.

The block reports the clay dose, the colour, chlorophyll and peroxide value of the bleached oil, the clay flow and dose for a target red colour, the phosphorus, soap, free fatty acids and tocopherols, the spent earth and the oil lost with it, the yield, the heat duty and the volume.

