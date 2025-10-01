using CubiScanGlobal.Common.ViewModels;
using System.Collections.Generic;

namespace ContainerBoxSolution.Algorithms
{
	public abstract class AlgorithmBase
	{
		public abstract ContainerPackingResult Run(Container container, List<ItemScan> items);
	}
}