using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SupplyDropActionData")]
	public class SupplyDropAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "SupplyDropAction";

		public SupplyDropAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

