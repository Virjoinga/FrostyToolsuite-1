using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "OrderActionData")]
	public class OrderAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "OrderAction";

		public OrderAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

