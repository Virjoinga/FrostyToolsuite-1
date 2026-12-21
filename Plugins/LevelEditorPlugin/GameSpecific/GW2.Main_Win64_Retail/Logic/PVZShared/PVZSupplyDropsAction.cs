using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZSupplyDropsActionData")]
	public class PVZSupplyDropsAction : PVZResurrectionAction
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSupplyDropsAction";

		public PVZSupplyDropsAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

