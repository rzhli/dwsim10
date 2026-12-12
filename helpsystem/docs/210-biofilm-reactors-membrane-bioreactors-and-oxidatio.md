# Biofilm reactors, membrane bioreactors and oxidation ditches

Each tank of the bioreactor can hold carriers (**Moving Bed Biofilm Reactor**, or IFAS with the clarifier inside) or gas-supplying membranes (**Membrane Aerated Biofilm Reactor**). The film is solved in one dimension with diffusion and reaction of every soluble state, a boundary layer, and a set or a free thickness with detachment. The block reports the area, thickness, solids and fluxes of each film. It reproduces the IWA biofilm benchmark BM1 (Morgenroth et al. 2004) within 3 % and an independent Python model of a three-stage MBBR to round-off.

The clarifier choice has a membrane option, in which the last tank is a membrane tank. The permeate leaves without solids, a recycle returns the concentrated mixed liquor upstream, and the block sizes the membrane area, the cassettes and the scour air (the larger of SADm times the area and SADp times the permeate), with the transmembrane pressure from the resistances and the energy of the scour blowers and the permeate pumps. The internal recycle can leave any tank, and for an oxidation ditch it comes from the circulation velocity of the channel.

