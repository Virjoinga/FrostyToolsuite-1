using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SectorJamActionData")]
	public class SectorJamAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "SectorJamAction";

		public SectorJamAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

